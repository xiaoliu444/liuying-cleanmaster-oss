# 流萤PC清理优化助手 (Liuying PC Clean Master)

> 一款面向 Windows 10/11 的轻量系统清理与优化工具，独立原生 C# (WinForms)，无 PowerShell 依赖，绿色单文件。
>
> A lightweight Windows 10/11 cleanup & optimization tool written in native C# (WinForms). Single executable, no PowerShell dependency.

## 功能 / Features

- **系统清理**：垃圾文件、浏览器缓存、系统日志、更新残留等（带安全白名单，不误删已安装软件数据）
- **软件卸载**：读取系统卸载列表，支持批量卸载、残留清理、重启后删除
- **性能模式**：普通/电竞模式、CPU 频率策略、内存整理、显卡超频预设、厂商性能软件自适应（OMEN / 联想 / 华硕 / 戴尔 / 微星 / 宏碁等）
- **BIOS 信息**：展示 BIOS/主板信息，一键重启进入 UEFI；按设备形态渲染 3D 主板示意图（游戏本 / 台式机 / 轻薄本）
- **硬件监控**：CPU / GPU / 内存 / 硬盘实时状态与温度（打开对应页面才采样）
- **更新**：内置版本检查、软件内下载、SHA-256 校验、自动移动到桌面并改名
- **低误报设计**：不自启动、不后台常驻、不自复制、不写开机启动/服务/计划任务；关闭窗口即退出
- **字体调节**：85%–130% 字号，适配高分屏与小屏

## 源码 / Source

- Gitee（公开，MIT）：https://gitee.com/numericcode/liuying-cleanmaster-oss
- 许可证：MIT（`LICENSE`）
- 构建：`build/build.ps1`（Windows + .NET Framework 4.x，无需第三方依赖）
- 代码签名：正在申请 SignPath Foundation 免费开源签名（见 `docs/SIGNING_APPLICATION.md`）

## 下载 / Download

- 官网：https://liuying-cleanmaster.surge.sh
- 镜像：https://firefly-cleanmaster.surge.sh
- Gitee 发行版：https://gitee.com/numericcode/liuying-cleanmaster/releases

## 构建 / Build

环境：Windows + .NET Framework 4.x（`csc.exe`）。

```powershell
# 1. 生成占位资源（仓库不包含第三方美术/音频素材）
powershell -ExecutionPolicy Bypass -File build/make-placeholders.ps1

# 2. 编译
powershell -ExecutionPolicy Bypass -File build/build.ps1
```

输出：`build/out/LiuyingCleanMaster.exe`。

说明：
- 仓库只包含**源码与构建脚本**，不包含角色立绘、背景图、语音等第三方素材；构建脚本会生成占位资源，便于编译与 CI。
- 正式发行版需要管理员权限（清理系统文件、卸载软件、读取 BIOS），清单文件见 `build/native.manifest`。

## 安全与杀软误报 / Security & False Positives

本项目为**未购买商业数字签名的个人开源项目**，部分安全软件可能误报。我们正在申请开源代码签名（SignPath Foundation），签名后发行包发布者会显示为相应基金会。

- 程序不联网上传任何数据；仅访问官网版本文件检查更新
- 不收集、不存储个人数据
- 详见 [docs/PRIVACY.md](docs/PRIVACY.md) 与 [docs/SECURITY.md](docs/SECURITY.md)

## 开源协议 / License

MIT License，见 [LICENSE](LICENSE)。第三方美术/音频素材不在本协议范围内（未包含于仓库）。

## 贡献 / Contributing

欢迎 Issue / PR，见 [docs/CONTRIBUTING.md](docs/CONTRIBUTING.md)。

## 代码签名 / Code Signing

项目已按 SignPath Foundation（免费开源代码签名）要求整理：见 [docs/SIGNING_APPLICATION.md](docs/SIGNING_APPLICATION.md)。
