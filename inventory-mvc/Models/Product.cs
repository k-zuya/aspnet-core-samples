// 入力チェック用の [Required] や [Range] を使うために読み込みます。
using System.ComponentModel.DataAnnotations;

namespace InventoryMvc.Models;

// 商品1件分のデータの形を決めるクラスです。
// JSの { id: 1, name: "ノート" } のようなオブジェクトの「設計図」と考えてください。
//
// [ ] で囲まれた部分は「属性」といい、項目に追加情報を付けるものです。
// 入力ルールをここにまとめると、登録と編集の両方で同じルールを使えます。
public class Product
{
    // 商品を区別する番号。重複を防ぐため、利用者ではなく ProductStore が決めます。
    // { get; set; } は「読み取りも書き込みもできる」という意味です。
    public int Id { get; set; }

    // Display は画面に表示する項目名、Required は必須入力の指定です。
    // 最初の値を空文字にしているのは、null（値なし）の状態を避けるためです。
    [Display(Name = "商品名")]
    [Required(ErrorMessage = "商品名を入力してください。")]
    public string Name { get; set; } = "";

    [Display(Name = "カテゴリ")]
    [Required(ErrorMessage = "カテゴリを入力してください。")]
    public string Category { get; set; } = "";

    // 在庫数がマイナスになるのは不自然なので、0以上に制限します。
    // int.MaxValue は、int型で扱える最大の数です。
    [Display(Name = "在庫数")]
    [Range(0, int.MaxValue, ErrorMessage = "在庫数は0以上で入力してください。")]
    public int Stock { get; set; }

    // 日本円は小数を使わないため、整数の int にしています。
    [Display(Name = "単価")]
    [Range(0, int.MaxValue, ErrorMessage = "単価は0以上で入力してください。")]
    public int Price { get; set; }
}
