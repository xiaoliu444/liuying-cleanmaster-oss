# 免费开源代码签名申请指南

> 目标：让 Windows 发行包带上可信数字签名，显著降低 360/Defender 等杀软误报。

## 方案 A：SignPath Foundation（推荐，免费，证书由基金会持有）

**官方入口**
- 介绍：https://signpath.org/
- 申请：https://signpath.org/apply
- 条件：https://signpath.org/terms.html
- 开源社区方案：https://signpath.io/solutions/open-source-community

**资格要求（务必满足）**
1. 使用 OSI 认可的开源协议（本项目 MIT ✅）
2. 代码托管在公开仓库（GitHub / GitLab 等，SignPath 只信任其 CI 构建产物）
3. 无专有/闭源组件、无双重授权/商业条款
4. 签名团队必须是仓库维护者
5. 通过 CI（如 GitHub Actions）构建，SignPath 验证二进制来自该仓库

**项目现状**
- 开源仓库（Gitee，公开）：https://gitee.com/numericcode/liuying-cleanmaster-oss
- License：MIT（见仓库 LICENSE）
- 构建：`powershell -ExecutionPolicy Bypass -File build/build.ps1`（GitHub Actions 工作流已就绪）
- 注意：**SignPath 目前只接受 GitHub / GitLab 等仓库**，Gitee 不能直接申请，需要先镜像到 GitHub（免费）。

**申请步骤**
1. 注册 GitHub 账号（免费），用 GitHub 的 Import repository 从 Gitee 导入：
   - 打开 https://github.com/new/import
   - Source repository URL 填：`https://gitee.com/numericcode/liuying-cleanmaster-oss.git`
   - 仓库设为 Public，导入后确认 README/LICENSE/Actions 正常
2. 确认 `LICENSE` 为 MIT、仓库公开、包含构建脚本与 CI
3. 打开 https://signpath.org/apply 填表（需要你的账号/身份信息，我无法代填）
   - 项目名：流萤PC清理优化助手 / Liuying PC Clean Master
   - 仓库地址：<你的 GitHub 仓库 URL，例如 https://github.com/你的用户名/liuying-cleanmaster-oss>
   - License：MIT
   - 构建命令：`powershell -ExecutionPolicy Bypass -File build/build.ps1`
   - 维护者：<你的 GitHub 用户名>
   - 安全联系邮箱：256761972@qq.com
   - 申请理由：个人开源 Windows 清理工具，无商业签名，常被 360/Defender 误报为木马；希望获得基金会签名以提升可信度
4. 审批通常约 1 周；通过后按 SignPath 控制台配置 organization / project / signing policy / artifact configuration
5. 启用 `.github/workflows/signpath-release.yml` 的签名步骤（填入 secrets）
6. 之后发行包发布者显示为 SignPath Foundation，杀软误报会明显减少

**注意**
- 证书属于 SignPath Foundation，不是个人；需要遵守其规则（构建来源可验证等）
- 仓库中不要放第三方素材（本项目已用占位资源脚本代替）

## 方案 B：Certum Open Source Code Signing（免费个人证书）

- 介绍：https://www.certum.eu/en/certificates/open-source-code-signing/
- 面向开源开发者，需提交身份证明与项目信息，走人工审核
- 证书可导出/云签名，通常需年度续期
- 适合希望证书署名为自己/项目的场景；审核标准与费用政策以官网为准

## 申请前检查清单

- [x] MIT LICENSE
- [x] 公开可构建的源码 + 构建脚本
- [x] 占位资源生成脚本（不包含第三方美术/音频）
- [x] GitHub Actions 构建工作流
- [x] SignPath 签名工作流样例
- [x] 隐私政策 / 安全政策 / 贡献指南
- [ ] 你的 GitHub 公开仓库
- [ ] 你本人提交 SignPath / Certum 申请（需账号与身份验证）
