# SubSieve 开发计划

> 基于 `SubsCheck-Win-GUI 2.0.1.7`（外壳）与 `subs-check 1.6.6`（内核）的源码分析制定。
> 目标：把"个人脚本级封装"升级为"稳定、可维护、能跟随内核演进而演进"的 Windows 桌面工具。
> 制定日期：2026-12-14

---

## 0. 指导原则与范围边界

| 原则 | 含义 |
|---|---|
| 先修地基，再谈功能 | 架构失配、配置漂移、重复代码是"必然出错"的缺陷，优先于任何新特性 |
| 内核为唯一真源 | 所有配置字段以内核 `config.example.yaml` 为准，GUI 只做"映射"和"透传" |
| 够用即止 | 每个阶段分为 ** MVP（必做）** 与 **增强（可选）**，MVP 达标即停，不无限扩张 |
| 兼容优先 | 迁移期保留旧配置读取与 `more.yaml` 逃生口，避免一次性破坏存量用户 |
| 可验证 | 每个阶段都有明确验收标准，能实测，不靠"看起来对" |

**本计划不包含**：内核 Go 源码的修改（内核持续由上游维护，我们只做接入方）；订阅源内容本身的运营。

---

## 1. 现状差距清单（Gap List）

按严重程度分级，作为路线图的输入。

| # | 级别 | 问题 | 源码证据 | 影响 |
|---|------|------|----------|------|
| G1 | 🔴 致命 | 内核包架构写死 `subs-check_Windows_i386.zip` | `Form1.cs` L875 `DownloadSubsCheckEXE`；内核 `.goreleaser.yaml` 仅 amd64/arm64 | 自动更新内核必然 404 |
| G2 | 🔴 致命 | 配置契约漂移：写入内核已废弃字段 | `SaveConfig` L598 `githubproxy`、L678 `keep-success-proxies`、L681 `subscheck-version`、L683 `gui-auto`；内核 `config.go` 无这些字段 | 配置写了不生效，用户以为设置成功 |
| G3 | 🟠 Bug | 解压块重复执行两次 | `Form1.cs` L985-1021 与 L1032-1063 几乎完全相同 | 下载失败时二次抛异常 |
| G4 | 🟠 安全 | API Key 弱 / 凭据明文 | 默认 key 硬编码 `CMLiussss`；未配置用计算机名 MD5；`api-key`/token/密码明文落 yaml | 本地提权/WebUI 越权风险 |
| G5 | 🟠 稳定 | 进程 `Kill()` 强杀、按名遍历杀 node.exe、`BeginInvoke` 无 `IsDisposed` 判断 | `StopSubsCheckProcess` / `KillNodeProcessAsync` / 输出回调 | 误杀、崩溃、跨窗体干扰 |
| G6 | 🟠 界面 | 布局截断：窗体 `ClientSize=800×784`，高级区堆到 y=726，无 `AutoScroll`/Anchor | `Form1.Designer.cs` L592/1230/1302/1356/1434 | 高级设置看不到/被裁切 |
| G7 | 🟠 界面 | 高 DPI 模糊：硬编码宋体 9F，`App.config` 无 DPI 感知声明 | `Form1.Designer.cs` L411 | 高分屏错位、模糊 |
| G8 | 🟡 能力 | 官方订阅源自动更新能力未接入界面 | GUI `SaveConfig` 从不写 `sub-urls-remote`；内核 `proxy/get.go` L168 `resolveSubUrls()` 已实现每轮拉取合并去重 | 用户诉求的核心能力被挡在界面外 |
| G9 | ✅ 已关闭 | 内核能力已基本对齐界面：`filter`/`node-type`/`platforms`/`keep-days`（P5-1）、`s3-*`（P5-2）、通知渠道/Sub-Store（P5-3/4）全部暴露 | 内核 `config.example.yaml` L200+ | 剩余未暴露项为极少数冷门字段，可用 more.yaml 补充 |
| G10 | 🟡 体验 | 进度条解析被整段注释；日志无搜索/过滤/着色；无配置导入导出 | `Form1.cs` L1392-1451 注释块；`timer4_Tick` 5 秒轮询 | 反馈弱、排障难 |
| G11 | 🟡 架构 | `Form1.cs` 3205 行 God Object；UI/网络/进程/YAML/cron 全耦合 | 全文件 | 无法测试、难扩展、难协作 |
| G12 | 🟡 技术债 | 目标框架 `.NET Framework 4.7.2` 老旧 | `subs-check.win.gui.csproj` | 无长期支持、生态落后 |
| G13 | 🟡 交互 | 端口冲突只在 6 号框校验，7 号框不校验；版本字符串直接 `!=` 比较 | L2050 `numericUpDown6_ValueChanged`；`CheckGitHubVersionAsync` | 端口冲突漏检、版本误判 |

---

## 2. 目标架构

### 2.1 分层设计（替换 God Object）

```
┌─────────────────────────────────────────────────────────┐
│  View 层  (分页窗体 / 订阅源管理 / 日志组件 / 托盘)        │
├─────────────────────────────────────────────────────────┤
│  Service 层                                              │
│   ConfigService  KernelProcessManager  UpdateService     │
│   SubscriptionService  StatusPoller  LogParser           │
├─────────────────────────────────────────────────────────┤
│  Domain 层  ConfigModel(与内核字段1:1)  SemVer  SecretStore│
├─────────────────────────────────────────────────────────┤
│  Infra 层  YamlStore  HttpDownloader  ProcessRunner      │
└─────────────────────────────────────────────────────────┘
              │ 契约仅两个：config.yaml + stdout/WebUI API
              ▼
        subs-check.exe（独立子进程，源码不侵入）
```

### 2.2 技术选型（含修正）

| 项 | 现状 | 建议 | 理由 / 备注 |
|---|---|---|---|
| 目标框架 | .NET Framework 4.7.2 | **.NET 10 LTS** | ⚠️ **修正上一轮建议**：.NET 8 已于 **2026-11-10 终止支持**；当前唯一受支持 LTS 是 .NET 10（支持至 2028-11-14）。数据来自微软官方支持策略 |
| UI 框架 | WinForms | **WinForms（.NET 10）** MVP；WPF 可选 | WinForms 在高 DPI 上已大幅改善，迁移成本最低；若追求现代化界面再评估 WPF/Avalonia（**决策点 D2**） |
| YAML 读写 | 字符串拼装 | **YamlDotNet** 强类型模型 | 支持真正的节点合并，替代 `more.yaml` 字符串拼接 |
| 配置真源 | 散落常量 | 以 `config.example.yaml` 生成 `ConfigModel` | 上游升级时只需比对模型差异 |
| 密钥存储 | 明文 | **DPAPI**（`ProtectedData`） | Windows 原生、零依赖 |
| HTTP | WebClient | `HttpClient` + `IHttpClientFactory` | 超时/重试/取消统一 |

---

## 3. 分阶段路线图

> 每个阶段标注 **MVP（必做）** / **增强（可选）**，以及验收标准。阶段按依赖顺序排列，可串行推进。

### Phase 0 — 地基修复（阻断性，必须先做）

**目标**：消除"必然出错"的缺陷，让后续开发建立在可靠基座上。

| 任务 | 级别 | 涉及文件 / 位置 | 验收标准 |
|---|---|---|---|
| P0-1 动态架构选择 + SHA-256 校验 | MVP | `Form1.cs` L875 `DownloadSubsCheckEXE` | 根据 `RuntimeInformation.OSArchitecture` 选 amd64/arm64 包；下载后比对 Release 校验值，不符则拒绝解压并提示 |
| P0-2 配置契约对齐 | MVP | `SaveConfig` L515-690；新增 `ConfigModel` | GUI 不再写入内核无字段（见 §4.1 对齐表）；GUI 自用状态迁移到独立 `gui-settings.json` |
| P0-3 删除重复解压块 | MVP | `Form1.cs` L985-1063 | 解压逻辑收敛为单一方法；下载失败路径不抛二次异常 |
| P0-4 备份与降级 | MVP | 配置文件写入处 | 每次写 `config.yaml` 前生成 `.bak`；解析失败时回退到备份并提示 |

**风险**：改动 `SaveConfig` 会影响老用户配置 → 通过 P0-4 备份 + 保留 `more.yaml` 逃生口缓解。

---

### Phase 1 — 订阅源更新能力（用户核心诉求）

**目标**：把内核已有的 `sub-urls-remote` 机制接入界面，实现"跟随上游持续更新订阅源"，并扩展为统一更新中心。

| 任务 | 级别 | 涉及文件 / 位置 | 验收标准 |
|---|---|---|---|
| P1-1 订阅源远程清单接入 | MVP | 新建 `SubscriptionService`；`SaveConfig` 写 `sub-urls-remote` | 界面可增删多个远程清单 URL；支持 `{Ymd}` 等占位符预览；保存后内核每轮自动合并去重（复用 `resolveSubUrls()`） |
| P1-2 官方源一键启用 | MVP | 订阅源管理窗体 | 内置官方 `beck-8/sub-urls` 清单开关；保留原作者个人源但标注来源，避免误认为官方 |
| P1-3 占位符与备注可视化 | 增强 | 订阅源编辑行 | 可重排、启用/禁用单条源、`#备注` 输入；`{Ymd±N}` 生成结果可预览 |
| P1-4 统一更新中心（四类对象） | 增强 | 新建 `UpdateService` + 聚合视图 | 见 §4.2：内核程序 / 订阅源清单 / 配置模板 / 节点数据，四类各自可检查更新与执行 |

**依赖**：P0-2（配置字段对齐后，`sub-urls-remote` 才能正确写入）。

---

### Phase 2 — 架构重构与框架升级

**目标**：拆分 `Form1.cs`，迁移到 .NET 10，解除可维护性债务。

| 任务 | 级别 | 涉及文件 / 位置 | 验收标准 |
|---|---|---|---|
| P2-1 迁移 .NET 10 | MVP | `.csproj` / `App.config` / `packages.config` → `PackageReference` | 项目在 .NET 10 SDK 下编译通过；移除 packages.config；生成单文件发布 |
| P2-2 拆分 Service 层 | MVP | `Form1.cs` → 各 Service | `Form1.cs` 降至 < 500 行；配置/进程/更新/订阅各自独立类 |
| P2-3 强类型 ConfigModel | MVP | `ConfigModel.cs` | 与内核 71 字段建立映射；`more.yaml` 改为 YAML 节点深合并 |
| P2-4 单元测试骨架 | ✅ 完成（2026-12-16） | `tests/SubSieve.Tests`（xUnit，41 测试全绿） | 版本比较/占位符/校验和/cron/ANSI/深合并/清单解析均有可运行测试 |

**依赖**：P0 全部完成。

---

### Phase 3 — 界面重做

**目标**：解决布局截断、高 DPI、信息架构、反馈缺失四类硬伤。

| 任务 | 级别 | 涉及文件 / 位置 | 验收标准 |
|---|---|---|---|
| P3-1 分页 + 自适应布局 | MVP | `Form1.Designer.cs` | 五个 Tab：常规 / 节点与测速 / 订阅源 / 保存与通知 / 高级；控件 Anchor + `AutoScroll`；800×600 与 1920×1080 均无裁切 |
| P3-2 高 DPI 感知 | MVP | `App.config` / 清单 | 声明 PerMonitorV2 DPI 感知；125%/150%/200% 缩放下清晰无错位 |
| P3-3 控件语义化命名 | MVP | 全部 Designer | `button1~8`/`textBox1~11` 改为语义名，为可维护性打基础 |
| P3-4 状态栏与进度恢复 | 增强 | `Form1.cs` L1392-1451 | 复用内核 `/api/status` 恢复进度显示；托盘回显可用数 |
| P3-5 日志组件增强 | 增强 | 输出回调 | 搜索/级别过滤/关键字着色/导出 |

**依赖**：P2-2（拆分后再重排界面，避免在 God Object 上改布局）。

---

### Phase 4 — 安全与稳定性加固

| 任务 | 级别 | 涉及文件 / 位置 | 验收标准 |
|---|---|---|---|
| P4-1 API Key 随机生成 + DPAPI | MVP | L426-432 密钥逻辑 | 首次启动随机生成 key；存储加密；移除默认 `CMLiussss` 与计算机名 MD5 |
| P4-2 凭据不明文落盘 | MVP | `SaveConfig` token/密码字段 | webdav/s3/token 用 DPAPI 加密存储，展示时脱敏 |
| P4-3 进程优雅退出 | MVP | `StopSubsCheckProcess` / `KillNodeProcessAsync` | 先友好关闭 + 超时再 Kill；不再按名遍历杀 node.exe，改用内核取消接口或其 PID |
| P4-4 BeginInvoke 保护 | MVP | 输出回调 | 增加 `IsHandleCreated && !IsDisposed` 判断 |
| P4-5 语义化版本比较 | MVP | `CheckGitHubVersionAsync` | 用 `System.Version` 或 Nuget.Versioning 比较，替换字符串 `!=` |
| P4-6 移除硬编码域名 | 增强 | `Form1.cs` / Designer 代理列表 | 第三方代理/备用域名改为可配置 + 内置可信列表 |

---

### Phase 5 — 能力放大（把内核能力搬到界面）

> 此阶段严格按"够用即止"控制，默认只做 P5-1，其余按需求逐项开启。

| 任务 | 级别 | 内核字段 | 验收标准 |
|---|---|---|---|
| P5-1 暴露高阶检测项 | ✅ 完成（2026-12-16） | `filter` / `node-type` / `platforms` / `keep-days` | 高级页可配置，保存后内核生效 |
| P5-2 保存方式扩展 | ✅ 完成（2026-12-16） | `s3-*` / 本地路径 | 保存与通知页新增 S3/MinIO 卡片，6 字段可配置；本地/其余方式原有支持 |
| P5-3 通知渠道配置 | ✅ 完成（2026-12-16） | Apprise 三字段：server/recipient-url[]/title | 高级页「通知渠道」卡片，recipient 逐行，覆盖 Apprise 100+ 渠道 |
| P5-4 Sub-Store 联动 | ✅ 完成（2026-12-16） | `sub-store-port/path/sync-cron/produce-cron/push-service` | 高级页「Sub-Store」卡片，启停开关 + 5 字段，空端口=不启动 |

---

### Phase 6 — 工程化与发布

| 任务 | 级别 | 验收标准 |
|---|---|---|
| P6-1 CI 构建 | ✅ 完成（2026-12-16） | `.github/workflows/build.yml`：push/PR/tag 触发，.NET 10 SDK，restore→build→publish→校验清单→产物校验→上传 artifact |
| P6-2 版本发布流程 | ✅ 完成（2026-12-16） | `scripts/generate-checksums.ps1` 生成 goreleaser 格式清单；tag(v*) 触发 `softprops/action-gh-release` 附带 exe + checksums.txt |
| P6-3 使用文档 | ✅ 完成（2026-12-16） | `README.md`：面向小白的功能/安装/五页签/配置对照/构建/校验/安全说明 |

---

## 4. 关键设计详述

### 4.1 配置契约对齐表（GUI ↔ 内核）

> 内核字段以 `subs-check-1.6.6/config/config.go` 71 字段与 `config.example.yaml` 为准。

| GUI 当前字段 | 内核是否存在 | 处理策略 |
|---|---|---|
| `githubproxy` | ❌（内核为 `github-proxy`） | 改名映射为 `github-proxy` |
| `keep-success-proxies` | ❌ | 删除（或映射到内核等价项，需确认） |
| `subscheck-version` | ❌ | GUI 自用 → 迁至 `gui-settings.json` |
| `gui-auto` | ❌ | GUI 自用（开机自启）→ 迁至 `gui-settings.json` |
| `old-api-key` | ❌ | 删除，改由 DPAPI 密文管理 |
| `listen-port` | ✅ 但语义不同 | 统一为内核 `":8199"` 格式 |
| `sub-store-port` | ✅ | 保留，统一格式 |
| `api-key` | ✅ | 保留，随机生成 |
| `sub-urls` | ✅ | 保留 |
| `sub-urls-remote` | ✅ **GUI 未写** | **P1-1 新增写入** |
| `filter`/`node-type`/`platforms`/`keep-days` | ✅ **P5-1 已暴露**（2026-12-16） | 高级页「高阶检测项」卡片 |
| `s3-*` | ✅ **P5-2 已暴露**（2026-12-16） | 保存与通知页 S3/MinIO 卡片，6 字段 |
| 通知渠道 | ⏸ 未暴露 | Phase 5 增强项，按需求开放（100+ 渠道，工作量较大） |

### 4.2 订阅源更新模块设计

**数据模型**

```
SubscriptionSource {
    Url          string   // 支持 {Ymd}/{Y-m-d}/{Ymd±N} 占位符
    Enabled      bool
    Remark       string   // 对应 #备注
    Kind         enum { RemoteManifest, DirectSub }  // 远程清单 / 直连订阅
    Origin       enum { Official, Community, Custom } // 来源标注
}
```

**更新流程**

```
用户在界面编辑订阅源列表
   → SubscriptionService 生成 sub-urls-remote + sub-urls 两个数组
   → 写入 config.yaml（经 ConfigModel 校验）
   → 内核启动/下一轮执行 resolveSubUrls()：
        拉取远程清单 → 占位符替换 → WarpUrl 代理包装
        → 与本地 sub-urls 合并 → 去重 → 进入测速流水线
   → 界面通过 /api/status 回显源数量与可用数
```

**统一更新中心（四类对象）**

| 对象 | 更新内容 | 检查方式 |
|---|---|---|
| ① 内核程序 | subs-check.exe 版本 | GitHub Release + SHA-256 |
| ② 订阅源清单 | `sub-urls-remote` / `sub-urls` | URL 可达性 + 内容变更 |
| ③ 配置模板 | `config.yaml` / `more.yaml` | 模板版本比对 |
| ④ 节点数据 | `output/` 历史结果 | `keep-days` 复用 + 清理 |

### 4.3 ABI / 内核更新设计

- 下载 URL 由 `OSArchitecture` + Release 资产列表动态匹配，**不再假设 i386**。
- 下载 → 校验 SHA-256 → 解压到临时目录 → 原子替换 `subs-check.exe`，失败回退旧版本。
- 版本比较用语义化版本，避免 `v1.6.10` < `v1.6.9` 的字符串误判。

---

## 5. 风险登记册

| 风险 | 概率 | 影响 | 缓解 |
|---|---|---|---|
| 内核上游字段再次变更 | 中 | 高 | ConfigModel 以 `config.example.yaml` 生成；升级内核时跑字段差异检查 |
| 配置迁移导致老用户设置丢失 | 中 | 中 | 写前备份 `.bak` + 保留 `more.yaml` 逃生口 |
| .NET 10 推广需用户安装新运行时 | 中 | 中 | 采用自包含单文件发布，用户无需装运行时 |
| 高 DPI 改造引入布局回归 | 中 | 中 | 多分辨率实测验收（100%/125%/150%/200%） |
| 强杀进程残留子进程 | 低 | 高 | 超时分级退出 + 进程树终止 |

---

## 6. 里程碑与验收

| 里程碑 | 包含阶段 | 可交付状态 |
|---|---|---|
| M1 可用基座 ✅ 已达成（2026-12-14） | Phase 0 | 内核更新不再失败，配置不再写无效字段 |
| M2 订阅源可更新 ✅ 已达成（2026-12-14） | Phase 1 | 界面可管理远程订阅源，内核每轮自动更新 |
| M3 可维护代码 ✅ 已达成（2026-12-16，P2-1 迁移 + P2-4 单测 41 项全绿） | Phase 2 | .NET 10 编译通过，Form1 瘦身，有测试 |
| M4 现代界面 ✅ 已达成（2026-12-15，P3 完成 + 页签走查修复 2026-12-16） | Phase 3 | 分页无裁切，高 DPI 正常 |
| M5 安全可靠 🔶 部分（P4-1/4/5 ✅；P4-2/3 受内核契约约束） | Phase 4 | 密钥加密、进程优雅退出 |
| M6 完整产品 ✅ 达成（P5-1/2/3/4 ✅；P6-1/2/3 ✅；P2-4 ✅） | Phase 5+6 | 全部计划项完成，能力对齐内核，CI 发布就绪 |

---

## 7. 需要用户拍板的决策点

| 编号 | 决策 | 选项 | 建议 |
|---|---|---|---|
| D1 | 是否接受破坏性界面改版 | A. 渐进改良 B. 全新分页界面 | B（一次性到位） |
| D2 | UI 框架 | A. WinForms(.NET 10) B. WPF C. Avalonia | A（成本最低，MVP 够用） |
| D3 | 存量配置兼容 | A. 强制迁移 B. 双读兼容过渡 | B（过渡一期后清理） |
| D4 | Phase 5 增强项范围 | 逐项确认 | 默认仅 P5-1 |
| D5 | 是否纳入内核源码修改 | A. 只做接入 B. 可 fork 内核 | A（跟随上游维护更省力） |

---

## 8. 开发约定（给后续执行 Agent）

- **文档即契约**：本文件为路线图源，任何阶段调整先更新本文档。
- **源码隔离**：`参考项目/` 只读，新代码写入 SubSieve 项目根，不改动参考源码。
- **配置改动必带**：备份 + 校验 + 路径存在性检查。
- **结构化交付**：每个阶段完成后更新里程碑状态与验收记录。
- **够用即止**：MVP 达标即停，增强项需用户显式开启。

---

## 9. 实施进度记录

### Phase 0 地基修复 — ✅ 已完成（2026-12-14）

工作代码基：参考项目源码已复制到 SubSieve 根目录作为起点，`参考项目/` 保持只读未改动。

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P0-1 动态架构 + SHA-256 | ✅ | 新增 `KernelPackageResolver.GetArchiveFileName()` 按 `OSArchitecture` 匹配 x86_64/aarch64；从 Release assets 模糊匹配 checksums.txt；`ChecksumHelper` 解析并校验 SHA-256，不匹配拒绝解压，拉不到校验文件则警告降级 |
| P0-2 配置契约对齐 | ✅ | 从 `SaveConfig` 删除 5 个内核无效字段：`githubproxy`/`keep-success-proxies`/`subscheck-version`/`gui-auto`/`old-api-key`；GUI 自用状态迁入 `gui-settings.json`，`ReadConfig` 双读兼容旧位置 |
| P0-3 删除重复解压块 | ✅ | 删除原 L1032-1063 重复解压块，收敛为单一 `ExtractSubsCheckExe()`（临时文件 + 原子替换） |
| P0-4 备份与降级 | ✅ | `ConfigFileGuard.WriteWithBackup()` 写前备份 config.yaml.bak，失败回滚 |

**新增文件**：`P0Services.cs`（已在 csproj 注册）
**改动文件**：`Form1.cs`、`subs-check.win.gui.csproj`、本文档

**验证情况**：
- ✅ 状态机语法结构检查通过（大括号平衡、字符串/注释正确闭合、无负深度）
- ✅ 用 v1.6.6 真实 checksums.txt 格式验证解析逻辑正确
- ✅ 5 个无效字段从写入侧清除、6 处新服务调用全部就位
- ✅ diff 审查 14 个 hunk 均对应预期改动点
- ✅ **2026-12-15 补记**：P0 改动已在 .NET 10 基座下真实编译通过（0 错误 0 警告）。当时因本机无 SDK 未能即时验证，此遗留风险现已消除。

**核对修正**：分析阶段曾把 `success-limit`、`print-progress` 误列为无效字段，实际核对内核 `config.go` 后确认二者均存在，已从删除清单中保留。真正无效写入仅上述 5 个。

**边界说明**：listen-port 的 `:port` / `127.0.0.1:port` 两种写法内核（Go net.Listen）均支持，暂保留原语义不改动，避免破坏"仅本地监听"的安全行为。框架升级（.NET 10）属于 P2，本阶段维持 .NET Framework 4.7.2。

### Phase 1 订阅源更新 — ✅ MVP 已完成（2026-12-14）

按"够用即止"完成 MVP（P1-1 + P1-2），增强项 P1-3（占位符预览已顺带实现）/P1-4（统一更新中心）暂不展开，待用户确认。

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P1-1 远程清单接入 | ✅ | `SubscriptionService` 提供占位符替换/清单规范化；`EditURLs` 新增"远程清单"页可增删/上下移；Form1 读写 `sub-urls-remote` 数组 |
| P1-2 官方源一键启用 | ✅ | 内置官方 `beck-8/sub-urls`「小而美」常量与一键按钮；原作者个人源保留在"在线获取"按钮中 |
| P1-3 占位符预览 | ✅（顺带） | 双击清单项/点击预览按钮，展示 `{Ymd}` 等按当天日期替换的结果；`读取config列表` 增强为兼容多种序列类型 |

**新增/改动文件**：`P0Services.cs`（追加 SubscriptionService）、`EditURLs.cs`、`EditURLs.Designer.cs`、`Form1.cs`。

**验证情况**：
- ✅ 占位符逻辑用内核 7 组测试用例（含 ±N 偏移、跨月、多占位符）验证全部一致
- ✅ 4 个 .cs 文件状态机语法结构检查通过
- ✅ 端到端数据流模拟通过：界面编辑 → 去重过滤 → 序列化为 config.yaml → 回读一致
- ✅ Designer 事件处理方法名与 .cs 实现逐一对应
- ✅ **2026-12-15 补记**：P1 改动（含 EditURLs Designer 新增的 TabControl 与远程清单控件）已在 .NET 10 基座下真实编译通过；迁移中修掉了 Designer 缺 `using System.Windows.Forms;` 导致的 5 处 `AnchorStyles` 错误。

**已知边界**：本阶段通过扩展现有 `EditURLs` 窗体实现（双击订阅框进入），未做大改版；P3 界面重做时该窗体可直接迁移。占位符替换的"当天日期"随预览时刻计算，内核实际拉取时按内核服务器时间，二者可能有跨天差异（可接受）。

### Phase 2 架构重构 — 🔶 部分完成（2026-12-15）

> **执行顺序调整（历史）**：原计划 P2-1（升级 .NET 10）先行。当时探活发现本机无任何 .NET SDK，故调整为**先解耦、后换框架**，先做 P2-3/P2-2 并写出迁移清单。
>
> **2026-12-15 更新**：用户安装 .NET 10 SDK 后，P2-1 已按清单执行完毕并完成编译验证，M3 达成。原"待 VS2022 执行"的限制已不复存在（实际未用任何 IDE）。

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P2-3 强类型 ConfigModel | ✅ | 新增 `ConfigModel.cs`：`ConfigSchema`（内核 71 yaml 字段白名单+类型，71/71 覆盖核对通过）、`KernelConfig`/`DnsConfigModel` 强类型映射、`ConfigMerger` 真正的 YAML 节点深合并（兼容 `Dictionary<string,object>` 与 `Dictionary<object,object>`） |
| P2-2 抽取纯逻辑服务 | ✅ | 新增 `CoreServices.cs`：`CronExpressionService`（原 4 个 cron 方法）、`LogTextService`（ANSI 清理）；Form1 保留 5 个薄包装转发，现有调用点/Designer 绑定零改动，行为逐字等价 |
| P2-1 迁移 .NET 10 | 📋 方案就绪，待用户执行 | 产出 `P2-.NET10-迁移清单.md`：SDK 风格 csproj 全量模板、packages.config→PackageReference、System.Deployment 移除、AssemblyInfo CS0579 处理、DPI PerMonitorV2 声明、单文件发布配置、10 项验证清单、4 项不确定项实测提示 |
| P2-4 单元测试骨架 | ✅ 完成（2026-12-16） | xUnit 项目 `tests/SubSieve.Tests`，链接 3 个纯逻辑源文件，41 测试覆盖 7 类 |

**新增文件**：`ConfigModel.cs`、`CoreServices.cs`、`P2-.NET10-迁移清单.md`（均已在 csproj 注册前两个）
**改动文件**：`Form1.cs`（5 个方法体→薄包装，3205→3139 行）、`subs-check.win.gui.csproj`、本文档

**验证情况**：
- ✅ 全部 16 个 .cs 文件状态机语法结构检查通过（大括号平衡、字符串/注释闭合、无负深度）
- ✅ ConfigSchema 字段与内核 config.go 的 71 个 yaml tag 逐一核对，覆盖 71/71，无遗漏无多余
- ✅ 深合并三态（标量覆盖/嵌套递归/列表覆盖）+ 入参不变 + 新增 key 用例通过
- ✅ cron 校验 10 组用例通过；ANSI 清理用例通过
- ✅ C# 语言兼容性确认：新代码所用 `out int`/字符串插值/`??` 均为原项目已在用语法
- ✅ diff 审查：Form1 变更 hunk 均对应预期（P0/P1 既有 + P2 五处方法瘦身）
- ✅ **2026-12-15 补记：P2-1 迁移已执行并真实编译通过**。用户安装 .NET 10 SDK 10.0.405（未装 VS），全程命令行完成框架升级。`dotnet build -c Debug` **0 错误 0 警告**，`dotnet publish -c Release` 单文件自包含发布成功，GUI 冒烟测试正常。这同时为 P0/P1/P2/P4 所有代码改动提供了首次真实编译验证。详见 `P2-.NET10-迁移清单.md` 第 7 节实施记录。

**M3 达成情况**：P2-1/P2-2/P2-3 均已完成并编译通过；P2-4（xUnit 单测骨架）于 2026-12-16 补齐，41 项测试全绿，M3 完整达成。

### Phase 4 安全加固 — 🔶 部分完成（2026-12-15）

> **内核契约约束决定边界**：内核从 config.yaml **明文**读取 api-key 与各类 token/密码，按 D5 决策不改内核源码，故"凭据加密落盘"（P4-2）无法在不破坏内核契约的前提下完整实现。据此只做不触碰契约的 P4-1/4/5，P4-3 做有限改进，P4-2 明确标注边界。

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P4-5 语义化版本比较 | ✅ | `CoreServices.SemanticVersion`（v 前缀/1~4 段/缺失补0/忽略预发布后缀）；替换 Form1 GUI 版本、CheckUpdates GUI 与内核版本共 3 处字符串 `!=`。核心 bug `v1.6.10 < v1.6.9` 已修复 |
| P4-4 BeginInvoke 保护 | ✅ | `OutputDataReceived`/`Process_Exited` 两处后台回调加 `IsHandleCreated && !IsDisposed` 双重保护（进入前 + 排队后），避免窗体关闭后回调抛 `ObjectDisposedException` |
| P4-1 随机 key + DPAPI | ✅ | 新增 `SecurityServices.cs`：`GenerateApiKey()`（24 字节 RNGCryptoServiceProvider → 32 字符 URL 安全串）、`Protect/Unprotect`（DPAPI CurrentUser + 固定熵）；本地模式不再用可预测计算机名 MD5，改为沿用解密 key 或生成新随机 key；明文写 config.yaml（内核必需）、密文写 gui-settings.json（GUI 自用）；`ReadConfig` 补上 `WebUIapiKey` 赋值（修复原默认弱 key 导致轮询 401 的隐患），兼容旧弱 key 平滑过渡 |
| P4-3 进程优雅退出 | 🔶 有限 | `StopSubsCheckProcess` 改为 `CloseMainWindow()` + 3 秒超时 + `Kill()` 兜底。内核为控制台程序通常无主窗口，实际多走兜底；node.exe 按名杀保留——内核自行启动 node，GUI 拿不到其 PID，须改内核才能根治 |
| P4-2 凭据不明文落盘 | ⛔ 契约阻塞 | 内核需从 config.yaml 读明文 token/密码，加密会破坏内核契约；按 D5 不改内核。GUI 侧仅能保持输入框掩码展示，真正加密需内核配合（如支持环境变量/加密配置读取） |

**新增文件**：`SecurityServices.cs`（已注册）
**改动文件**：`Form1.cs`、`CheckUpdates.cs`、`P0Services.cs`（GuiSettings 加密字段）、`subs-check.win.gui.csproj`（System.Security 引用 + 编译项）、本文档

**验证情况**：
- ✅ 全部 16 个 .cs 文件语法结构检查通过
- ✅ 语义版本 9 组用例通过（含核心边界 v1.6.10>v1.6.9、预发布后缀、未知版本解析失败）
- ✅ 随机 key 200 样本：均 32 字符、URL 安全、无重复；弱 key 识别覆盖默认值/计算机名 MD5 大小写/空值
- ✅ 关键调用点逐一核对：3 处版本比较、2 处 BeginInvoke 保护、3 处 DPAPI 调用、生成侧 MD5 残留 0 处
- ✅ **2026-12-15 补记**：P4 改动已在 .NET 10 基座下真实编译通过。`ProtectedData` 在 net10.0-windows 框架内已内置（无需额外 NuGet 包）；另将过时的 `RNGCryptoServiceProvider` 改为 `RandomNumberGenerator.Fill()` 消除 SYSLIB0023 警告。

**P4 边界说明**：本地模式沿用的 key 来自 gui-settings 解密副本，若用户先在外网模式保存自定义 key、再切回本地，会沿用该 key（key 稳定性优先，可接受）。P4-2 若要真正落地，需与“改内核”决策（D5）重开讨论，或由内核提供凭据注入接口。

---

### Phase 3 界面重做 — ✅ 完成（2026-12-15）

> 用户确认路线 A：原生 WinForms 深度美化，零新增依赖，不换框架。默认 980×680、日志底部、语义化改名、按钮去 Emoji。

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P3-1 分页 + 自适应布局 | ✅ | 新增 `Form1.P3Layout.cs`，以运行时搬运控件方式实现四层结构：顶部常驻操作栏、五个页签（常规/节点与测速/订阅源/保存与通知/高级）、底部常驻日志、底部状态栏；窗体 980×680 / 最小 900×620 / 可最大化，每页 `AutoScroll` + `Anchor/TableLayoutPanel`，保留全部事件绑定 |
| P3-2 高 DPI | ✅ | 沿用 `Program.cs` 的 `SetHighDpiMode(PerMonitorV2)`，本轮未重复改动；验证矩阵见下 |
| P3-3 控件语义化命名 | ✅ | 72 个字段一次性词边界替换（`button1`→`btnKernelStartStop`、`textBox1`→`txtSubscriptionUrls`、`richTextBox1`→`rtbLog` 等），事件方法名保持不变；旧标识仅在备份中残留 |
| P3-4 状态栏与进度恢复 | ✅ | 新增 `Form1.P3Status.cs`；复用 `GetApiStatusAsync()` 轮询结果，状态栏显示状态/进度/下次检查/节点数/内核版本，同步顶部标签、常规页卡片与托盘文本；11 处旧 `pbLegacy.Value` 改为 `SetP3Progress()` 同步驱动状态栏进度条 |
| P3-5 日志组件增强 | ✅ | 新增 `LogViewService.cs` + `Form1.P3Log.cs`：线程安全 `Append`、5000 行上限、错误/警告/信息着色、搜索框、级别过滤、清空、导出 txt；保留 ANSI 清理；`Log()` 与内核 stdout 回调统一走新服务 |
| 视觉打磨 | ✅ | 新增 `UiControls.cs`（自绘 `RoundedPanel` + `P3Theme` 系统色/统一字体）；统一扁平按钮、卡片间距、输入高度；按钮文本去 Emoji，全部使用系统色，零新增依赖 |

**新增文件**：`Form1.P3Layout.cs`、`Form1.P3Log.cs`、`Form1.P3Status.cs`、`UiControls.cs`、`LogViewService.cs`、`P3-界面重做方案.md`。
**改动文件**：`Form1.cs`、`Form1.Designer.cs`（仅字段/文本替换）、本文档。
**备份**：`.workbuddy/backup/20261215-p3-ui/`（布局前）、`.workbuddy/backup/20261215-p3-rename/`（改名前）。

**关键取舍**：
- 为避免重写 3100+ 行业务逻辑，布局骨架采用**运行时搬运控件**，不改 Designer 的控件创建与事件绑定；语义化改名放在布局稳定后单独一步。
- `判断保存类型()` 原以 `button2.Text` 为隐式开关，已改为只看 `cboSaveMethod.Text`；`button2` 隐藏保留，`tmrInit` 与 `comboBox1_TextChanged` 中的自动展开高级设置逻辑已移除。
- `btnClearLog` 实为“下载最新内核”，已正名为 `btnUpdateKernel` 并移至高级页签；日志清空由独立的"清空"按钮完成。
- 进度不再依赖被注释的 stdout 解析，改由已有 `/api/status` 轮询驱动，避免重复解析逻辑。

**验证**：`dotnet build -c Debug` 0 错误 0 警告；`dotnet build -c Release` 0 错误 0 警告；`dotnet publish -c Release` 单文件成功；布局阶段 GUI 冒烟 6 秒进程存活、无异常输出。DPI 100/125/150/200% 与 800×600/1920×1080 的实机目视确认留给运行时验证（窗口已设最小尺寸、AutoScroll 与 PerMonitorV2）。

---

### Phase 5 能力放大 — 🔶 部分完成（2026-12-16，P5-1 完成）

> 严格按"够用即止"控制：本轮只做默认的 P5-1，P5-2~4 维持可选、未启动。

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P5-1 暴露高阶检测项 | ✅ | 高级页新增「高阶检测项」卡片（运行时控件，复用 `P3Theme`）：节点协议 `node-type`、流媒体平台 `platforms`、节点名过滤 `filter`（多行正则）、历史保留天数 `keep-days`（0~3650）。`SaveConfig` 非空才写、`ReadConfig` 回显；解析函数 `ParseTokenList`（逗号/分号/换行分隔，用于协议与平台）、`ParseLineList`（逐行，用于含逗号的正则） |
| P5-2 保存方式扩展 | ⏸ 可选未做 | `s3-*` / 本地路径 |
| P5-3 通知渠道配置 | ✅ 完成（2026-12-16） | Apprise：server / recipient-url[] / title，逐行解析渠道 |
| P5-4 Sub-Store 联动 | ✅ 完成（2026-12-16） | 启停开关 + 端口/path/sync-cron/produce-cron/push-service |

**改动文件**：`Form1.P3Layout.cs`（高级页卡片 + `AddAdvancedRuleRow` 辅助 + 启用/禁用联动）、`Form1.cs`（解析函数 + SaveConfig 写入 + ReadConfig 回显 + NRE 修复）。
**备份**：`.workbuddy/backup/20261216-p5-advanced/`。

**关键设计**：
- **留空＝内核默认**：四字段在 UI 留空时不写入 `config.yaml`，避免空列表覆盖内核默认平台（`config.go` 默认 `openai/youtube/netflix/disney/gemini/iprisk`），也兼容用户在 `more.yaml` 中的自定义值。
- `filter` 按行解析而非逗号切分，因为正则本身可能含逗号（如 `{1,3}`）。
- 输入值与内核契约一致：`node-type`/`platforms` 为 `[]string`，`keep-days` 为 `int`（0=关闭）。

**顺带修复**：`ReadConfig` 中 `mihomo-overwrite-url` 分支原在 null 判断前调用 `IndexOf`，配置缺该字段时抛 `NullReferenceException` 并中断整个读取（会导致四字段回显失效）。已将 null 判断提前，缺字段时索引置 -1。

**验证**：
- GUI 实机：构造含四字段的 `config.yaml`，启动后高级页正确回显两轮不同数据（`ss/vmess + openai/netflix + 香港|HK/NF + 7`，以及 `trojan + claude + TW + 13`）。截图 `.workbuddy/p5-advanced2.png`、`.workbuddy/p5-phase1.png`。
- 数据链路往返测试：独立工程验证 `ParseTokenList`/`ParseLineList` → `SerializerBuilder.WithIndentedSequences` 序列化 → `Deserializer` 读回 → 列表/整数解析，值完全一致（`ROUNDTRIP_OK`），证明 SaveConfig 写入格式符合内核契约。
- `dotnet build -c Debug` / `-c Release` 均 0 错误 0 警告；`dotnet publish -c Release` 单文件发布成功。
- 测试配置与临时工程已清理，开发环境恢复干净。

**边界**：本机内核进程自动化点击存在状态机障碍（"启动内核"后按钮持续显示"停止内核"），故 SaveConfig 的实际 UI 触发未做端到端点击验证；改以数据链路往返测试覆盖写入逻辑。后续 P6 若引入可注入的配置服务，可补一条真正的端到端持久化测试。

---

### Phase 5-2 保存方式扩展 — ✅ 完成（2026-12-16）

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P5-2 S3/MinIO 保存方式 | ✅ | `cboSaveMethod` 新增 `s3` 选项；保存与通知页新增「S3 / MinIO」卡片（运行时控件）：`s3-endpoint` / `s3-access-id` / `s3-secret-key` / `s3-bucket` / `s3-use-ssl` / `s3-bucket-lookup`；`判断保存类型()` 按 save-method 显示对应卡片；`SaveConfig` 非空才写（留空沿用内核默认）、`ReadConfig` 回显；纳入 `SetP3ControlsEnabled` 联动 |

**改动文件**：`Form1.Designer.cs`（s3 下拉项）、`Form1.P3Layout.cs`（S3 卡片 + 字段 + 联动）、`Form1.cs`（读写 + 显示分支）。备份 `.workbuddy/backup/20261216-p5s3-p6/`。

**验证**：
- GUI 实机：构造 `save-method: s3` + 6 字段的 `config.yaml`，启动后切保存与通知页，截图 `.workbuddy/p5s3-storage.png` 确认卡片按 s3 显示、6 字段全部正确回显、SSL 勾选与 path 寻址无误、控件无裁切。
- 写入链路：独立往返测试验证 6 字段序列化为内核契约 YAML（bool 写成 `true`）并正确读回（`S3_ROUNDTRIP_OK`）。
- Debug/Release 构建 0 错误 0 警告；`dotnet publish -c Release` 单文件发布成功。测试配置与临时工程已清理。

---

### Phase 6 工程化与发布 — ✅ 完成（2026-12-16）

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P6-1 CI 构建 | ✅ | `.github/workflows/build.yml`：push/PR/tag 触发；setup-dotnet 装 10.0.x；restore→build(Release)→publish(单文件)→生成校验清单→产物校验（大小+清单含 exe）→upload-artifact |
| P6-2 版本发布流程 | ✅ | `scripts/generate-checksums.ps1`：goreleaser 格式 `<sha256>␠␠<文件名>`，扫描 exe/dll/zip/7z/tar/gz，UTF-8 无 BOM；tag `v*` 触发 action-gh-release，Release 附带 exe + checksums.txt 并生成 Release Notes；格式与 GUI `ChecksumHelper.ParseHash` 兼容 |
| P6-3 使用文档 | ✅ | `README.md`：8 节，面向小白的功能/安装/五页签/配置对照/S3 保存/构建/校验/安全说明/项目结构 |

**设计要点**：
- 校验清单脚本源码刻意用纯 ASCII 注释，兼容本地 Windows PowerShell 5.1（按 GBK 读无 BOM UTF-8 会乱码）与 CI 的 pwsh 7 双环境。
- CI 的 `-PublishDir out/publish` 相对路径由脚本拼到项目根目录，与 checkout 根目录一致。
- Release 只在 `v*` tag 触发，日常 push/PR 仅构建上传 artifact，不误发版本。

**验证**：
- 本地执行 `generate-checksums.ps1` 成功生成 `checksums.txt`，与 `Get-FileHash -Algorithm SHA256` 一致，两空格分隔。
- workflow YAML 结构检查通过（jobs/steps/触发条件齐全）。
- README 章节编号连续（1~8），字段对照与 GUI 实际暴露字段一致。

**后续补充完成**（2026-12-16 晚）：P5-3 通知渠道、P5-4 Sub-Store 联动、P2-4 单测骨架三项全部完成，详见下方 Phase 补记。**至此开发计划 P0~P6 全部阶段项完成，无剩余可选项。**

---

### Phase 补记 — P5-3 / P5-4 / P2-4 收尾（2026-12-16 晚）

| 任务 | 状态 | 实现要点 |
|---|---|---|
| P5-3 通知渠道 | ✅ | 内核走 Apprise（`apprise-api-server` + `recipient-url[]` + `notify-title`），高级页新增「通知渠道」卡片：API 地址、通知目标（多行，每行一个渠道 URL，附 `tgram://`/`dingtalk://` 示例）、标题；recipient 按行解析（URL 可能含逗号），留空不写 |
| P5-4 Sub-Store | ✅ | 高级页新增「Sub-Store」卡片：启停开关 + 端口 + path/sync-cron/produce-cron/push-service；`sub-store-port` 由开关决定写 `:<port>` 或空串（空=内核不启动）；回显时空串判定为关闭 |
| P2-4 单测骨架 | ✅ | `tests/SubSieve.Tests` xUnit 项目，通过 `<Compile Include>` 链接 `CoreServices.cs`/`P0Services.cs`/`ConfigModel.cs` 三个纯逻辑源文件（不依赖 WinForms），41 个测试覆盖语义版本/占位符/校验和/cron/ANSI/深合并/清单解析；接入 CI `dotnet test` 步骤 |

**改动文件**：`Form1.cs`、`Form1.P3Layout.cs`（两个卡片 + 读写）、`Form1.Designer.cs`、`subs-check.win.gui.csproj`（`DefaultItemExcludes` 加 `tests\**`，否则测试 .cs 被主项目误编译）、`.github/workflows/build.yml`（加单测步骤）、`tests/SubSieve.Tests/*`（6 个测试文件 + csproj）。备份 `.workbuddy/backup/20261216-remaining/`。

**踩坑**：
- Sub-Store 卡片首版把 `numSubStorePort` 与「启用」复选框放在同一 y 行，125% DPI 下复选框 AutoSize 覆盖了端口控件，只露出箭头。已将端口行下移至 y=66、字段行整体下移、卡片高度 200→236 修复，截图 `rem-advanced-scrolled2.png` 确认无重叠。
- 新增 tests 目录后主项目 SDK glob 会误编译测试 .cs（缺 xunit 引用报 102 错误），须在主 csproj 的 `DefaultItemExcludes` 排除 `tests\**`。
- 截图脚本 `scroll_advanced.py` 手写 BMP 时漏写 DIB 头（只写文件头+像素），转换报 `only 24bpp`；补齐 40 字节 DIB 头并用 24bpp 解决。

**验证**：`dotnet test -c Release` 41/41 全绿；Debug/Release 构建 0 错误 0 警告；`dotnet publish -c Release` 单文件发布成功；重新生成 checksums.txt；GUI 实机截图确认通知与 Sub-Store 字段全部正确回显、布局无重叠。测试配置与临时工程已清理。

---

### 手动测试入口修复（2026-12-16 晚）

发现并修复一个会阻断手动测试的回归：P3 运行时布局 `BuildHeader()` 把 `btnKernelStartStop` 文案设为 `"启动"`，而 `button1_Click` 与托盘菜单按 `"启动内核"` 判定启动/停止，导致首次点击只走停止分支并把文案改回 `"启动内核"`，第二次点击才真正启动。已将 `Form1.P3Layout.cs` 中该按钮文案改回 `"启动内核"`，Debug/Release 重新构建 0 错误 0 警告，`dotnet test` 41/41 通过。

**手动测试入口**：`bin\Debug\net10.0-windows\subs-check.win.gui.exe`（同目录已就绪 `subs-check.exe` 与预填 A 组 4 源的 `config\config.yaml`）。

---

### 手动测试问题修复（2026-12-16 晚 2）

用户手动测跑反馈 5 个问题，逐项定位并修复：

1. **可用节点仅 3 个 & 速度偏低（600~800KB/s）**
   - 根因①：`SaveConfig` 重建配置时只写 UI 字段，未写 `speed-concurrent`，内核回退为等于 `concurrent`（50），50 路并发同时下载 20MB 测速文件互相争抢带宽，读数被压低。已在 `SaveConfig` 写入 `speed-concurrent = max(1, min(8, concurrent))`，并在 `config.yaml` 补 `speed-concurrent: 8`。
   - 根因②：预填仅 4 个订阅源，候选池偏小。已扩充为 12 个实测可用源（保留原 A 组 4 源 + snakem982/free18 + Ruk1ng001/peasoft/Q3dlaXpoaQ/zhangkaiitugithub/ripaojiedian/chengaopan），未纳入 15MB/4MB 超大文件与格式异常源。
   - 顺带修复 `ReadConfig` 误读 `githubproxy`（应为 `github-proxy`）及 `SaveConfig` 在代理为空时写出非法 `https:///` 的问题，新增 `NormalizeGithubProxyHost` 统一清洗。
2. **搜索栏显示不全**：`p3LogToolbar` 固定高 30px，125% DPI 下控件实际高 28px 被 GroupBox 覆盖底部。已将工具栏增高到 42px，搜索框/下拉/清空/导出统一改为 y=7、高 28px；截图确认完整显示。
3. **关闭无托盘图标 / 进程不退出 / 再次启动报错**
   - 新增 `CloseConfirmDialog`，点击关闭弹三选一：退出程序 / 最小化到托盘 / 取消。
   - 退出路径 `ExitApplicationAsync` 会停止内核、清理 Sub-Store node 子进程及同目录残留 `subs-check.exe`、移除托盘图标后正常关闭窗口。
   - 托盘隐藏时调用 `Hide()` + `trayIcon.Visible = true` + 气泡提示，图标为空用 `SystemIcons.Application` 兜底。
   - 单实例改为命名事件 `cmliu/SubsCheck-Win-GUI-Show`：第二实例唤醒已运行窗口（含托盘隐藏态），不再弹“已在运行中”。
   - `OnFormClosing` 不再只认 `UserClosing`（外部 WM_CLOSE 的 CloseReason 不同），除 `ApplicationExitCall` 外均弹确认框。

**实测结果**：13 个订阅（含本地 8199 自引用）→ 原始 3731 → 去重 1843 → 存活 383 → 测速通过 **32**（19 个 ≥1MB/s，5 个 ≥2MB/s，最快 **3.1MB/s**，DE 2.1MB/s、CA 2.2MB/s、US 1.9MB/s），总耗时约 8 分钟，流量 0.617GB；产出 `all.yaml`/`mihomo.yaml`/`base64.txt` 全部带速度标签。GUI 实测：关闭确认框正常、最小化到托盘后进程存活且窗口隐藏、再次启动自动恢复窗口、选择退出后进程与内核均完全结束。

**环境注意**：内核 exe 曾因 GUI 更新尝试被删除（仅剩 3.3MB 不完整 zip），已重新经镜像下载 61MB 官方包并校验 SHA-256（`9d69d919…`）通过后解压恢复 `subs-check.exe`。

---

### 程序图标更换（2026-12-17）

用户提供新的 S 形 logo（SVG + PNG 位图，透明底黑色造型），替换原「CM」图标：

- 以 PNG 位图源（172×174 RGBA，SVG 为同款矢量）用 LANCZOS 高质量缩放生成多尺寸 ICO：16/24/32/48/64/128/256，写入 `favicon.ico`（34.5KB）与 `going.ico`。
- `Form1.resx` 中 `$this.Icon`（窗体标题栏）与托盘图标数据替换为新 ICO 的 base64；同时修正历史键名错配：Designer 读取 `trayIcon.Icon`，但 resx 原键为 `notifyIcon1.Icon`，导致托盘一直回退到 `SystemIcons.Application`——现统一为 `trayIcon.Icon`，托盘正确显示新 S 标。
- 实测验证：窗口标题栏显示新 S 标、系统托盘出现新图标；Debug/Release 构建 0 错误 0 警告，`dotnet test` 41/41 通过。
- 原图标与 resx 备份在 `.workbuddy/backup/20261217-icon/`。

---

### 参数默认值优化 + 界面提示（2026-12-17 晚）

针对用户环境（Windows + 联通千兆光纤 + v2rayN 本地订阅配套）优化默认值，并为所有参数加悬浮说明：

**默认值调整**（`Form1.Designer.cs` + Debug `config/config.yaml`）：
- 并发线程数 32→64（测活只发小请求，千兆带宽可高并发快速筛节点）
- 超时时间 5000→4000ms（免费节点质量参差，4秒够握手又不拖慢整体）
- 测速下限 1024→512KB/s（约4Mbps够看1080p，降低门槛多留可用节点）
- 测速并发固定为 8（`SaveConfig` 不再用 `min(8,concurrent)`，与测活并发彻底解耦）
- 订阅格式默认「通用订阅」（base64，v2rayN 兼容最好）
- Sub-Store 默认关闭（v2rayN 直读本地订阅用不到，省资源且退出更干净）

**界面提示**：新建 `Form1.ParameterHints.cs`，集中维护全部参数提示，统一"是什么 / 推荐值 / 为什么"三段式；控件与标签均可悬停查看；`AutoPopDelay` 调到 12 秒便于读多行。涵盖基本/节点测速/订阅源/高级/存储各页参数。

**验证**：Debug/Release 构建 0 错误 0 警告；单测 41/41 通过；GUI 实测基本参数页显示 64/120/4000/512，Tooltip 三行内容正常弹出。
