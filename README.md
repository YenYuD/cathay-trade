# 2027 投資趨勢論壇購票（簡易商品交易網站）

登入後依「選擇票種 → 後端檢核並顯示摘要 → 確認下單」三個步驟成立訂單。重點放在**後端在大量同時請求下仍然正確**：不超賣、同一次確認不會重複成立訂單。

## 線上 Demo

- 網址：https://cathay-trade.onrender.com
- 測試帳號：`demo` / `Demo@1234`（另有 `user01`～`user10`，密碼皆為 `Pass@1234`）
- 使用 Render 免費方案：閒置一段時間後服務會休眠，第一次開啟需要等 30～50 秒；資料存在記憶體中，服務重啟後庫存與訂單會重置。

## 技術棧

| 層 | 技術 |
|---|---|
| 前端 | React 19、TypeScript 7、Vite 8、React Router 7 |
| 狀態管理 | React 內建 `useReducer`（交易頁的三步驟狀態集中在一個 reducer），未使用 Redux 等狀態管理套件 |
| 樣式 | 純 CSS（CSS 變數管理配色，支援手機版），未使用 UI 套件 |
| 後端 | ASP.NET Core（.NET 10 LTS）Web API、Controllers、JwtBearer、RateLimiter、ProblemDetails |
| 測試 | xUnit、`WebApplicationFactory` 整合測試 |
| 資料 | 記憶體（in-memory），不使用資料庫 |
| 部署 | 單一 Docker 容器（後端同時提供前端靜態檔），部署於 Render |

## 本機啟動

需要 Node.js 22，以及 .NET 10 SDK（或較新的 SDK 加上 .NET 10 的 ASP.NET Core runtime）。

```bash
cd backend/TradeApi
dotnet run
```

```bash
cd frontend
npm install
npm run dev
```

開啟 http://localhost:5173 。Vite 會把 `/api` 轉發到後端 http://localhost:5080 。

或使用 Docker：

```bash
docker build -t cathay-trade .
docker run -p 8080:8080 -e PORT=8080 -e Jwt__Key="$(openssl rand -base64 48)" cathay-trade
```

非 Development 環境必須用環境變數 `Jwt__Key` 提供 32 bytes 以上的簽章金鑰，否則服務啟動時會直接失敗。

## 假設

- 題目未規定限量，本專案**假設商品有名額限制**，用來模擬高併發下的資源競爭。
- 商品是同一場虛構活動的四種票：

| id | 票種 | 單價 | 名額 | 每筆上限 |
|---|---|---|---|---|
| `early-bird` | 早鳥票 | 450 | 50 | 2 |
| `general` | 一般票 | 600 | 200 | 4 |
| `vip` | VIP 票（含講者交流） | 2,000 | 5 | 1 |
| `online` | 線上直播 + 簡報 | 300 | 500 | 1 |

VIP 票刻意只有 5 張，用來展示「多人同時搶名額，結果不超賣」。

## API

除了 login 以外都需要登入（JWT 放在 HttpOnly cookie）。錯誤一律回傳 ProblemDetails，`code` 欄位為機器可讀的錯誤代碼。

| Method | Path | 說明 | 錯誤 |
|---|---|---|---|
| POST | `/api/auth/login` | `{username, password}` → `{username, displayName}`，並以 `Set-Cookie` 寫入 JWT | 401 `INVALID_CREDENTIALS` |
| POST | `/api/auth/logout` | 清除 cookie → 204 | |
| GET | `/api/auth/me` | 目前登入者 `{username, displayName}` | 401 `UNAUTHORIZED` |
| GET | `/api/products` | 商品清單（含剩餘名額） | 401 |
| POST | `/api/orders/validate` | `{productId, quantity}` → `{valid, errors[], summary, checkoutId, expiresAt}`；檢核不通過時仍回 200，`valid=false` 並附上錯誤訊息 | 400（格式錯誤）、429 |
| POST | `/api/orders` | `{checkoutId}` → 訂單（首次成立 201，同一張確認單重送 200 並回傳同一張訂單） | 404 `CHECKOUT_NOT_FOUND`、410 `CHECKOUT_EXPIRED`、409 `INSUFFICIENT_STOCK`、429 `TOO_MANY_REQUESTS` |

## 設計重點

### 1. 檢核與下單分開：確認單（checkout）

`validate` 通過時，後端把「誰、買什麼、幾張、單價、總額」存成一張確認單，5 分鐘到期，只回給前端一個 `checkoutId`。下單時前端只送 `checkoutId`，金額與數量都從後端的確認單讀出，**前端無法竄改**。

拿別人的 `checkoutId` 下單會得到 404，而不是 403，避免透露這張單存在。過期的確認單由背景服務定期清除。

### 2. 不超賣：每個商品一把 lock

下單時在該商品的 lock 裡「重新檢查庫存 → 扣減 → 建立訂單」。不同商品之間不互相阻塞，同一商品的請求依序處理。

### 3. 不重複成立：確認單冪等

每張確認單也有自己的 lock。第一次下單成功後，訂單編號會記在確認單上；之後用同一個 `checkoutId` 重送（例如網路逾時重試、連點），直接回傳同一張訂單，不會再扣一次庫存。

lock 的取得順序固定是「先確認單、再商品」，避免死結。

使用者先後拿兩張確認單、分別確認，會成立兩張訂單，因為使用者確實下了兩次單；防重複只針對「同一次確認被重送」。

### 4. 為什麼檢核時不預留庫存

預留（類似訂位）會讓只檢核、不下單的人把名額卡住 5 分鐘，熱門商品很容易被空佔。本專案選擇類似「排隊結帳」的做法：檢核只代表當下可買，真正扣庫存在下單那一刻，在 lock 內再檢查一次；名額被別人先買走時回 409，前端回到步驟 1 並重新載入最新名額。若業務需要保證「檢核過就一定買得到」，可改成預留並搭配到期釋放。

### 5. 為什麼用 HttpOnly cookie 放 JWT

token 不經過前端 JavaScript，就算頁面被注入惡意腳本（XSS）也偷不到。cookie 設定 `HttpOnly`、`Secure`、`SameSite=Strict`、`Path=/`；`SameSite=Strict` 同時擋掉跨站請求偽造（CSRF）。前後端同網址部署，所以不需要 CORS。

如果前後端改成不同網域：同一主網域下的子網域（例如 `app.example.com` 與 `api.example.com`）可以把 cookie 的 `Domain` 設為上層網域；完全不同的網站則透過前端網域的反向代理轉發 API，或改用 `Authorization: Bearer` 標頭並另外處理 token 保存。

### 6. 限流

使用 ASP.NET Core 內建 RateLimiter，以登入者（未登入則以 IP）為單位，訂單相關端點每 10 秒最多 30 次，超過回 429，前端提示「請求過於頻繁，請稍後再試」。

## 測試

```bash
dotnet test
```

在 repo 根目錄執行即可，不需要另外啟動服務。測試專案為 `backend/TradeApi.Tests`（xUnit），共 24 個測試：

- **整合測試**：以 `WebApplicationFactory` 在記憶體中啟動整個 API，透過 HTTP 驗證登入與 cookie、商品清單、檢核規則、下單、冪等、他人確認單、確認單過期、名額被搶走、限流。
- **併發測試**：
  - 10 位使用者各取得 10 張 VIP 確認單，**100 個下單請求同時送出**：成立 5 筆、95 筆回 409，VIP 剩餘名額為 0。
  - **同一張確認單同時送出 10 次**：只成立 1 筆，10 個回應都是同一個訂單編號，一般票只扣 2 張。
  - 同一使用者同時送出 40 次檢核：超過每 10 秒 30 次的 10 筆回 429。
- **壓力測試**：不經過 HTTP，直接以 CPU 核心數 4 倍的執行緒同時對 `OrderService` 送出 1,000 筆一般票訂單（名額 200），成立筆數必須剛好 200。

為了確認測試真的能抓到錯誤，曾刻意拿掉程式中的保護再執行：拿掉冪等、擁有者、到期、庫存檢查或放寬限流時，對應的測試都會失敗；拿掉商品的 lock 時，壓力測試 20 次全數失敗。HTTP 層的 100 人搶票測試在沒有 lock 時仍可能通過（請求未必在同一瞬間交錯），所以由壓力測試負責證明 lock 是必要的。

## 換成正式環境會怎麼改

目前的 lock 與資料都在單一程序的記憶體中，只適用一台機器。多台機器、正式資料庫時：

- **庫存扣減**：用資料庫交易保證原子性，例如條件式更新
  `UPDATE products SET stock = stock - @q WHERE id = @id AND stock >= @q`，影響筆數為 0 就是庫存不足；或用 row lock（`SELECT ... FOR UPDATE`）、版本號樂觀鎖。
- **冪等**：確認單與訂單存資料庫，`checkout_id` 設唯一索引；或把冪等紀錄放 Redis 並設定 TTL。
- **限流**：改用 Redis 等共用儲存做分散式限流，或交給 API Gateway。
- **削峰**：熱門搶購時，下單請求先進佇列（例如 RabbitMQ、Kafka），由背景依序處理，前端輪詢或推播結果。
- **帳號**：帳號存資料庫，密碼用 PBKDF2／bcrypt 等雜湊保存；JWT 金鑰放在 Key Vault 等秘密管理服務。

## 如果是基金申購

開放式基金沒有「庫存」，需要調整：

- 庫存改為**募集額度**或單日申購上限，檢查的是金額而非張數。
- **未知價**：申購當下不知道成交淨值，訂單成立的是「申購金額」，單位數待淨值公布後才確定。
- **風險屬性**：下單前檢查投資人風險等級是否符合商品風險等級。
- **截止時間**：超過當日交易截止時間的申購，改以下一個營業日的淨值計算。
