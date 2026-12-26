<h1 align="center">白龙桌宠</h1>
<p align="center"><strong>Bailong Desktop Pet · Windows 10 / 11 x64</strong></p>
<p align="center">把她拖到桌面一角，换一套喜欢的衣服，陪你专注 25 分钟。</p>

<p align="center">
  <a href="https://github.com/seemooner/Bailong-Desktop-Pet/releases/download/v2.0.0/Bailong-2.0.0-Setup-x64.exe"><strong>下载 V2.0 完整版 · EXE · 780 MiB</strong></a>
  &nbsp; · &nbsp; <a href="https://github.com/seemooner/Bailong-Desktop-Pet/releases/tag/v2.0.0">版本说明</a>
  &nbsp; · &nbsp; <a href="#下载安装">安装指南</a>
</p>

## 五种 Gemini 形象

五款原画均出自 **ZipZipPipe（胖次狐）**。下图和动作 GIF 由白龙桌宠渲染，每张图下方依次列出模型和衣橱名称。[原作出处与素材授权](packaging/CHARACTER.md)

<table>
<tr>
<td align="center"><img src="docs/media/rainbow.png" width="168" alt="Hydrogen（氢） · 彩虹长发与白色蓬裙"><br><strong>Hydrogen（氢）</strong><br>虹彩气球</td>
<td align="center"><img src="docs/media/carbon.png" width="168" alt="Carbon（碳） · 深紫双髻与黑钻礼裙"><br><strong>Carbon（碳）</strong><br>黑钻</td>
<td align="center"><img src="docs/media/volt.png" width="168" alt="Argon（氩） · 紫色护目镜与短外套"><br><strong>Argon（氩）</strong><br>紫电工坊</td>
<td align="center"><img src="docs/media/original.png" width="168" alt="Gemini 本体 · 星饰与紫色披肩"><br><strong>Gemini 本体</strong><br>星穹礼服</td>
<td align="center"><img src="docs/media/soda.png" width="168" alt="Neon（氖） · 蓝色发带与汽水色短裙"><br><strong>Neon（氖）</strong><br>晴空汽水</td>
</tr>
</table>

<p align="center">右键桌宠或托盘图标，选择 <strong>外观 → 星穹衣橱</strong>。试穿后点「应用造型」，下次启动会记住你的选择。</p>

## 动作演示

<table>
<tr>
<td align="center"><img src="docs/media/wave_both.gif" width="260" alt="虹彩气球造型抬起双手打招呼"><br><strong>双手打招呼</strong></td>
<td align="center"><img src="docs/media/stretch_rub.gif" width="260" alt="紫电工坊造型揉眼后伸展双臂"><br><strong>揉眼伸懒腰</strong></td>
<td align="center"><img src="docs/media/drink.gif" width="260" alt="星穹礼服造型捧杯喝饮料"><br><strong>喝饮料</strong></td>
</tr>
</table>

左键按住桌宠即可拖动。抓起时，正在播放的动作会过渡到抓取姿态，松开后她会落回桌面。右键打开「专注陪伴」，可选择 15、25 或 45 分钟，也可以单独休息 5 分钟。

## 下载安装

**Windows 10 / 11 64 位** · 预留 3 GB 空间 · 内含五套服装和运行环境 · 无需安装 Python

1. **下载**　点击 [下载完整版](https://github.com/seemooner/Bailong-Desktop-Pet/releases/download/v2.0.0/Bailong-2.0.0-Setup-x64.exe)。如果从 [发布页](https://github.com/seemooner/Bailong-Desktop-Pet/releases/tag/v2.0.0) 下载，请在 **Assets** 中选择 `Bailong-2.0.0-Setup-x64.exe`。两个 **Source code** 压缩包只供开发使用。
2. **校验**　安装程序未签名。按下方步骤核对 SHA-256，若不一致请停止安装。若系统策略阻止运行，请勿关闭安全防护。
3. **安装**　先从托盘退出正在运行的桌宠，再双击 EXE，确认安装位置和素材使用范围。安装器通过 Windows PowerShell 校验文件，完成后自动启动。
4. **再次启动**　在开始菜单搜索 **白龙桌宠 2.0**。要退出时，右键托盘图标选择「退出」。

<details>
<summary><strong>如何核对下载文件？</strong></summary>

在下载目录中打开 PowerShell，运行以下命令。输出应为 `True`。

```powershell
(Get-FileHash ".\Bailong-2.0.0-Setup-x64.exe" -Algorithm SHA256).Hash -eq "792DC0DDF7A60030E17DA8AB8AFF5F6D9E4740C362D5C42AF2891121D1B6FD72"
```

</details>

<details>
<summary><strong>提示版本已存在，或找不到启动入口？</strong></summary>

程序内部版本号为 `2.0.0-local`。安装器不会覆盖已有同版本。按 `Win + R`，粘贴以下路径并回车，即可打开已安装的桌宠。

```text
%LOCALAPPDATA%\AntigravityPet\versions\2.0.0-local\AntigravityPet.exe
```

</details>

<details>
<summary><strong>需要登录或配置 API 吗？</strong></summary>

桌宠动画、换装和专注计时无需登录。额度功能依赖本机 AG CLI，聊天功能需要自行配置服务。反馈问题时，请勿上传密钥、个人配置或原始诊断日志。

</details>

<details>
<summary><strong>如何回退或卸载？</strong></summary>

先从托盘退出，再在 PowerShell 中执行。只有保留了旧版本才能回退。卸载保留用户数据，开始菜单快捷方式可手动移除。

```powershell
$manager = "$env:LOCALAPPDATA\AntigravityPet\versions\2.0.0-local\Manage.ps1"
& $manager -Action Status
# 如需回退，执行下一行
& $manager -Action Rollback
```

只卸载此版本可运行 `& $manager -Action Uninstall -Version 2.0.0-local -ConfirmRemoval`。

</details>

## 开发与验证

<details>
<summary>搭建 Python 环境、运行测试和构建安装程序</summary>

在 Windows 上使用 Python 3.12。在项目根目录运行以下命令。测试素材由脚本临时生成，不需要账号。

```powershell
py -3.12 -m venv .venv
.\.venv\Scripts\python.exe -m pip install -r requirements.txt
.\.venv\Scripts\python.exe tools/smoke_pack.py
.\.venv\Scripts\python.exe -m unittest discover -s tests
```

源码版不包含完整美术资源。无素材时，6 项真实服装集成测试会跳过。使用自有兼容动作包可运行 `python pet_v01.py <动作包路径> --demo-quota`。动作包格式见 [构建工具](tools/build_motion_pack.py)，其中基础轨道示例不包含完整衣橱。

[安装器](installer/Setup.cs) 使用 .NET Framework 4.x。维护者使用已核验的原始发行 ZIP 执行 `python installer/prepare.py <原始ZIP> out/payload.zip`，再运行 `installer/build.ps1`。需预先创建 out 目录。原始 ZIP 不在源码仓库中，单独克隆不能复现含全部素材的发行包。

</details>

## 许可与署名

项目原创代码使用 [MIT 许可证](LICENSE)。五款 Gemini 角色原画均由 ZipZipPipe（胖次狐）创作。**角色与动画素材不适用 MIT，仅限非商业使用**，详见[素材声明](packaging/CHARACTER.md)。第三方组件保留各自许可，参见 [Qt 声明](packaging/qt-6.9.2/NOTICE.md) 和安装目录的 notices 文件夹。

[Gemini 本体原作《AI娘化》第 5 张](https://www.pixiv.net/artworks/148186519) · [作者关于二次创作的说明](https://www.bilibili.com/video/BV1bARXBYEZz/)。本页展示图和动作 GIF 与角色素材适用相同的使用限制。
