# UE 插件编译工具

> [!NOTE]
> 本项目以及此文件由 [Claude Code](https://claude.ai/code) 全量生成。AI 使用声明详见 [AI-DECLARATION.md](AI-DECLARATION.md)。

用于编译和打包 Unreal Engine 插件的 GUI 工具，免去手动构造 RunUAT 命令行的麻烦。

## 功能

- 自动检测已安装的 UE 引擎版本（注册表 + 目录扫描）
- 选择 `.uplugin` 文件，自动生成输出路径
- 命令行实时预览，支持一键复制
- 多平台复选框（Win64 / Linux / Mac / Android / iOS）
- 编译日志实时输出，警告/错误高亮着色
- 深色 / 浅色主题切换

## 系统要求

- Windows 10 1809+ / Windows 11
- 如使用发布版（Pak/ 下的独立 exe）：无需任何依赖
- 如使用源码构建：需要 [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## 使用方式

### 直接运行

下载 `Pak/UEPluginBuildTool.exe`，双击启动。

### 源码构建

```bash
# 调试运行
dotnet run

# 发布到 Pak/ 目录
dotnet publish -c Release -r win-x64 --self-contained \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true \
  -o Pak
```

## 项目结构

```
UEPluginBuildTool/
├── App.xaml / App.xaml.cs       # 应用入口 + 主题切换
├── MainWindow.xaml / .xaml.cs   # 主窗口 UI + 编译逻辑
├── BuildRunner.cs               # 进程启动 / 输出捕获
├── CommandBuilder.cs            # RunUAT 命令行组装
├── EngineDetector.cs            # UE 引擎检测
├── Styles.xaml                  # 全局控件样式
├── app.ico                      # 应用图标
└── Pak/                         # 发布输出（Git 忽略）
```

## 技术栈

- C# / WPF (.NET 9)
- DWM API（窗口标题栏深色适配）
- Git LFS（二进制资源追踪）
