# 在庫管理サンプル（ASP.NET Core Razor Pages）

商品の一覧表示・登録・編集・削除ができる、学習用の小さな Web アプリです。
データベースとログインは使いません。

## 起動方法

### 1. 必要なものを準備する

.NET 8 SDK をインストールし、次のコマンドで確認します。

```bash
dotnet --list-sdks
```

`8.0.` で始まる行が表示されれば準備完了です。

### 2. プロジェクトのフォルダへ移動する

`InventoryRazor.csproj` があるフォルダへ移動します。

```bash
cd InventoryRazor
```

### 3. アプリを起動する

```bash
dotnet run
```

### 4. ブラウザで開く

<http://localhost:5000> を開くと、商品一覧が表示されます。

### 5. アプリを止める

起動したターミナルで `Ctrl + C` を押します。

## ファイル構成

```text
InventoryRazor/
├── InventoryRazor.csproj
├── Program.cs
├── appsettings.json
├── README.md
├── Models/
│   └── Product.cs
├── Data/
│   └── ProductStore.cs
└── Pages/
    ├── _ViewImports.cshtml
    ├── _ViewStart.cshtml
    ├── Index.cshtml
    ├── Index.cshtml.cs
    ├── Create.cshtml
    ├── Create.cshtml.cs
    ├── Edit.cshtml
    ├── Edit.cshtml.cs
    └── Shared/
        └── _Layout.cshtml
```

| ファイル | 役割 |
| --- | --- |
| `InventoryRazor.csproj` | .NET のバージョンなど、プロジェクトの設定 |
| `Program.cs` | アプリの出発点。Razor Pages を有効にして起動する |
| `appsettings.json` | 起動する URL（`Urls`）、ログの量（`Logging`）、受け付けるホスト名（`AllowedHosts`）の設定 |
| `README.md` | この説明書 |
| `Models/Product.cs` | 商品データの形と入力チェックのルール |
| `Data/ProductStore.cs` | 商品データの保管と、検索・追加・更新・削除 |
| `Pages/_ViewImports.cshtml` | 全ページ共通の設定（`asp-for` などを有効にする） |
| `Pages/_ViewStart.cshtml` | 全ページで使うレイアウトの指定 |
| `Pages/Index.cshtml` | 一覧画面の見た目 |
| `Pages/Index.cshtml.cs` | 一覧の表示と削除の処理 |
| `Pages/Create.cshtml` | 登録画面の見た目 |
| `Pages/Create.cshtml.cs` | 登録の処理 |
| `Pages/Edit.cshtml` | 編集画面の見た目 |
| `Pages/Edit.cshtml.cs` | 編集の処理 |
| `Pages/Shared/_Layout.cshtml` | 全画面に共通する外枠と CSS |

## 画面の URL 一覧

| 画面 | URL | できること |
| --- | --- | --- |
| 商品一覧 | <http://localhost:5000/> | 商品の一覧表示と削除 |
| 商品登録 | <http://localhost:5000/Create> | 新しい商品の登録 |
| 商品編集 | <http://localhost:5000/Edit/1> | 商品の編集（末尾の数字は商品の番号） |

削除には専用の画面がなく、一覧画面の「削除」ボタンから行います。

## 注意点

- データはメモリ上にだけ保存されます。アプリを止めると、登録や編集の内容は消え、初期データ3件に戻ります。
- ポート番号 5000 がほかのアプリで使われている場合は、`appsettings.json` の `Urls` を `http://localhost:5050` などに変更してください。
