# BetterShotgun for Lethal Company V81

HexiBetterShotgun 0.3.4 适配 V81 的音效与命中接口，保留原插件 GUID、Pellets 配置和房主同步协议。房主和玩家都应使用相同版本。退出游戏后用 bin/HexiBetterShotgun.dll 替换原 DLL，避免同时加载旧版本。通过模组管理器启停，改动后重启。启动后检查 BepInEx 日志中的版本和联机配置同步记录。

## 构建

安装 .NET SDK 8 或更高版本，在 Bash 运行 `bash build.sh`。默认引用 Linux Steam 游戏目录与 r2modman 配置档 1 的 BepInEx 5。可用 MANAGED 和 BEPINEX_CORE 指定游戏 Managed 与 BepInEx/core 目录，CSC_DLL 可指定 Roslyn 编译器路径。编译时应使用 V81 游戏文件。

## SellBodiesDropFix 1.0.0

独立房主补丁，适配 V81、SellBodiesFixed 1.14.1 和 Dafi 废料包 2.2.23，无需 Hexi。仅房主将 bin/SellBodiesDropFix.dll 放入 BepInEx/plugins，移走即禁用，均需重启。无额外配置或网络消息。

在服务器执行胡桃夹子尸体生成协程时，跳过没有 ShotgunItem 组件的同名废料，保留原有尸体生成和出售流程。不会转换已经生成的物品。若物品列表中没有合格候选，原协程不会生成替代物。

验证时检查房主日志中的 `[DropFix] Installed server drop filter`，同名废料排在前面时会记录 `Skipped same-name scrap`。联机确认新掉落物在双方一致，尸体仍可出售。
