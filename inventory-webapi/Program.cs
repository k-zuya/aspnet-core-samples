// アプリの入り口です。dotnet run を実行すると、このファイルが上から順に動きます。

using InventoryWebApi.Data;

// 「builder」は、アプリを組み立てるための準備係です。
var builder = WebApplication.CreateBuilder(args);

// コントローラー（URLごとの処理を書いたクラス）を使えるようにします。
builder.Services.AddControllers();

// ProductStore（商品データの保管場所）を登録します。
// 登録しておくと、必要とするクラスに ASP.NET Core が自動で渡してくれます。
// この仕組みを「依存性の注入（DI）」と呼びます。
//
// なぜ AddSingleton なのか：
//   Singleton は「アプリ全体で1つだけ作って使い回す」という意味です。
//   AddScoped や AddTransient にすると、リクエストのたびに新しく作られ、
//   登録した商品が次のリクエストでは消えてしまいます。
builder.Services.AddSingleton<ProductStore>();

// 準備した内容をもとに、アプリ本体を作ります。
var app = builder.Build();

// 各コントローラーに書いた URL の設定を有効にします。
// これがないと、どの URL にアクセスしても 404 になります。
app.MapControllers();

// サーバーを起動し、リクエストを待ち続けます（Ctrl + C で停止）。
app.Run();
