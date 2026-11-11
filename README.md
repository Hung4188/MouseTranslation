# MouseTranslation 划词翻译

Windows 全局划词翻译工具：用鼠标左键选中任意程序里的英文文本，松开后自动在选区旁弹出简体中文翻译。

## 功能

- 全局生效：浏览器、Word、PDF、记事本、VSCode、聊天软件等任何可选中文本的地方
- 鼠标左键拖动选中英文 → 松开即翻译
- 弹窗就近显示，点击弹窗外的任意位置自动关闭
- 翻译结果不自动写入剪贴板（划词时仅短暂借剪贴板取原文，取完恢复原内容）
- 系统托盘常驻：启用/暂停、设置、退出
- DeepSeek API 翻译，密钥用 Windows DPAPI 加密保存在本机（`%APPDATA%\MouseTranslation\config.json`）

## 使用

1. 首次启动会自动弹出设置窗口，粘贴 DeepSeek API key（在 platform.deepseek.com 创建），点「测试连接」确认后点「保存」。
2. 在任意软件里用鼠标左键选中英文，松开即可看到中文翻译。
3. 右键托盘图标可「启用/暂停」「设置」「退出」。

## 构建

需要 .NET 8 SDK。

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

产物：`bin\Release\net8.0-windows\win-x64\publish\MouseTranslation.exe`（单文件、免安装运行时）。

## 技术栈

- C# / WPF，目标框架 `net8.0-windows`
- 全局低层鼠标钩子（`WH_MOUSE_LL`）检测划选
- 剪贴板取原文并恢复原内容
- 翻译后端为可插拔接口 `ITranslator`，当前实现为 DeepSeek API（`deepseek-chat`）
