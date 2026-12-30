# kirikiri-toolkit

KiriKiri 游戏资源与翻译工具集：**KiriKiri 工坊（Tkinter GUI，内嵌 XP3 文件管理、GARbro 解密引擎与 BlueKiri 文本工具）+ krkrxp3 命令行**。

本仓库主要服务 Windows。所有解包、打包都写入你指定的目录，不会自动修改游戏原目录。

## 界面预览

![KiriKiri 工坊 · XP3 文件管理器 2.0](docs/screenshots/v2-main.png)

![GARbro 方案库（按加密类型排序、可按类型筛选、可自动尝试）](docs/screenshots/v2-garbro-dialog.png)

## 目录

| 路径 | 说明 |
|---|---|
| `krkrxp3/manager/` | 主界面：本地文件双栏浏览、XP3 目录树、预览、选择性解包、打包、CSV 导出；已接入 GARbro 方案解包。入口 `启动 KrkrXP3 文件管理器.bat` 或 `krkrxp3_manager.py`。 |
| `krkrxp3/` | `krkrxp3.exe` 与说明（上游 DarlingGoose/krkrxp3）；命令行解包/打包/看索引。 |
| `GARbro/` | GARbro-Mod 1.0.2.3 的 Windows 二进制（上游 crskycode/GARbro，MIT）。 |
| `garbro-bridge/` | 新增的 C#/.NET 桥接，`garbro_bridge.exe` + `garbro_bridge.cs`；让主界面直接调用 GARbro 的 XP3 解密能力。 |
| `BlueKiri/` | 原 BlueKiri 0.6 翻译辅助（作者 BlueM1ST）；菜单 1/2 已改为调用 `krkrxp3.exe` 做解包/打包。 |
| `工具使用说明.md` | 四个工具的使用方法、限制、完整工作流、Saku Saku 实测。 |

## 快速开始

1. 双击 `krkrxp3\manager\启动 KrkrXP3 文件管理器.bat`。
   - 需要 Python 3.12（Tkinter 是标准库）。启动器优先使用 `%LOCALAPPDATA%\Programs\Python\Python312\pythonw.exe`，否则尝试 `pythonw.exe`。
   - 也可以 `pythonw.exe .\krkrxp3\manager\krkrxp3_manager.py`。
2. 在左侧找游戏目录，双击 `.xp3`：右侧显示目录树和条目。
3. 普通方案：选加密方式（`none` / `neko_vol0` / `neko_vol1` 等）后点「解包选中…」或「解包全部…」。
4. 游戏专用加密（如 Saku Saku 的 `CxEncryption`）：点 **「GARbro 解包…」** → 输入游戏名或类型筛选（`Koi ga Saku` / `CxEncryption`）→ 选 `Koi ga Saku Koro Sakura Doki` 方案 → 选择只解当前选中项或全部。也可直接点「自动尝试当前列表」让它试探。
5. 打包/修改资源：用「打包此文件夹…」或右上「重新打包为 XP3…」。
6. 修改 `.ks` 翻译文本：在左侧工作台点「BlueKiri 文本工具」打开内嵌控制台 → 菜单 3 拆分、4 回填、1/2 调 krkrxp3 解包/打包。也可在 `BlueKiri/` 独立运行。详见 `工具使用说明.md`。

## 本次新增/修改

- **v2.0 统一深色界面**（2026-12-31）：左侧工作台整合 XP3 文件管理 / GARbro 方案库 / BlueKiri 文本工具；Playnite 风格深色主题；打开 XP3 时左侧自动跳到所在目录并选中该文件；GARbro 方案窗支持类型下拉、搜索、排序和自动尝试（最多 240 个候选）。Saku Saku 的 140 个 CxEncryption 候选约 4.3 秒命中。
- **KrkrXP3 文件管理器**（新增）：`krkrxp3/manager/krkrxp3_manager.py`、`xp3_format.py`、README、启动脚本；双栏文件管理、目录树、筛选、PNG/GIF 与文本预览、选择解包、全量解包、重新打包、CSV 清单。
- **GARbro 桥接**（新增）：`garbro-bridge/garbro_bridge.cs` + exe。加载 GARbro 的 `GameRes.dll`/`ArcFormats.dll`，列出 951 条 XP3 游戏/算法方案（53 种算法类），支持按方案查看和解包、`suggest` 游戏名猜测，以及 v2.0 新增的 `attempt`（魔数/文本特征自动试探方案）。
- **BlueKiri**（修改）：菜单 1 解包 xp3、2 打包 xp3 改走 `krkrxp3.exe`，不再依赖 `kikiriki.exe`；支持设置 `KRKRXP3_EXE` 或自动在 `..\krkrxp3\krkrxp3.exe` 查找。
- 启动脚本、快捷方式说明、路径写法改为不依赖具体用户名。

## 安全与限制

- 打开归档后只读；解包全部前若输出目录非空会询问。
- 恶意/异常路径保护：拒绝绝对路径、`..`、超长组件（>240 字节）和超长总路径（>1024 字节）；Saku Saku 的“版权保护提示”超长文件名会被隐藏，不写出。
- krkrxp3 原生只支持 `none` / `neko_vol0` / `neko_vol0_steam` / `neko_vol1` / `neko_vol1_steam`；GARbro 引擎覆盖其 951 条 XP3 方案，但仍不能保证覆盖所有游戏。
- **只读解包**可由 GARbro 引擎完成；**重新打包**仍只走 krkrxp3 原生支持的五种方案。
- 两个上游工具没有提供完整安装包依赖；GARbro 来自官方发布压缩包，解压即可用。
- 若 GARbro 加密方案与游戏不匹配，会解包失败或得到乱码：换方案重试，原归档不会被修改。

## 来源与许可

本仓库包含第三方二进制/代码，详见 [`THIRD_PARTY_NOTICES.md`](THIRD_PARTY_NOTICES.md)。

- GARbro / GARbro-Mod：MIT（morkt / crskycode）
- krkrxp3：DarlingGoose/krkrxp3（上游 `LICENSE` 为空，未声明明确许可证；按原样收录）
- BlueKiri：作者 BlueM1ST，版本 0.6（未发现明确许可证；按原样收录并修改集成逻辑）
- 本次新增的 KrkrXP3 文件管理器、GARbro 桥接和整合文档：未另行指定许可证。

## 同步

本仓库在本地 `tools/` 目录维护，首次由 GitHub CLI/API 创建为 **private** 仓库 `kirikiri-toolkit`。后续更新：

```powershell
git add -A
git commit -m "描述这次更新"
git push
```

更多说明见 `docs/SYNC.md`。
