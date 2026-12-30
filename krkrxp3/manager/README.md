# KiriKiri 工坊 · XP3 文件管理器（KrkrXP3 文件管理器 2.0）

`krkrxp3` 的桌面图形外壳，现已与 GARbro、BlueKiri 合并为一个深色界面的 KiriKiri 工具箱：不用记命令行，像文件管理器一样浏览硬盘、打开 XP3、看目录树、预览、选择解包、重新打包；同一界面里也能按类型查 GARbro 的 951 条 XP3 解密方案并自动试探，或打开 BlueKiri 文本工具。

## 启动

- 双击桌面的 **KrkrXP3 文件管理器**；
- 或双击本目录的 `启动 KrkrXP3 文件管理器.bat`；
- 命令行：`pythonw.exe krkrxp3_manager.py [可选.xp3路径]`（可使用 `python.exe` 查看控制台报错）。

脚本使用 `%LOCALAPPDATA%\Programs\Python\Python312\pythonw.exe`（Python 3.12，自带 Tk 8.6），不需要额外安装第三方包。启动器会用 `%LOCALAPPDATA%` 解析，不写死用户名。

## 功能

- 左侧边栏「工作台」：XP3 文件管理 / GARbro 方案库 / BlueKiri 文本工具 / 刷新本地目录；说明区有工具说明与关于。
- 左侧：本地文件浏览（地址栏、上一级、主目录、刷新）；双击文件夹进入；双击 `.xp3` 在右侧打开；双击普通文件用系统默认程序打开。**打开归档时左侧会自动跳到归档所在目录并选中该 `.xp3`**。
- 右侧：XP3 归档目录树，显示原始大小、压缩后、是否加密、时间；支持筛选。
- 预览：文本（UTF-8/UTF-16/GB18030/Shift-JIS 等）与 PNG/GIF。
- 解包选中：选文件或文件夹（可多选）解到指定目录，由 `xp3_format.py` 完成，支持进度条。
- 解包全部：调用 `..\krkrxp3.exe -m extract -e <加密方式>`。
- GARbro 解包：调用 `..\garbro-bridge\garbro_bridge.exe`，从 GARbro 的 951 条游戏/算法方案（53 种算法类，497 条带加密）里浏览器式地筛选并解包；可按类型下拉、关键词、表头排序；可只解当前选中项或解包全部。适合 Saku Saku 的 `CxEncryption` 这类 krkrxp3 不支持的加密。
- GARbro 自动尝试：方案弹窗底部「自动尝试当前列表」会按当前筛选结果最多尝试 240 个方案，用文件魔数/文本特征打分，命中后自动继续解包；全部失败就回到手动选择，原归档只读。
- BlueKiri 文本工具：侧边栏/「工具」菜单打开内嵌的 BlueKiri 0.6 控制台（Toplevel），可交互输入 1–7 菜单；解包/打包两项仍走 krkrxp3。
- 重新打包：把本地文件夹打成 `.xp3`，可选 flatten / save-timestamps / omit-path-terminators / 加密方式。
- 导出清单：当前归档所有安全条目导出 CSV。
- 安全保护：拒绝 `..`、绝对路径、超长路径（组件 >240 字节 / 总路径 >1024 字节）等危险路径；Saku Saku 的版权提示长文件名会被列为“隐藏 1 条”，不会解出。

## 后端与限制

- `..\krkrxp3.exe` 负责「解包全部」和「打包」；路径可用环境变量 `KRKRXP3_EXE` 覆盖。
- krkrxp3 原生支持 `none` / `neko_vol0` / `neko_vol0_steam` / `neko_vol1` / `neko_vol1_steam`。其他游戏专用算法请用界面上的 **GARbro 解包…**（调用 GARbro 的 951 条方案）。
- GARbro 后端由 `garbro_bridge.exe` 提供（C#/.NET Framework 4.8，GameRes.dll + ArcFormats.dll）。它不修改原归档；解包是只读操作。需要 `..\GARbro\GameData\Formats.dat` 和两个 DLL（可在 `tools\GARbro` 找到）。
- 打开加密归档后如果下拉框还是 `none`，点解包会先被提醒阻止；选对加密方式后再操作。
- 选择性解包完全走内置 `xp3_format.py`；解包全部与打包走 krkrxp3 可执行文件。两者写出的文件结构相同。
- 如遇输出目录非空，会先询问是否覆盖；打包前不会动源目录。

## 已验证

- 自带 smoke：`test.xp3`（3 条）打开、筛选、预览、CSV 导出通过。
- Saku Saku `data.xp3` 索引：8088 条（8087 加密 + 1 条隐藏的版权提示长文件名）。
- 解包选中、CLI 解包全部、重新打包后再次打开：均通过。
- GARbro 整合：方案列表 951 条可筛选；Saku Saku 用 `Koi ga Saku Koro Sakura Doki`（CxEncryption）经桥接解出 `AppConfig.tjs` 和两张 PNG，3/3 成功；`garbro_bridge.exe` 直接 `list` 列出 8087 条加密条目。
- 2.0 深色界面：打开 Saku 后左右联动、8087 条归档树 / 8087 条加密计数显示、列宽/布局 `PrintWindow` 检查通过。
- 2.0 GARbro 自动探测：从界面调用 `_auto_probe_scheme` 对 140 条 CxEncryption 候选自动尝试，4.28s 命中 `Koi ga Saku Koro Sakura Doki`；方案弹窗筛选、类型下拉（CxEncryption 140 条 / 全部加密 497 条）、标题排序通过。
- BlueKiri 内嵌控制台： Toplevel 启动后显示原菜单、进程存活，可输入命令（实测启动与文本读取）；尚未测试全部菜单。
- 2026-12-31 v2.0。

## 文件

- `krkrxp3_manager.py`：Tkinter 主程序。
- `xp3_format.py`：按 krkrxp3 的 Go 实现移植的 XP3 索引解析/解包/加密模块。
- `..\garbro-bridge\garbro_bridge.cs` / `garbro_bridge.exe`：GARbro 的 C# 桥接（`schemes` / `suggest` / `list` / `extract` / `attempt` 五个子命令）。
- `启动 KrkrXP3 文件管理器.bat`：无参数启动（也可把 `.xp3` 拖到 `.bat` 上）。
- `launch_krkrxp3_manager.vbs`：无控制台窗口的备用双击入口（等同于用 pythonw 启动；快捷方式本身直接使用 pythonw.exe）。
- 桌面/工具目录快捷方式目标为 `pythonw.exe` + 本目录脚本。

## 给后续维护者

- 所有长任务都在后台线程，通过 `self._events` 队列回到 Tk 主线程；不要直接从后台线程更新控件。
- 不要在 `extract_entries` 的解压路径外自行拼接条目路径；只使用 `xp3.safe_entries()` 过滤后的条目。
- 修改 `xp3_format.py` 后，至少跑一遍 `test.xp3` 的解包/打包对比和 Saku 索引计数。
- 修改 GARbro 的 GameRes.dll/ArcFormats.dll 或 GARbro 目录后，在 `manager` 目录运行一次 GARbro 解包（筛 `Koi ga Saku` → 选 CxEncryption → 解一个文件）确认桥接仍可用。
