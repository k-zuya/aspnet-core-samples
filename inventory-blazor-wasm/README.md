# 在庫管理サンプル（Blazor WebAssembly / .NET 8）

商品の一覧・登録・編集・削除ができる、小さなサンプルアプリです。
C# のコードがブラウザの中で動きます。DB・ログイン・サーバー側のAPIは使いません。

## 必要なもの

- .NET 8 SDK
- WebAssembly に対応したブラウザ（Chrome、Edge、Firefox、Safari など）

次のコマンドで、インストール済みの SDK を確認できます。

```bash
dotnet --list-sdks
```

## 起動方法

1. ターミナルで、`InventoryBlazorWasm.csproj` があるフォルダーへ移動します。

   ```bash
   cd InventoryBlazorWasm
   ```

2. アプリを起動します。初回は必要な部品をダウンロードするため、インターネット接続が必要です。

   ```bash
   dotnet run
   ```

3. ターミナルの `Now listening on:` の後に表示されたURLを、ブラウザで開きます。
   通常は `http://localhost:5000` です。ブラウザは自動では開きません。

4. 終了するときは、ターミナルで `Ctrl + C` を押します。

ポート5000が使用中の場合は、次のように別の番号を指定できます。

```bash
dotnet run --urls http://localhost:5050
```

`index.html` をダブルクリックして直接開いても動きません。必ず `dotnet run` で起動してください。

## ファイル構成

| ファイル | 役割 |
| --- | --- |
| `InventoryBlazorWasm.csproj` | プロジェクトの設定 |
| `Program.cs` | アプリの開始地点。ProductStore を DI に登録 |
| `Models/Product.cs` | 商品データの形と入力チェックのルール |
| `Services/ProductStore.cs` | 商品データの保管・検索・追加・更新・削除 |
| `App.razor` | URLに合うページを表示 |
| `_Imports.razor` | 全 .razor ファイル共通の using |
| `Layout/MainLayout.razor` | 全ページ共通の枠 |
| `Pages/Home.razor` | 商品一覧と削除（`/`） |
| `Pages/Create.razor` | 商品登録（`/create`） |
| `Pages/Edit.razor` | 商品編集（`/edit/商品ID`） |
| `wwwroot/index.html` | 最初に読み込まれるHTML |

## 初期データ

| Id | 商品名 | カテゴリ | 在庫数 | 単価 |
| --- | --- | --- | --- | --- |
| 1 | ノート | 文房具 | 50 | 150 |
| 2 | マグカップ | 食器 | 20 | 800 |
| 3 | USBケーブル | 電子機器 | 35 | 1200 |

## データの保存について

データはブラウザのメモリ上だけにあります。

- 画面内のリンクで移動しても、データは残ります。
- ページを再読み込みしたり、URLを直接入力して開いたりすると、初期データに戻ります。
- タブごとに別々のデータになり、ほかの人とも共有されません。

## 読む順番のおすすめ

1. `Models/Product.cs`：どんなデータを扱うか
2. `Services/ProductStore.cs`：データをどう操作するか
3. `Pages/Home.razor`：データをどう表示するか
4. `Pages/Create.razor` と `Pages/Edit.razor`：入力をどう受け取るか
