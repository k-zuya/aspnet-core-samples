// アプリの入口です。「dotnet run」をすると、このファイルが上から順に実行されます。

using InventoryMvc.Data;

// builder は、アプリを組み立てるための準備係です。
var builder = WebApplication.CreateBuilder(args);

// MVC（Model・View・Controller）の機能を使えるようにします。
builder.Services.AddControllersWithViews(options =>
{
    // 数値欄が空、または数値でない場合の標準メッセージは英語です。
    // 画面の表示を日本語にそろえるため、ここで置き換えます。
    var messageProvider = options.ModelBindingMessageProvider;

    messageProvider.SetValueMustNotBeNullAccessor(
        inputValue => "値を入力してください。");

    messageProvider.SetAttemptedValueIsInvalidAccessor(
        (inputValue, fieldName) => $"{fieldName}には正しい整数を入力してください。");
});

// ProductStore（商品データの保管場所）を登録します。
// AddSingleton は「アプリ全体で1つだけ作って使い回す」という意味です。
// アクセスのたびに作り直すと、登録した商品が毎回消えてしまうため、1つを共有します。
builder.Services.AddSingleton<ProductStore>();

// ここまでの設定をもとに、アプリ本体を作ります。
var app = builder.Build();

// URLと、呼び出す処理の対応を決めます。
// 例: /Products/Edit/2 → ProductsController の Edit を id=2 で呼び出す
// 「=」の右側は省略時の値なので、「/」を開くと商品一覧が表示されます。
// 「id?」の「?」は、id がなくてもよいという意味です。
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

// アプリを起動し、ブラウザからのアクセスを待ちます。
app.Run();
