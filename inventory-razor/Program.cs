// アプリの出発点。「dotnet run」を実行すると、このファイルが上から順に動く。

// アプリを組み立てるための準備係を作る。appsettings.json もここで読み込まれる。
var builder = WebApplication.CreateBuilder(args);

// Razor Pages（画面ごとに .cshtml と .cshtml.cs を組にする仕組み）を使えるようにする。
builder.Services.AddRazorPages().AddMvcOptions(options =>
{
    // 数値欄が空、または数値に変換できないときの標準メッセージは英語。
    // 利用者が読めるように、日本語のメッセージに差し替える。
    // 「value => ...」は JavaScript のアロー関数と同じような書き方。
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(
        value => "数値を入力してください。");

    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (value, fieldName) => $"{fieldName}に正しい値を入力してください。");
});

// 準備した内容をもとに、アプリ本体を作る。
var app = builder.Build();

// URL と Pages フォルダのファイルを結び付ける。
// 例：/Create にアクセスすると Pages/Create.cshtml が表示される。
app.MapRazorPages();

// アプリを起動する。停止する（Ctrl + C）まで、ここでアクセスを待ち続ける。
app.Run();
