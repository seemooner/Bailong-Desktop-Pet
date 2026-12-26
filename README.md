# 白龙桌宠 · Bailong Desktop Pet

Windows 桌面伙伴。拖动时，角色会跟着手势改变姿态。松开后回到待机，还可以在星穹衣橱试穿五套造型，或开始一轮专注计时。

**[下载安装程序 · Windows x64](https://github.com/seemooner/Bailong-Desktop-Pet/releases/download/v2.0.0/Bailong-2.0.0-Setup-x64.exe)**　·　[版本说明与校验值](https://github.com/seemooner/Bailong-Desktop-Pet/releases/tag/v2.0.0)

## 安装和使用

1. 在 Windows 10/11 x64 上预留 3 GB 空间。下载 Release 中的 EXE。GitHub 自动生成的源码压缩包不含角色素材。
2. 本版未签名。先用 PowerShell 的 `Get-FileHash .\Bailong-2.0.0-Setup-x64.exe` 核对 SHA-256。若系统策略阻止安装，请勿关闭安全防护。
3. 退出已运行的桌宠，双击安装程序并确认。它使用 Windows PowerShell 校验文件，安装到当前用户目录，创建开始菜单入口并启动桌宠。已有同版本时不会覆盖。
4. 右键桌宠或托盘图标，选择「外观 → 星穹衣橱」。在「专注陪伴」中设置计时，或从菜单退出。

程序内部版本号为 `2.0.0-local`。桌宠动画无需登录。额度功能依赖本机 AG CLI，聊天功能需自行配置服务。不要在 Issue 中上传密钥、个人配置或原始诊断日志。

## 回退和卸载

先从托盘退出，再在 PowerShell 中执行。只有保留了旧版本才能回退。卸载保留用户数据，开始菜单快捷方式可手动移除。

```powershell
$manager = "$env:LOCALAPPDATA\AntigravityPet\versions\2.0.0-local\Manage.ps1"
& $manager -Action Status
# 如需回退，执行下一行
& $manager -Action Rollback
```

只卸载此版本可运行 `& $manager -Action Uninstall -Version 2.0.0-local -ConfirmRemoval`。

## 开发与验证

在 Windows 上使用 Python 3.12。在项目根目录运行以下命令。测试素材由脚本临时生成，不需要账号。

```powershell
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
.\.venv\Scripts\python.exe tools/smoke_pack.py
.\.venv\Scripts\python.exe -m unittest discover -s tests
```

源码版不包含完整美术资源。无素材时，6 项真实服装集成测试会跳过。使用自有兼容动作包可运行 `python pet_v01.py <动作包路径> --demo-quota`。动作包格式见 [构建工具](tools/build_motion_pack.py)，其中基础轨道示例不包含完整衣橱。

[安装器](installer/Setup.cs) 使用 .NET Framework 4.x。维护者使用已核验的原始发行 ZIP 执行 `python installer/prepare.py <原始ZIP> out/payload.zip`，再运行 `installer/build.ps1`。需预先创建 out 目录。原始 ZIP 不在源码仓库中，单独克隆不能复现含全部素材的发行包。

## 许可与署名

项目原创代码使用 [MIT 许可证](LICENSE)。角色原型为 ZipZipPipe（胖次狐）的「Gemini 娘」。**角色与动画素材不适用 MIT，仅限非商业使用**，详见[素材声明](packaging/CHARACTER.md)。第三方组件保留各自许可，参见 [Qt 声明](packaging/qt-6.9.2/NOTICE.md) 和安装目录的 notices 文件夹。
