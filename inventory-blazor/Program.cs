// このファイルはアプリの出発点。「準備」→「組み立て」→「起動」の順に進む。

using InventoryBlazor.Components;
using InventoryBlazor.Data;

// ---------- 1. 準備：アプリで使う部品を登録する ----------
var builder = WebApplication.CreateBuilder(args);

// Blazor の画面（.razor ファイル）を使えるようにする。
// AddInteractiveServerComponents は、ボタンのクリックなどを
// サーバー側の C# で処理するために必要。
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

// 商品データの置き場所を DI（依存性の注入）に登録する。
// DI とは「必要な部品を、自分で new せずに受け取る」仕組みのこと。
//
// AddSingleton は「アプリ全体で1個だけ作って使い回す」という意味。
// 画面ごとに別々の ProductStore が作られると、
// 登録した商品が一覧画面に出てこなくなるため、1個を共有する。
builder.Services.AddSingleton<ProductStore>();

// ---------- 2. 組み立て：リクエストの処理方法を決める ----------
var app = builder.Build();

// 偽サイトからの不正なフォーム送信を防ぐ機能。
// Blazor の画面はこの機能を前提にしているので、省略するとエラーになる。
app.UseAntiforgery();

// App.razor を土台として、各ページをURLに結び付ける。
// 上の AddInteractiveServerComponents が「部品の登録」で、
// こちらは「実際に使う」という指定。両方そろって初めてボタンが動く。
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// ---------- 3. 起動 ----------
app.Run();
