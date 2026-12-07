# 在庫管理サンプル（ASP.NET Core MVC版）

商品の一覧・登録・編集・削除ができる、最小構成のサンプルアプリです。
データベースやログインは使いません。

## 必要なもの

- .NET 8 SDK

次のコマンドで、インストール済みのSDKを確認できます。

```bash
dotnet --list-sdks
```

`8.0.` で始まる行があれば準備完了です。

## 起動方法

1. ターミナルで `InventoryMvc.csproj` があるフォルダーに移動します。

   ```bash
   cd InventoryMvc
   ```

2. アプリを起動します。

   ```bash
   dotnet run
   ```

3. ターミナルの `Now listening on:` の後に表示されたURLを、ブラウザで開きます。
   通常は `http://localhost:5000` です。

4. 終了するときは、ターミナルで `Ctrl + C` を押します。

### 5000番ポートが使用中の場合

別の番号を指定して起動します。

```bash
dotnet run --urls http://localhost:5050
```

## ファイル構成

```text
InventoryMvc/
├── InventoryMvc.csproj            プロジェクトの設定
├── Program.cs                     アプリの入口と初期設定
├── appsettings.json               ログなどの設定
├── README.md                      この説明書
├── Models/
│   └── Product.cs                 商品データの形と入力ルール
├── Data/
│   └── ProductStore.cs            データの保管・検索・追加・更新・削除
├── Controllers/
│   └── ProductsController.cs      ブラウザからの要求を受け取る処理
└── Views/
    ├── _ViewImports.cshtml        全画面共通の読み込み設定
    ├── _ViewStart.cshtml          共通レイアウトの指定
    ├── Products/
    │   ├── Index.cshtml           一覧画面と削除ボタン
    │   ├── Create.cshtml          登録画面
    │   └── Edit.cshtml            編集画面
    └── Shared/
        └── _Layout.cshtml         全画面共通の外枠
```

## MVCとは

役割を3つに分けて作る方法です。分けておくと、修正する場所を見つけやすくなります。

| 役割 | 担当すること | このアプリのファイル |
| --- | --- | --- |
| Model | データの形とルール | `Models/Product.cs` |
| View | 画面の表示 | `Views/` の中のファイル |
| Controller | 要求の受け取りと、処理の橋渡し | `Controllers/ProductsController.cs` |

## 商品を登録するときの流れ

1. 登録画面（`Create.cshtml`）でフォームを送信します。
2. `ProductsController` の POST 用 `Create` が入力内容を受け取ります。
3. `Product.cs` のルールに沿って、入力内容が確認されます。
4. 問題がなければ、`ProductStore` が番号を付けて保存します。
5. 一覧画面に移動し、登録した商品が表示されます。

## 初期データ

| ID | 商品名 | カテゴリ | 在庫数 | 単価（円） |
| --- | --- | --- | --- | --- |
| 1 | ノート | 文房具 | 50 | 150 |
| 2 | マグカップ | 食器 | 20 | 800 |
| 3 | USBケーブル | 電子機器 | 35 | 1200 |

## 注意点

データはメモリ上にだけ保存されます。
アプリを終了すると変更内容は消え、次の起動時には初期データの3件に戻ります。
