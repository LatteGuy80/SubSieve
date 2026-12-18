# SubSieve

Windows 上一款给 [subs-check](https://github.com/beck-8/subs-check) 内核用的图形界面（GUI）。它把内核那些需要手写 `config.yaml` 的配置搬到了窗口里点选，同时负责下载/更新内核、校验文件完整性、管理订阅源、看实时日志。

> 简单说：**subs-check 是干活的引擎，SubSieve 是它的仪表盘。**

---

## 1. 它能做什么

- **管理内核**：一键下载、启动、停止、更新 subs-check；下载后用官方 SHA-256 清单校验，防止下到损坏或被篡改的文件。
- **配置订阅源**：本地订阅链接 + 远程清单（`sub-urls-remote`），支持官方"小而美"源一键启用和 `{Ymd}` 日期占位符。
- **配置测速与过滤**：并发数、测速地址、节点协议白名单、流媒体平台、节点名正则过滤、历史保留天数。
- **多种保存方式**：本地、Gist、R2(Worker)、WebDAV、S3/MinIO。
- **通知与联动**：Apprise 多渠道通知（TG/钉钉等 100+）、Sub-Store 订阅同步启停与定时配置。
- **实时日志与状态**：日志分级着色、可拖拽分隔条调整日志区高度；底部状态栏显示进度、下次检查、节点数与真实内核版本。
- **自动更新**：GUI 自身的语义化版本比较更新检查。

---

## 2. 快速开始（小白向）

### 2.1 下载与运行

Release 页面提供两种包，按需要选一个：

| 包名 | 内容 | 适合 |
|---|---|---|
| **`SubSieve-win-x64-full.zip`（推荐）** | GUI + 内核 + 默认配置 + Sub-Store 运行资源，**解压即用** | 想直接开跑、不想等下载内核 |
| `SubSieve.exe` | 仅 GUI 单文件（自包含，无需装 .NET） | 已有内核 / 想自己更新内核 |

**完整包（推荐）**：下载后解压，双击 `SubSieve.exe` 即可，内核、配置、订阅源都已内置好。校验用同页 `checksums.txt`。

**单文件版**：下载 `SubSieve.exe`，它不需要另外安装 .NET 运行时。
- 校验（可选但推荐）：下载同页的 `checksums.txt`，在 PowerShell 里执行：

   ```powershell
   Get-FileHash .\SubSieve.exe -Algorithm SHA256
   ```

   把输出的哈希和 `checksums.txt` 里那一行对比，一致即可放心运行。

2. 双击 `SubSieve.exe` 启动。第一次启动程序会自动去 GitHub 下载匹配你系统架构（x64 / ARM64）的内核。

3. 在「订阅源」页签填入你的订阅链接，回到「常规」页签点 **启动内核**。

### 2.1.1 首次启动会被拦截？

程序首次运行会：

- 在当前目录创建 `config/`、`output/` 文件夹；
- 从 GitHub 下载 subs-check 内核（需要网络；国内如失败可在"高级"页配置 GitHub 代理）。

下拉框选 **本地** 保存即可先把结果存在本地 `output/` 目录，跑通后再配 Gist / R2 等。

### 2.2 五个页签速览

| 页签 | 用途 |
|---|---|
| **常规** | 并发、间隔、超时、保存格式、WebUI 等最常用参数，顶部还有状态卡片 |
| **节点与测速** | 节点查询/流媒体检测开关、保存数目、测速时间、测速地址、Clash 覆写 |
| **订阅源** | 本地订阅链接 + 远程清单，双击或点编辑打开双页签编辑窗 |
| **保存与通知** | 保存方式选择（本地/Gist/R2/WebDAV/S3）及对应参数、API Key |
| **高级** | GitHub 代理、WebUI/Sub-Store 端口、补充参数(more.yaml)、高阶检测项、检查更新/更新内核 |

顶部常驻按钮：**启动内核 / 立即检查 / WebUI / 复制订阅**。底部是日志区和状态栏。

- **关闭窗口**：点击右上角关闭会弹出三选一确认框——「退出程序」（同时停止内核并完全退出）、「最小化到托盘」（后台继续运行，托盘显示图标与气泡提示）、「取消」。
- **单实例**：程序已在后台/托盘运行时再次双击，会直接恢复已有窗口，不再报“已在运行中”。
- **测速并发**：测速并发固定为 8，与测活并发解耦，避免多路同时下载测速文件抢占带宽导致速度读数偏低。
- **参数提示**：每个参数框（及其标签）鼠标悬停都会显示说明——是什么、推荐值、为什么，按"千兆宽带 + v2rayN 本地订阅"场景给了推荐值。

### 2.3 开箱推荐默认值（千兆宽带 + v2rayN）

程序已按"Windows + 千兆光纤 + v2rayN 本地订阅"预设默认值，安装即可用：

| 参数 | 默认值 | 说明 |
|---|---|---|
| 并发线程数 | 64 | 测活并发，只发几 KB 请求，千兆下可调高快速筛完上千节点 |
| 检查间隔 | 120 分钟 | 2 小时一轮，平衡时效与流量 |
| 超时时间 | 4000 毫秒 | 免费节点质量参差，4 秒够握手又不拖慢整体 |
| 测速下限 | 512 KB/s | 约 4Mbps，够看 1080p，门槛放低多留节点 |
| 测速并发 | 8（固定） | 多路测速会抢带宽导致读数失真 |
| 测速时间 | 10 秒 | 采样越久越准 |
| 订阅格式 | 通用订阅 | base64，v2rayN 兼容性最好 |
| Sub-Store | 开启（默认） | 负责生成 base64.txt 通用订阅，v2rayN 必须依赖它 |

**v2rayN 配套用法**：
1. 保持「高级 → Sub-Store → 启用 Sub-Store」勾选（默认已开启），跑完一轮后内核会生成 `output/base64.txt`。
2. 在 v2rayN 里添加订阅，地址填 **`http://127.0.0.1:8199/base64.txt`**（通用订阅，只绑定本机，安全），再点"更新订阅（不通过代理）"即可导入节点。也可以直接点程序顶部的「复制订阅」按钮自动填入。
3. 注意：**不要用 `all.yaml`**——那是 Clash YAML 格式，v2rayN 会"获取成功但导入失败"。要用 Clash 客户端时才选 `http://127.0.0.1:8199/mihomo.yaml`。
4. 勾选"节点地址查询"后，节点名会带地区/速度标签，方便挑选。

---

## 3. 常见配置说明

### 3.1 订阅源（最重要）

- **本地订阅链接**：就是你的节点订阅地址，一行一个，写入内核的 `sub-urls`。
- **远程清单**：一个会返回"一批订阅链接"的 URL，写入 `sub-urls-remote`，内核每轮自动展开合并。
  - 支持官方"小而美"源一键启用。
  - 支持 `{Ymd}`、`{Y-m-d}`、`{Ymd±N}` 日期占位符，编辑窗里有预览。

### 3.2 保存方式（「保存与通知」页）

| 选项 | 需要填什么 |
|---|---|
| 本地 | 无需额外配置，结果存到 `output/` |
| gist | GitHub Token、Gist ID、API 镜像（可选） |
| r2 | Worker URL、Worker Token |
| webdav | 地址、用户名、密码 |
| **s3** | 服务地址、Access ID、Secret Key、Bucket、是否 SSL、寻址方式(auto/path/dns) |

### 3.3 高阶检测项（「高级」页）

| 字段 | 内核字段 | 说明 |
|---|---|---|
| 节点协议 | `node-type` | 如 `ss,vmess,vless`；留空测全部 |
| 流媒体平台 | `platforms` | 如 `openai,youtube,netflix`；留空用内核默认 |
| 节点名过滤 | `filter` | 每行一条正则；留空不过滤 |
| 历史保留天数 | `keep-days` | 0=关闭；N=复用近 N 天可用节点 |

> **重要**：这四个字段留空表示"不写入配置"，内核继续使用自己的默认值。这样既不会用空列表覆盖内核默认，也兼容你在 `more.yaml` 里的自定义值。

### 3.4 通知渠道（「高级」页）

内核通过 [Apprise](https://github.com/caronc/apprise) 推送通知，GUI 把它简化成三项：

| 字段 | 说明 |
|---|---|
| API 地址 | 你自己搭建的 Apprise API server，如 `https://notify.example.com/notify` |
| 通知目标 | 每行一个渠道 URL，如 `tgram://token/chat_id`、`dingtalk://secret@key`，支持 100+ 渠道 |
| 通知标题 | 自定义标题，留空用内核默认 |

三项全留空即不推送。渠道 URL 格式参考 Apprise 文档。

### 3.5 Sub-Store（「高级」页）

Sub-Store 用于把测速结果订阅同步到私有 Gist，方便在代理客户端里直接订阅。

- 勾选 **启用 Sub-Store** 并设端口（默认 8299）即启动；取消勾选则不启动。
- 访问路径：如 `/sub`，必须以 `/` 开头；留空关闭订阅分享。
- 同步 Cron / 生成 Cron：定时同步配置与处理订阅，如 `55 23 * * *`、`0 */2 * * *`。
- 推送服务：Sub-Store 的推送地址（含 token）。

> 修改 Sub-Store 配置需要**重启内核**才生效。

---

## 4. 目录结构

程序首次启动会在自身目录创建：

| 路径 | 作用 |
|---|---|
| `config.yaml` | 主配置（GUI 写入，内核读取） |
| `more.yaml` | 补充配置，用于写 GUI 未暴露的内核高级字段（GUI 不会覆盖） |
| `gui-settings.json` | GUI 自用状态（代理、开机自启等，不写入内核配置） |
| `subs-check.exe` | 下载的内核程序 |
| `output/` | 测速结果与历史快照 |

> 高级用户想配置 GUI 没暴露的字段（比如通知渠道、S3 之外的对象存储），直接编辑 `more.yaml`，内容会追加到内核配置且不会被 GUI 覆盖。

---

## 5. 从源码构建

需要 **.NET 10 SDK**（无需 Visual Studio）。

```bash
dotnet restore SubSieve.csproj
dotnet build SubSieve.csproj -c Release
dotnet publish SubSieve.csproj -c Release -o out/publish
```

产物是单文件自包含 exe：`out/publish/SubSieve.exe`（x64，用户无需另装 .NET）。

生成 SHA-256 校验清单：

```bash
pwsh scripts/generate-checksums.ps1 -PublishDir out/publish -OutFile out/publish/checksums.txt
```

CI 已配置在 `.github/workflows/build.yml`：push/PR 自动构建并上传产物；打 `v*` tag 会自动创建 Release 并附带 exe 与 `checksums.txt`。

---

## 6. 校验下载文件

Release 附带的 `checksums.txt` 为 goreleaser 格式（`<sha256>␠␠<文件名>`）。在 PowerShell 中校验：

```powershell
Get-FileHash SubSieve.exe -Algorithm SHA256
```

把输出的哈希值与 `checksums.txt` 中对应行比对，一致即文件完整。

GUI 下载内核时也会自动做同样的校验：不匹配就拒绝解压并提示。

---

## 7. 安全说明

- API Key 默认随机生成，不明文展示。
- GitHub Token、WebDAV 密码等凭据以 DPAPI 加密保存在本机（`gui-settings.json`），仅当前 Windows 用户可解密。
- 配置文件写入前会先备份，失败自动回滚。
- 内核进程停止时先尝试优雅关闭，超时才强制结束。

---

## 8. 项目结构

| 文件 | 作用 |
|---|---|
| `Form1.cs` / `Form1.Designer.cs` | 主窗体与事件逻辑 |
| `Form1.P3Layout.cs` / `.P3Log.cs` / `.P3Status.cs` | P3 重做的布局、日志面板、状态栏 |
| `P0Services.cs` | 内核包解析、校验和配置守护 |
| `ConfigModel.cs` | 内核 71 字段白名单与深合并 |
| `SecurityServices.cs` | 随机 key、DPAPI 加密 |
| `CoreServices.cs` | cron 纯函数、语义化版本比较 |
| `EditURLs.cs` | 订阅源编辑弹窗（本地链接 + 远程清单） |
| `CloseConfirmDialog.cs` | 关闭确认框（退出 / 最小化到托盘 / 取消） |
| `LogViewService.cs` / `UiControls.cs` | 日志控件与圆角面板等视觉组件 |
| `scripts/generate-checksums.ps1` | 发布校验清单生成 |
| `tests/SubSieve.Tests/` | xUnit 单测（41 项，CI 自动运行） |
| `.github/workflows/build.yml` | CI 构建、测试与 Release |

许可证见 [LICENSE](LICENSE)。开发计划与历史决策见 [SubSieve-开发计划.md](SubSieve-开发计划.md)。
