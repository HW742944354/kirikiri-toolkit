# 同步到 GitHub

本目录（`tools/`）就是 `kirikiri-toolkit` 仓库的本地工作树，默认分支 `main`。

## 仓库

- 名称：`kirikiri-toolkit`（私有仓库，首次创建时用）
- 远程：`origin` → `https://github.com/HW742944354/kirikiri-toolkit.git`
- GitHub 账号：`HW742944354`

如果仓库要改为公开，请在 GitHub 仓库的 **Settings → General → Danger Zone → Change visibility** 中操作（或使用 GitHub API 的 PATCH `/repos/{owner}/{repo}`）。

## 日常更新

```powershell
cd <tools 目录>
git status
git add -A
git diff --cached --stat
git commit -m "描述更新内容"
git push
```

提交前建议检查：

```powershell
git diff --cached --check
git ls-files | Select-String -Pattern 'sk-|ghp_|github_pat_|password|secret'
```

不要提交 `.lnk`、`__pycache__`、`*.pyc` 或临时文件（`.gitignore` 已忽略）。

## 大文件与二进制

- `GARbro/` 约 65 MB、`krkrxp3/krkrxp3.exe` 约 6.3 MB；没有单文件超过 GitHub 100 MB 限制。
- `.exe`、`.dll`、`.dat`、`.lst`、`.idx` 在 `.gitattributes` 中标记为二进制；`.bat`/`.vbs` 以 CRLF 检出。

## 如果远程和本地分叉

不要把两边的提交当成普通文本直接合并。先把远程拉到一个临时分支检查：

```powershell
git fetch origin
git log --oneline --graph --decorate --all
```

可以选择 `git pull --rebase origin main`（本地 commits 在远程之后时），或在确认远程新增内容无用后 `git push --force-with-lease`。历史与许可声明不要删除。
