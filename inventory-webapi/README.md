# 在庫管理サンプル（ASP.NET Core Web API版）

商品の一覧・登録・編集・削除ができる、最小構成の Web API です。
画面はなく、リクエストを送ると JSON が返ります。

データはメモリ上に保持するため、DBの準備やログインは不要です。
**アプリを停止すると、データは初期の3件に戻ります。**

## 必要なもの

- .NET 8 SDK

次のコマンドで、`8.0.` から始まるものが表示されれば準備完了です。

```bash
dotnet --list-sdks
```

## 起動方法

1. ターミナルで、`InventoryWebApi.csproj` があるフォルダーに移動します。
2. 次のコマンドを実行します。

   ```bash
   dotnet run
   ```

3. `Now listening on: http://localhost:5000` と表示されたら起動完了です。
4. ブラウザで <http://localhost:5000/api/products> を開くと、商品一覧のJSONが表示されます。

停止するには、ターミナルで `Ctrl + C` を押します。

ポート5000がほかのアプリで使用中の場合は、`appsettings.json` の `Urls` の番号を変更してください。
その場合は、以下のURLと `InventoryWebApi.http` の番号も読み替えてください。

## ファイル構成

```text
InventoryWebApi/
├── InventoryWebApi.csproj        プロジェクトの設定（.NETのバージョンなど）
├── Program.cs                    アプリの入り口。起動時の準備をする
├── appsettings.json              接続先URLやログの設定
├── InventoryWebApi.http          動作確認用のリクエスト例
├── README.md                     この説明書
├── Models/
│   └── Product.cs                商品データの形と入力チェックのルール
├── Data/
│   └── ProductStore.cs           データの保持と、検索・追加・更新・削除
└── Controllers/
    └── ProductsController.cs     URLごとの受付と、返す結果の決定
```

処理は次の順に流れます。

```text
リクエスト → ProductsController（受付） → ProductStore（データ操作） → JSONで返す
```

## API一覧

| 操作 | メソッド | URL | 成功時 | 商品がない場合 |
| --- | --- | --- | --- | --- |
| 一覧 | GET | `/api/products` | 200 | 200（空の配列） |
| 1件取得 | GET | `/api/products/{id}` | 200 | 404 |
| 登録 | POST | `/api/products` | 201 | － |
| 更新 | PUT | `/api/products/{id}` | 200 | 404 |
| 削除 | DELETE | `/api/products/{id}` | 204 | 404 |

登録と更新では、商品名やカテゴリが空の場合や、在庫数や単価がマイナスの場合に 400 が返ります。

## 初期データ

| Id | 商品名 | カテゴリ | 在庫数 | 単価 |
| --- | --- | --- | --- | --- |
| 1 | ノート | 文房具 | 50 | 150 |
| 2 | マグカップ | 食器 | 20 | 800 |
| 3 | USBケーブル | 電子機器 | 35 | 1200 |

## curl での動作確認

アプリを起動したまま、**別のターミナル**で上から順に実行してください。
`-i` は、ステータスコード（200や404など）も表示する指定です。

以下は Mac、Linux、Windows の Git Bash 向けの書き方です。
PowerShell やコマンドプロンプトでは引用符や改行の扱いが異なるため、
`InventoryWebApi.http` を使う方法をおすすめします。

### 1. 一覧（GET）

```bash
curl -i http://localhost:5000/api/products
```

返ってくるJSON（見やすいように改行しています）：

```json
[
  { "id": 1, "name": "ノート", "category": "文房具", "stock": 50, "price": 150 },
  { "id": 2, "name": "マグカップ", "category": "食器", "stock": 20, "price": 800 },
  { "id": 3, "name": "USBケーブル", "category": "電子機器", "stock": 35, "price": 1200 }
]
```

### 2. 登録（POST）

`id` はサーバーが決めるので送りません。起動後最初の登録なら `id` は4になります。

```bash
curl -i -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"ボールペン","category":"文房具","stock":100,"price":120}'
```

`201 Created` と、登録された商品が返ります。

### 3. 更新（PUT）

`id=1` のノートの在庫数を45、単価を180に変更します。
PUTは丸ごと置き換える操作なので、変更しない項目も送ります。

```bash
curl -i -X PUT http://localhost:5000/api/products/1 \
  -H "Content-Type: application/json" \
  -d '{"name":"ノート","category":"文房具","stock":45,"price":180}'
```

`200 OK` と、更新後の商品が返ります。

### 4. 削除（DELETE）

手順2で登録した `id=4` の商品を削除します。

```bash
curl -i -X DELETE http://localhost:5000/api/products/4
```

`204 No Content` が返れば成功です。もう一度実行すると、商品がないため `404 Not Found` になります。
