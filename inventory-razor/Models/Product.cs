// [Required] や [Range] などの入力チェック用の部品を使うために必要。
using System.ComponentModel.DataAnnotations;

namespace InventoryRazor.Models;

// 商品1件分のデータの形を決めるクラス。
// JavaScript の { id: 1, name: "ノート" } のようなオブジェクトの「設計図」にあたる。
//
// 入力チェックのルールをここに書く理由：
// 登録画面と編集画面の両方で、同じルールを使い回せるから。
public class Product
{
    // 商品を見分けるための番号。利用者には入力させず、ProductStore が自動で付ける。
    public int Id { get; set; }

    // [Display] は画面に表示する項目名、[Required] は「必須入力」の指定。
    // 最初の値を "" にするのは、null（値がない状態）を避けるため。
    [Display(Name = "商品名")]
    [Required(ErrorMessage = "商品名を入力してください。")]
    [StringLength(50, ErrorMessage = "商品名は50文字以内で入力してください。")]
    public string Name { get; set; } = "";

    [Display(Name = "カテゴリ")]
    [Required(ErrorMessage = "カテゴリを入力してください。")]
    [StringLength(30, ErrorMessage = "カテゴリは30文字以内で入力してください。")]
    public string Category { get; set; } = "";

    // 在庫数がマイナスになるのはおかしいので、0以上に制限する。
    [Display(Name = "在庫数")]
    [Range(0, 1000000, ErrorMessage = "在庫数は0～1000000の範囲で入力してください。")]
    public int Stock { get; set; }

    // 日本円には小数がないので、整数の int を使う。
    [Display(Name = "単価")]
    [Range(0, 100000000, ErrorMessage = "単価は0～100000000の範囲で入力してください。")]
    public int Price { get; set; }
}
