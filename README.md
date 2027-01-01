# kirikiri-toolkit

KiriKiri 游戏资源与翻译工具集：**KiriKiri 工坊（归档文件管理器 2.3，可单文件 exe 直接运行；整合 XP3 文件管理、GARbro 通用归档/解密引擎与 BlueKiri 文本工具）+ krkrxp3 命令行**。

本仓库主要服务 Windows。所有解包、打包都写入你指定的目录，不会自动修改游戏原目录。

## 开源引用与致谢

本项目是个人非盈利性的学习与技术交流作品，**不销售软件、不收取授权费用，也不以本项目名义接受商业赞助**。KiriKiri 工坊的实现离不开以下由社区无偿维护的开源项目（**三款工具与 LunaTranslator**），谨向原作者和所有贡献者致以诚挚感谢：

| 项目 | 作者 / 上游 | 许可 | 在本项目中的借鉴与使用 |
|---|---|---|---|
| [GARbro](https://github.com/morkt/GARbro) / [GARbro-Mod](https://github.com/crskycode/GARbro) | morkt / crskycode | MIT | 归档格式识别与 XP3 加密方案引擎；内置其 Windows 发布版，`garbro-bridge/` 调用 `GameRes.dll`、`ArcFormats.dll`。 |
| [krkrxp3](https://github.com/DarlingGoose/krkrxp3) | DarlingGoose | 上游未附明确许可证，按原样收录 | XP3 解包 / 重打包后端与命令行工具；保留其 README 与 LICENSE。 |
| [BlueKiri](https://github.com/BlueM2ST/BlueKiri) | BlueM1ST（GitHub：BlueM2ST） | 上游未附明确许可证，按原样收录并集成 | 拆分 / 回填 `.ks` 与 TL（机器翻译）读取 / 回填的原始脚本与思路；界面版把其中 4 个文本功能做成了表单标签页。 |
| [LunaTranslator](https://github.com/HIllya51/LunaTranslator) | HIllya51 与贡献者 | GPL-3.0 | 同系列 VNTranslate 在「输入采集与翻译引擎分离」等交互设计上的参考；未复制其源代码。 |

上述项目均由作者与社区以**非盈利方式**维护，并非商业软件；本仓库同样不通过上述项目的名称或代码营利，与各上游项目之间不存在商业合作或授权关系。第三方组件的版权与许可仍归原作者所有，详见 [`THIRD_PARTY_NOTICES.md`](THIRD_PARTY_NOTICES.md)。

## 界面预览

![KiriKiri 工坊 2.3 主界面](docs/screenshots/v2.3-main.png)

![GARbro 方案库（按加密类型排序、可按类型筛选、可自动尝试）](docs/screenshots/v2.1-garbro-dialog.png)

![BlueKiri 文本工具（拆分 / 回填 / TL 读取 / TL 回填）](docs/screenshots/v2.1-bluekiri.png)

## 目录

| 路径 | 说明 |
|---|---|
| `release/KiriKiri工坊.exe` | **单文件绿色版**（约 37.4 MB）。双击即用，内置 Python 运行时、Tk、krkrxp3、GARbro 引擎、GARbro 桥接、BlueKiri 文本工具和使用说明。 |
| `krkrxp3/manager/` | 主界面源码：`krkrxp3_manager.py`、`bluekiri_gui.py`、`xp3_format.py`、图标、旧版启动脚本和单独 README。 |
| `krkrxp3/` | `krkrxp3.exe` 与说明（上游 DarlingGoose/krkrxp3）；纯 XP3 命令行解包/打包/看索引。 |
| `GARbro/` | GARbro-Mod 1.0.2.3 的 Windows 二进制（上游 crskycode/GARbro，MIT）。 |
| `garbro-bridge/` | C#/.NET 桥接，`garbro_bridge.exe` + `garbro_bridge.cs`；让主界面直接调用 GARbro 的通用归档浏览/解包与 XP3 解密能力。另有 `garbro_cx_repack.cs` / `garbro_cx_repack.exe`，供 VNTranslate 等下游调用 GARbro 的 Cx 方案重打包（见 v1.9.10 的 Saku 集成）。 |
| `BlueKiri/` | 原 BlueKiri 0.6 命令行脚本（作者 BlueM1ST）；主界面里的 BlueKiri 文本工具已把文本操作做成了表单。 |
| `工具使用说明.md` | 四个工具的使用方法、限制、完整工作流。 |

## 快速开始

**方式一（推荐，免安装 Python）**：双击 [`release/KiriKiri工坊.exe`](release/KiriKiri工坊.exe) 即可。
单文件 exe 首次启动会先解压到临时目录，通常需要几秒钟；也可以把 `.xp3` / `.zip` 等归档文件拖到 exe 上直接打开。

**方式二（源码，需要 Python 3.12）**：双击 `krkrxp3\manager\启动 KrkrXP3 文件管理器.bat`，或运行 `pythonw.exe .\krkrxp3\manager\krkrxp3_manager.py`。

### 界面怎么用

1. **顶栏 4 个工作区按钮**（旧的左上菜单栏与左侧大侧栏已移除，功能全部收进这里）：
   - `文件管理`：当前主界面；
   - `GARbro 方案库`：按游戏名 / 加密类型 / 搜索筛选 951 条 XP3 方案，再选解包或自动尝试；
   - `BlueKiri 文本工具`：打开 4 个表单标签页——拆分 `.ks`、回填 `.ks`、TL 读取、TL 回填；
   - `刷新本地目录`：刷新左侧当前目录。
   右上角还有 `使用说明`、`关于`。
2. **选择文件 / 选择文件夹**：顶栏 `选择文件…` 直接从资源管理器挑归档（默认筛选 XP3 / ZIP / 7z / RAR 等常见格式，也提供 `所有文件`）；`选择文件夹…` 可直接跳转目录。打开归档后左侧自动跳到所在目录并选中文件；也可以把归档文件拖到 exe 上，或在地址栏输入路径。
3. **左边：本地文件**。地址栏 / 上一级 / 主目录导航；双击文件夹进入。**单击 `.xp3` 等归档即可自动在右侧打开并读取目录**（`Ctrl` / `Shift` 单击只加选、不切换归档，方便批量解包；双击归档仍可直接打开）；其它文件用系统默认程序打开。选中文件夹后可用左下角 `打包当前文件夹为 XP3…` 直接打包（这个按钮始终可见）。
4. **右边：归档**。标题会显示 `XP3 归档` 或 `ZIP 归档 · GARbro` 等；目录树显示原始大小、压缩后、是否加密、时间；支持文件名筛选、表头排序、`展开全部` / `折叠全部`。双击文件预览（文本 / PNG / GIF），选中条目后可预览、`解包选中…`、`解包全部…`、`导出清单…`。**下方控制区（加密方式与预览/解包按钮行）始终可见，不会被目录树挤掉**。
5. **普通 XP3**：在归档区下方选加密方式（`none` / `neko_vol0` / `neko_vol0_steam` / `neko_vol1` / `neko_vol1_steam`）再解包；全量解包和打包走 krkrxp3。
6. **游戏专用加密**（如 Saku Saku 的 `CxEncryption`）：点顶栏 `GARbro 方案库` → 搜索 `Koi ga Saku` 或选类型 `CxEncryption` → 选中 `Koi ga Saku Koro Sakura Doki` → `使用所选方案` → 只解选中项或全部。也可以直接点 `自动尝试当前列表`（最多 240 个候选，按文件魔数和文本特征打分；Saku 的 140 个 Cx 候选约 4.3 秒命中）。
7. **其它归档（ZIP / 7z / RAR 等）**：不用选 XP3 加密方式，打开时自动走 GARbro 通用模式；可以筛选、预览、`解包选中…`、`解包全部…`、`导出清单…`。能识别哪些格式由 GARbro 决定；这类归档只读浏览/解包，不支持重新打包，也没有 XP3 方案库或加密下拉。
8. **BlueKiri 文本工具**：点顶栏 `BlueKiri 文本工具`，在独立窗口的 4 个标签页里填路径、点按钮运行，无需命令行输入。拆分和回填规则与原版 BlueKiri 0.6 一致。
9. **重新打包**：在右侧或文件区选择目录/文件 → `重新打包为 XP3…`；可填加密方式，以及 flatten / save-timestamps / omit-path-terminators。
10. **多个 XP3 批量解包**：在左侧按住 `Ctrl` / `Shift` 选中多个 `.xp3`（或直接点右侧 `批量解包 XP3…` 多选文件）→ 选输出文件夹。每个归档解到 `输出目录\原文件名（去 .xp3）\`，例如 `data.xp3` → `data\`，不会互相覆盖。会提示同名子文件夹已存在、有加密归档但未选对加密方式等情况；结束后给出成功/失败统计并可直接打开输出目录。批量解包仅支持 XP3。

## v2.3 更新（2026-12-31）

- **左侧单击直接读归档**：在本地文件列表单击 `.xp3` 等归档，立即自动在右侧读取目录；`Ctrl` / `Shift` 单击保留为多选（不切换右侧），双击仍可打开。
- **多 XP3 批量解包**：左栏多选（或从右侧 `批量解包 XP3…` 按钮多选文件）→ 选输出目录，逐个解到与原文件名一致的子文件夹（`data.xp3` → `data\`）；支持加密方案、进度、同名目录覆盖确认、已加密但 `none` 拦截提示、完成统计与一键打开输出目录。
- **默认窗口可见性修复**：右侧 `加密方式` 与 `预览 / 解包选中 / 解包全部 / 批量解包 XP3 / 导出清单` 这一行此前在 1280×820 默认窗口里会被目录树挤出可视区，现在固定在底部、始终可见（新截图 `docs/screenshots/v2.3-main.png`）。
- 修复左栏归档识别未去掉扩展名前导点导致单击快速打开不生效的问题。

## v2.2 更新（2026-12-31）

- **修掉被挤掉的入口**：左栏底部的 `打包当前文件夹为 XP3…` 现在固定占位，窗口缩放也看得见；顶栏新增 `选择文件…` 和 `选择文件夹…`，可以直接从资源管理器选文件/路径，不用手动填地址。
- **GARbro 不再只管 XP3**：新增通用归档模式。`.xp3` 仍优先走内置解析（保留方案库与重新打包）；其它由 GARbro 识别的归档（已实测 ZIP）自动通过 `garbro_bridge.exe` 读取，支持目录树、筛选、预览、选中解包/全解、导出 CSV。打不开会保留当前归档并提示。重新打包仍仅支持 XP3。
- **界面文案**：窗口标题和顶栏入口统一为“归档文件管理器 / 文件管理”，右栏标题按格式显示“XP3 归档”或“ZIP 归档 · GARbro”。
- 新增 2.2 主界面截图；更新 README / 管理器 README / 使用说明。

## v2.1 更新（2026-12-31）

- **主界面一体化**：移除旧菜单栏（文件/工具/查看/帮助）和左侧大侧栏，四个功能组改为顶栏常驻按钮；删除重复的「刷新」「打开为 XP3」「GARbro 解包…」按钮和重复入口，当前主要功能都能在主窗口内用鼠标完成。
- **单文件 EXE**：用 PyInstaller 6.22.3 打包 `release/KiriKiri工坊.exe`（37.4 MB，`--onefile --windowed`），内置 Python 3.12 / Tk、`krkrxp3.exe`、`GARbro/`、`garbro-bridge.exe`、说明文件和图标；无需安装 Python、无需命令行。
- **BlueKiri 交互化**：新增 `bluekiri_gui.py`，把原命令行菜单 3–6（拆分 `.ks`、回填 `.ks`、TL 读取、TL 回填）做成 4 个表单标签页；去掉旧的内嵌命令行控制台。
- 新增应用图标 `kirikiri.ico`、`v2.1` 截图；修复干净启动时窗口列宽截断；更新文档。
- 之前 **v2.0**（2026-12-31 早些时候）：Playnite 风格深色主题；打开 XP3 时左侧自动跳转；GARbro 方案弹窗支持按类型下拉、搜索、排序与自动尝试；三种插件版本升级并统一到 KiriKiri 工坊界面。

## 后端与安全

- `krkrxp3.exe` 负责原生全量解包和打包；原生只支持 `none` / `neko_vol0` / `neko_vol0_steam` / `neko_vol1` / `neko_vol1_steam`。
- GARbro 的 951 条 XP3 方案（53 种算法类，497 条带加密）通过 `garbro_bridge.exe` 调用 `GameRes.dll` + `ArcFormats.dll` 只读解包；不保证 100% 覆盖，选错方案会失败或乱码。ZIP / 7z / RAR 等其它归档走 GARbro 的通用识别与默认解包选项（空加密方案），不弹 XP3 方案窗。
- **重新打包仍只支持 krkrxp3 原生的 5 种方案**；GARbro 仅用于只读解包。
- 安全保护：拒绝绝对路径、`..`、超长组件（>240 字节）、超长总路径（>1024 字节）。Saku Saku 的“版权保护提示”超长文件名会被隐藏，不写出。
- 打开归档只读；解包全部前若输出目录非空会询问；不自动修改游戏原目录。

## 打包（维护者）

在 `tools\` 目录内、已安装 Python 3.12 + PyInstaller + Pillow 后：

```powershell
python -m PyInstaller --noconfirm --clean --onefile --windowed `
  --name 'KiriKiri工坊' --icon 'krkrxp3\manager\kirikiri.ico' `
  --paths 'krkrxp3\manager' --distpath 'release' `
  --add-data "$PWD\krkrxp3\krkrxp3.exe;krkrxp3" `
  --add-data "$PWD\GARbro;GARbro" `
  --add-data "$PWD\garbro-bridge\garbro_bridge.exe;garbro-bridge" `
  --add-data "$PWD\工具使用说明.md;." `
  --add-data "$PWD\krkrxp3\manager\kirikiri.ico;." `
  'krkrxp3\manager\krkrxp3_manager.py'
```

> 注：PyInstaller 的 `--add-data` 源路径必须是绝对路径（否则会被解析到 spec 目录）。

## 来源与许可

本仓库包含第三方二进制/代码，详见 [`THIRD_PARTY_NOTICES.md`](THIRD_PARTY_NOTICES.md)。

- GARbro / GARbro-Mod：MIT（morkt / crskycode）
- krkrxp3：DarlingGoose/krkrxp3（上游 `LICENSE` 为空，未声明明确许可证；按原样收录）
- BlueKiri：作者 BlueM1ST，版本 0.6（未发现明确许可证；按原样收录并修改集成逻辑）
- LunaTranslator：仅作同系列 VNTranslate 的设计参考（GPL-3.0，未复制源代码）。
- 本项目新增的 KiriKiri 工坊界面、GARbro 桥接和整合文档：**MIT + NO CLAUDE License（MITNC-1.0，`LicenseRef-MITNC-1.0`，Source-Available 非 OSI 开源协议，见 [`LICENSE`](LICENSE)）**，显式排除 Anthropic / Claude 及其关联方与爬虫/训练评估管线使用，不改变上列第三方组件的原许可。

## 同步

本仓库在本地 `tools/` 目录维护，GitHub 为 **public** 仓库 [`kirikiri-toolkit`](https://github.com/HW742944354/kirikiri-toolkit)。后续更新：

```powershell
git add -A
git commit -m "描述这次更新"
git push
```

更多说明见 `docs/SYNC.md`。
