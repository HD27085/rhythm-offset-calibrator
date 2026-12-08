# 音游延迟校准 / Rhythm Offset Calibrator

跟着固定节拍点按，测出早拍或晚拍偏移。适合在音游里填写校准值前做一次粗测。

## 下载与运行

在本项目的 **Releases** 下载 `RhythmOffsetCalibrator.exe`，双击运行。支持 Windows 10/11，不需要安装或管理员权限。EXE 内嵌了完整网页，会用系统默认浏览器打开；推荐 Edge 或 Chrome。也可以直接用浏览器打开源码中的 `index.html`。

可用 Release 附带的 `SHA256SUMS.txt` 校验下载；在 PowerShell 执行 `Get-FileHash .\RhythmOffsetCalibrator.exe -Algorithm SHA256`，比对 SHA-256。EXE 未做 Authenticode 签名，Windows 可能提示未知发布者。

## 如何测量

1. 尽量使用和游戏相同的耳机或扬声器、输入设备。设定节拍速度（40–240 BPM）和音量。
2. 默认跟拍键是空格。要换键，测量前点击「更改按键」，再按一下想用的键，例如 `F`、`J` 或方向键；也可用鼠标或触屏点按。
3. 点击「开始测量」。先听 4 拍找节奏，从第 5 拍起只跟声音，每拍按一次。8 次有效跟拍后会显示推荐值；建议收满 16 次以上。
4. 点「停止测量」或按 `Esc` 可保留结果。重新测量会清空样本。

`+36 ms` 表示你通常比节拍晚按 36 毫秒。如果游戏把补偿值直接加到按键时间，就应使用相反符号（例：`−36 ms`）。以游戏的单位和正负号定义为准。结果包含你的跟拍习惯与当前浏览器、系统和设备的音频/输入路径，不是纯硬件延迟，建议进游戏后再微调。

## 数据与隐私

工具无需联网，不含账号、遥测、外部资源或上传功能。跟拍样本只在页面内存中保留；浏览器若允许，速度、音量和跟拍键仅保存到该浏览器的本地存储。启动器只把其内嵌页面写入 `%LOCALAPPDATA%\RhythmOffsetCalibrator\web\index.html` 以供浏览器打开。

## 从源码构建

在 Windows 10/11 的 PowerShell 中运行：

```powershell
.\build.cmd
```

构建使用 Windows 自带的 .NET Framework 4.x C# 编译器，不需要下载依赖。生成 `dist\RhythmOffsetCalibrator.exe` 和 SHA-256 校验文件。
