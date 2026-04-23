## GitLab Deploy Workflow (由 /cm-gitlab-deploy 安裝)

此專案已上架到 CMoney 內網 GitLab。每次你代 PM 執行 `git commit` 後，必須：

### 1. 印出狀態行（每次 commit 都印）

先取：
```bash
LAST_TAG=$(git tag -l --sort=-v:refname | head -1)
N=$(git log ${LAST_TAG:+${LAST_TAG}..}HEAD --oneline 2>/dev/null | wc -l | tr -d ' ')
```

印：`✓ committed. <N> commits since <LAST_TAG or "(no tag yet)"> (<bump-level> suggested)`

Bump-level：依 /cm-gitlab-deploy skill 的 Semver Bump Logic 判（MAJOR / MINOR / PATCH / NONE）。

### 2. 主動詢問發版（僅在跨過門檻時）

門檻（任一命中）：
- `N >= 3`
- 變更含 MAJOR 級（破壞性）
- 距上次 tag 的時間（`git log -1 --format=%ar $LAST_TAG`）≥ 7 天

若跨過 → 說：
「偵測到自上次發版（<LAST_TAG>）以來累積 <N> 個變更，包含 <變更摘要一行>。依變更內容建議升 <MAJOR/MINOR/PATCH>。要現在執行 `/cm-gitlab-deploy` 發新版嗎？」

### 3. 不跨門檻 → 不主動詢問

只印狀態行。PM 要發版會自己下 `/cm-gitlab-deploy`。

### 關閉此行為

PM 可以說「刪除 GitLab Deploy Workflow 段落」，或手動刪除此 `## GitLab Deploy Workflow` section。
