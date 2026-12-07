using InventoryBlazorWasm;
using InventoryBlazorWasm.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

// アプリはここから始まります。
// このコードはサーバーではなく、ブラウザの中で実行されます。
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// index.html の <div id="app"> の中に、App.razor の内容を表示します。
// 「#app」は、JavaScript の document.querySelector("#app") と同じ書き方です。
builder.RootComponents.Add<App>("#app");

// 各ページの <PageTitle> で、ブラウザのタブ名を変えられるようにします。
builder.RootComponents.Add<HeadOutlet>("head::after");

// ProductStore を DI（依存性の注入）サービスとして登録します。
// DI とは、必要な部品を自分で new せず、Blazor から渡してもらう仕組みです。
//
// なぜ Singleton か：
// アプリ全体で同じ1個の ProductStore を使い回すためです。
// ページごとに別々の ProductStore を作ると、登録した商品が一覧に出てきません。
builder.Services.AddSingleton<ProductStore>();

// アプリを起動します。
await builder.Build().RunAsync();
