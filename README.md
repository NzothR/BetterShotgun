# BetterShotgun for Lethal Company V81

HexiBetterShotgun 0.3.4 适配 V81 的音效与命中接口，保留原插件 GUID、Pellets 配置和房主同步协议。房主和玩家都应使用相同版本。退出游戏后用 bin/HexiBetterShotgun.dll 替换原 DLL，避免同时加载旧版本。通过模组管理器启停，改动后重启。启动后检查 BepInEx 日志中的版本和联机配置同步记录。

## 构建

安装 .NET SDK 8 或更高版本，在 Bash 运行 `bash build.sh`。默认引用 Linux Steam 游戏目录与 r2modman 配置档 1 的 BepInEx 5。可用 MANAGED 和 BEPINEX_CORE 指定游戏 Managed 与 BepInEx/core 目录，CSC_DLL 可指定 Roslyn 编译器路径。编译时应使用 V81 游戏文件。
