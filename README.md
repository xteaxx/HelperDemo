# HelperDemo

這是一個使用 C# 開發的 Windows Forms 應用程式示範專案，目的是展示如何使用副程式（方法）、工具類別（例如 `Utils.cs`），以及基本的表單設計。

---

## 🛠️ 功能說明

- 主表單設計（含按鈕與輸入框）
- 工具類別 `Utils.cs`，包含：
  - 數字加總函式 `Add(int a, int b)`
  - 字串轉大寫函式 `ToUpper(string input)`
- 訊息框顯示結果
- 支援非靜態方法呼叫

---

## 🖥️ 執行畫面（範例）

> ![執行畫面](./screenshot.png) ← 如果你有畫面可以加上

---

## 🔧 開發環境

- Visual Studio 2022
- .NET Framework 或 .NET 6.0/7.0（視你專案而定）
- C#

---

## 📦 建置與執行方式

1. 下載或複製此專案
2. 使用 Visual Studio 開啟 `.sln` 解決方案
3. 執行 `F5` 或點選「開始」
4. 測試按鈕功能與計算邏輯

---

## 📁 專案結構

```bash
HelperDemo/
├── Form1.cs             # 主表單程式
├── Utils.cs             # 自訂工具類別
├── Program.cs           # 主進入點
├── HelperDemo.csproj    # 專案檔
├── README.md            # 說明文件
└── .gitignore           # Git 排除檔案設定
