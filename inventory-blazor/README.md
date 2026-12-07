# 在庫管理サンプル（Blazor Server版）

ASP.NET Core（.NET 8）の Blazor Server で作った、小さな在庫管理アプリです。
商品の一覧・登録・編集・削除ができます。

## 必要なもの

- .NET 8 SDK（https://dotnet.microsoft.com/download/dotnet/8.0 ）

次のコマンドで `8.0.` から始まる行が出れば、準備はできています。

```bash
dotnet --list-sdks
```

## 起動方法

1. ターミナルで `InventoryBlazor.csproj` があるフォルダーに移動します。

   ```bash
   cd InventoryBlazor
   ```

2. アプリを起動します。

   ```bash
   dotnet run
   ```

3. ブラウザで http://localhost:5000 を開きます。

4. 終了するときは、ターミナルで `Ctrl + C` を押します。

5000番ポートが使用中のときは、`appsettings.json` の `Urls` の番号を変えてください。

## ファイル構成

```text
InventoryBlazor/
├── InventoryBlazor.csproj      プロジェクトの設定（package.json に近い役割）
├── Program.cs                  アプリの出発点。部品の登録と起動
├── appsettings.json            アドレスやログの設定
├── README.md                   この説明書
├── Models/
│   └── Product.cs              商品データの形と入力チェックのルール
├── Data/
│   └── ProductStore.cs         商品データの保管と検索・追加・更新・削除
└── Components/
    ├── App.razor               全ページの土台になるHTML
    ├── Routes.razor            URLに合うページを選ぶ部品
    ├── _Imports.razor          共通の using をまとめたファイル
    ├── Layout/
    │   └── MainLayout.razor    全ページ共通の枠
    └── Pages/
        ├── Home.razor          一覧と削除（/）
        ├── Create.razor        登録（/create）
        └── Edit.razor          編集（/edit/番号）
```

## 読む順番のおすすめ

1. `Models/Product.cs`：扱うデータの形を知る
2. `Data/ProductStore.cs`：データの操作方法を知る
3. `Program.cs`：部品の登録方法を知る
4. `Components/Pages/Home.razor`：画面とデータのつながりを知る
5. `Create.razor` と `Edit.razor`：フォームの使い方を知る

## Blazor Server の仕組み

ボタンを押すと、その情報がサーバーに送られ、サーバー上の C# が処理します。
その後、画面の変わった部分だけがブラウザに届きます。
そのため、画面の動きも JavaScript ではなく C# で書けます。

このやり取りには、各ページの `@rendermode InteractiveServer` が必要です。

## 注意点

- データはメモリ上にあるため、アプリを再起動すると初期の3件に戻ります。
- データは全員で共有されます。別のブラウザで開いても同じ商品が表示されます。
- 別の画面での変更は自動では反映されません。ページを再読み込みしてください。
- 学習用のサンプルなので、ログイン機能はありません。
