using System.ComponentModel.DataAnnotations;

namespace InventoryWebApi.Models;

// 商品1件分のデータの形を決めるクラスです。
// JSではオブジェクトに自由に項目を足せますが、C#では先に項目名と型を決めます。
// 先に決めておくと、項目名の書き間違いや型の間違いに実行前に気づけます。
//
// [Required] や [Range] は入力チェックのルールです。
// ルールに合わないデータが送られると、コントローラーの処理が動く前に
// 自動で 400（リクエストの内容が不正）が返ります。
//
// C#の項目名は大文字始まり（Name）ですが、JSONでは自動的に小文字始まり（name）になります。
public class Product
{
    // 商品を区別するための番号。サーバー側で決めるので、登録時に送る必要はありません。
    public int Id { get; set; }

    // 商品名。
    // 初期値を "" にしているのは、null（値なし）の状態を作らないためです。
    [Required(ErrorMessage = "商品名は必須です。")]
    public string Name { get; set; } = "";

    // カテゴリ。
    [Required(ErrorMessage = "カテゴリは必須です。")]
    public string Category { get; set; } = "";

    // 在庫数。マイナスの在庫はありえないので、0以上に限定します。
    [Range(0, int.MaxValue, ErrorMessage = "在庫数は0以上で入力してください。")]
    public int Stock { get; set; }

    // 単価（円）。円には小数がないので、整数の int を使います。
    [Range(0, int.MaxValue, ErrorMessage = "単価は0以上で入力してください。")]
    public int Price { get; set; }
}
