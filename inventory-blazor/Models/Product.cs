// [Required] や [Range] などの入力チェック用の目印を使うために読み込む
using System.ComponentModel.DataAnnotations;

namespace InventoryBlazor.Models;

// 商品1件分のデータの形を表すクラス。
// JS の { id: 1, name: "ノート", ... } と似ているが、
// C# では「どの項目に、どの型の値が入るか」を先に決めておく。
//
// 入力チェックのルールもここに書く。
// 登録画面と編集画面の両方で、同じルールを使い回せるため。
public class Product
{
    // 商品を見分けるための番号。ProductStore が自動で付ける
    public int Id { get; set; }

    // 商品名。
    // 初期値を空文字にしておくと、null（値なし）によるエラーを防げる
    [Required(ErrorMessage = "商品名を入力してください。")]
    public string Name { get; set; } = "";

    // カテゴリ
    [Required(ErrorMessage = "カテゴリを入力してください。")]
    public string Category { get; set; } = "";

    // 在庫数。マイナスの在庫はありえないので、0以上に制限する。
    // int.MaxValue は int に入る最大の数（約21億）
    [Range(0, int.MaxValue, ErrorMessage = "在庫数は0以上で入力してください。")]
    public int Stock { get; set; }

    // 単価（円）。円には小数がないので int を使う
    [Range(0, int.MaxValue, ErrorMessage = "単価は0以上で入力してください。")]
    public int Price { get; set; }
}
