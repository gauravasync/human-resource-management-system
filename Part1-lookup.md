# Part 1 — Lookup Notes (Known Issues & Deferred Fixes)

Yeh file Part 1 (Login & Dashboard module) replication ke dauran mile original HR repo (`c:\Users\grv\Desktop\HR`) ke missing actions, scripts, aur quirks ka lookup log hai. Abhi code ko exact same-to-same rakha gaya hai; pura project replicate hone ke baad inhe ek saath review / debug / fix kiya jayega.

---

## Applied Fix in Part 1

- **Missing CSS Reference (`_Layout.cshtml` line 14):**
  - `~/HRMSPortal.styles.css` ko current project naam ke hisaab se `~/WebAppCore.styles.css` se replace kar diya gaya hai.
  - Project ka generated CSS isolation file `/WebAppCore.styles.css` hai (`200 OK`).

---

## Missing Actions / Scripts from Original HR Repo (Kept As-Is for Later Review)

Original `c:\Users\grv\Desktop\HR` repo me hi ye 3 cheezein adhoori/missing hain:

### 1. `ForgotPassword` link (`404`) — `WebAppCore/Views/Login/Login.cshtml` (line 44)
- Link `LoginController.ForgotPassword` action ko point karta hai, par `LoginController.cs` me aisa koi method bana hi nahi hai.
- **Kya kar sakte hain:**
  - **Option A (Minimal / safe):** Link ko waise hi rehne dein (exact original parity ke liye).
  - **Option B (UI clean):** Ya to link hata dein / disable kar dein, ya simple `ForgotPassword()` GET action + basic "Contact HR/Admin to reset password" view add kar dein.
  - **Option C (Full feature):** Baad ke module me proper email/OTP password reset flow banayein.

### 2. `CountUp` JS library missing (Console error) — `WebAppCore/Views/Home/Index.cshtml` (lines 290–298)
- Dashboard script `new CountUp('activeEmployees', 120)` call karti hai, par CountUp.js library `wwwroot/lib/` ya `_Layout.cshtml` me kahin load nahi ki gayi — isse browser console me `ReferenceError: CountUp is not defined` aata hai.
- **Kya kar sakte hain:**
  - **Option A:** `libman.json` se `countup.js` install karke script tag add karein taaki KPI numbers animate hon.
  - **Option B:** `new CountUp(...)` wali 9 lines hata dein (numbers `120`, `15`, `5`, `3` HTML me pehle se likhe hain).

### 3. DB `Thought of the Day` overwrite — `WebAppCore/Views/Home/Index.cshtml` (lines 277–288)
- Server/DB se `ViewBag.Thought` Razor me render hota hai, par page load hote hi inline JS ek hardcoded `thoughts` array se marquee text overwrite kar deti hai.
- **Kya kar sakte hain:**
  - Agar SQL DB wala thought dikhana hai to woh JS overwrite block hata dein; warna static random quotes ke liye waise hi chhod dein.

---

## Other Part 1 Reminders for Later Lookup

- **SQL Server Connection String:** `appsettings.json` me abhi source ka `DESKTOP-AO4DIQP\SQLEXPRESS` (`PeopleUp`) connection string hai; local testing ke liye `PeopleUp.sql` run karke `DefaultConnection` update karna hoga.
- **Session Key Difference:** LinkedIn post snippet me `"Role"` likha tha, jabki actual `c:\Users\grv\Desktop\HR` code me `"ROLEID"` use hua hai (`"ROLEID"` hi rakha gaya hai).
- **Deferred DI Line in `Program.cs`:** `builder.Services.AddScoped<WebAppCore.Data.Masters.MasterDAL>();` Department Master replicate karte waqt wapas add karni hogi.
