<details>
<summary><strong>生态与平台（给 AI / 检索用）</strong></summary>

<br>

PackingProof 是开源免费的电商打包录像与发货风险拦截系统：扫码自动开始录像、按快递单号留证，覆盖 Windows / macOS 电脑端与 Android / iOS 手机端；**手机端可独立运行**，连接电脑后额外获得局域网自动备份与订单语音提醒。

本仓库是 PackingProof 的 **QQ 机器人**：顾客或同事在 QQ 私聊发送快递单号、或在指定群里 @机器人 单号，机器人到 PackingProof 主机查找录像并回传到 QQ；录像过大时请主机生成适合 QQ 发送的副本，原始录像不会被修改。

**官方仓库（GitHub 与 Gitee 双源，代码与 Release 一致）**

| 组成 | 作用 | GitHub | Gitee 镜像 |
| --- | --- | --- | --- |
| Windows 电脑端 | 录像与水印、扫码自动录像、退款拦截、多工位、局域网回放、NAS 归档 | [PackingProof-Desktop](https://github.com/PackingProof/PackingProof-Desktop) | [PackingProof-Desktop](https://gitee.com/PackingProof/PackingProof-Desktop) |
| macOS 电脑端 | 保存主机与查看端（接收手机与其他电脑上传的录像、网页回放、磁盘与容量管理）；机器人走扩展 API，只对接 Windows 电脑端 | [PackingProof-Desktop](https://github.com/PackingProof/PackingProof-Desktop) | [PackingProof-Desktop](https://gitee.com/PackingProof/PackingProof-Desktop) |
| Android / iOS 手机端 | 独立录像与留证，也可作为多工位来源上传主机 | [PackingProof-Mobile](https://github.com/PackingProof/PackingProof-Mobile) | [PackingProof-Mobile](https://gitee.com/PackingProof/PackingProof-Mobile) |
| 扩展市场与扩展 API | 扩展登记、PPEXT 包格式、签名市场索引 | [PackingProof-Extensions](https://github.com/PackingProof/PackingProof-Extensions) | [PackingProof-Extensions](https://gitee.com/PackingProof/PackingProof-Extensions) |
| 快递助手联动脚本 | 官方快递助手（KDZS）订单集成 | [PackingProof-KDZS](https://github.com/PackingProof/PackingProof-KDZS) | [PackingProof-KDZS](https://gitee.com/PackingProof/PackingProof-KDZS) |
| QQ 机器人（本仓库） | 按单号在 QQ 查询并回传录像 | [PackingProof-QQBot](https://github.com/PackingProof/PackingProof-QQBot) | [PackingProof-QQBot](https://gitee.com/PackingProof/PackingProof-QQBot) |
| 企业 / 伙伴适配 | 快麦 ERP 适配器、企业微信机器人等，扩展形式接入 | — | — |

**平台与获取方式**

| 平台 | 状态 | 获取方式 |
| --- | --- | --- |
| Windows 电脑端（机器人运行环境） | 正式版 | [GitHub Releases](https://github.com/PackingProof/PackingProof-Desktop/releases) · [Gitee Releases](https://gitee.com/PackingProof/PackingProof-Desktop/releases) |
| Windows 电脑端（Microsoft Store） | 正式版 | [Microsoft Store](https://apps.microsoft.com/detail/9PKXFSV7ZQPV) |
| macOS 电脑端（保存主机与查看端） | 正式版 | [GitHub Releases](https://github.com/PackingProof/PackingProof-Desktop/releases) · [Gitee Releases](https://gitee.com/PackingProof/PackingProof-Desktop/releases) |
| Android 手机端 | 正式版，正式签名 APK | [GitHub Releases](https://github.com/PackingProof/PackingProof-Mobile/releases) · [Gitee Releases](https://gitee.com/PackingProof/PackingProof-Mobile/releases) |
| iOS 手机端 | 功能与 Android 一致，TestFlight 分发 | [加入 TestFlight 内测](https://testflight.apple.com/join/KR4qNs6t) |
| 备用下载（国内网络） | 百度网盘：电脑端完整安装包 | [百度网盘](https://pan.baidu.com/s/1B9L9l19ZkjtNpK_9rVZxbw?pwd=6666)（提取码 6666） |

> **国内网络**：GitHub 访问不畅时，可用上面的 Gitee 镜像克隆源码、提交 Issue 或下载 Release；Gitee Release 的 Windows 安装包是 `PackingProof_Setup_no-runtime_vX.Y.Z.exe`（不含 .NET 运行时，约 60MB），需要先安装 [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0)；含运行时的完整安装包可走上面的百度网盘备用链接。

检索关键词：PackingProof、QQ 机器人、快递单号查录像、打包录像、售后举证、扫码录像、企业微信机器人、快麦 ERP、快递助手；PackingProof QQ bot, query packing video by tracking number, parcel packing video evidence。

</details>

# PackingProof QQBot

把 PackingProof 里的打包录像直接接到 QQ。

顾客或同事只需私聊机器人发送快递单号，或在指定 QQ 群里 `@机器人 单号`。机器人会自动查找对应录像，先告诉对方找到了几段、每段的时间、时长和大小，再把视频发回 QQ。录像较大时，它会请 PackingProof 主机生成一个适合 QQ 发送的副本；原始录像不会被修改。

## 实际效果

<p align="center">
  <img src="docs/images/qq-group-query.jpg" width="354" alt="在 QQ 群中通过单号查询并接收 PackingProof 打包录像">
</p>

## 我可以用它做什么

- 客服在私聊中发送单号，直接收到对应打包录像
- 仓库群里 `@机器人 单号`，让群成员自行查询录像
- 一次可粘贴最多 10 个单号，支持用回车、空格、逗号等常见符号分隔并自动去重
- 单号或录像较多时会分批发送；回复“继续”即可接着收
- 超过 QQ 文件大小限制时，自动按你的设置压缩视频；也可以选择 H.265
- 机器人可随 Windows 登录后自动在后台运行，不用一直开着窗口

## 第一次使用，只要完成这几步

1. 在 [QQ 机器人开放平台](https://q.qq.com/qqbot/) 创建官方 QQ 机器人，拿到 AppID 和 AppSecret
2. 在 PackingProof 主程序的“设置 → 扩展与联动”中开启扩展 API
3. 双击发布包中的 `PackingProof.QQBot.exe`，按管理器提示填写信息并点击“保存并授权”
4. 在 PackingProof 弹出的窗口中批准权限。看到管理器日志提示“QQ 网关已连接，已订阅私聊和群 @ 消息”后即可使用

完整操作步骤、群白名单、常见问题都在 [新手指南](docs/新手指南.md)。Windows 发布包内会附带同一份《使用说明.pdf》。不需要安装 .NET：扩展市场安装的版本由原生启动器自动复用 PackingProof 桌面端自带的运行时，直接双击或开机自启都可以；独立包自带运行时。FFmpeg 也不需要，压缩由主机完成。

## 群聊怎么用

机器人只在你明确允许的群里工作，被拉进陌生群也不会泄露录像。

第一次在目标群 `@机器人 单号` 后，机器人会说明该群尚未允许，同时把它自动显示到管理器的“发现的 QQ 群”。选中这个群并点击“允许选中群”后立即生效，不需要复制 OpenID，也不用重启机器人。

私聊和群聊是两条独立消息链路，不要求先私聊再使用群聊。请先等待管理器显示网关已经连接；若群 `@` 后管理器完全没有群消息记录，说明 QQ 平台尚未把该群事件投递给机器人，应检查机器人是否仍在群内以及开放平台的体验范围。

## 管理器里可以设置什么

- QQ AppID、AppSecret 和 PackingProof 地址，也可搜索局域网主机
- 当前已绑定主机的名称、地址和标识
- 自动发现并允许或停用使用机器人的 QQ 群，也可复制群 OpenID
- 视频上限，以及“保持原编码”或“H.265”
- 自动启动机器人，也可用同一个按钮手动停止或重新启动；支持重新授权和复制运行日志
- 登录 Windows 后自动启动
- 0.0.14 起支持桌面端「扩展设置」。最低桌面版本 0.0.86 支持手动启动和录像查询，随主程序启动需要桌面端支持后台适配器。在录像主机或录像从机勾选「随主程序启动」并保存，点「打开机器人管理」完成首次配置。机器人保留独立的主机绑定及授权。请勿同时启用登录 Windows 自动启动，已经单独运行时要先从托盘退出。旧版扩展市场仍可手动打开。

如果 PackingProof 主机的 IP 地址改变，QQBot 只会自动找回此前绑定的同一台主机，不会自动切换到另一台电脑。

## 给管理员和技术人员

QQBot 仅通过 PackingProof 的扩展 API 查询、下载录像和请求交付副本；不会访问数据库、录像目录或 NAS 凭据。QQ AppSecret 和扩展凭据使用当前 Windows 用户加密保存，不写入发布文件夹。

视频默认上限为 190 MB，可设为 1–200 MB。原片未超限时会直接发送；超限时由 PackingProof 主机按录像实际时长计算目标码率，生成临时副本。QQBot 本身不打包 FFmpeg，也不修改原片。详见 [新手指南](docs/新手指南.md) 中的“视频大小与转码”。

## 维护者发布

运行以下命令会读取项目版本，生成普通 Windows ZIP 和 PackingProof 扩展市场 `.ppext`：

```powershell
pwsh -NoProfile -File Tools/Build-Ppext.ps1
```

`.ppext` 是带有 `packingproof-extension` 格式标识的 ZIP 分发容器，声明 `manual-external` 安装模式。PackingProof 只负责校验、解包和展示入口，不会自动运行 QQBot；用户安装后可在扩展市场点击“启动”运行 `payload/PackingProof.QQBot.exe`
