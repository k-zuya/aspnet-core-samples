using System.ComponentModel.DataAnnotations;

namespace InventoryBlazorWasm.Models;

// 商品1件分のデータを表すクラスです。
// JavaScript の { id: 1, name: "ノート", ... } に「型」を付けたものと考えてください。
//
// [Required] や [Range] は入力チェックのルールです。
// ここに書いておくと、登録画面と編集画面の両方で同じルールを使えます。
public class Product
{
    // 商品を区別するための番号です。ProductStore が自動で決めます。
    public int Id { get; set; }

    // 商品名です。
    // 初期値を空文字にするのは、null のまま使ってエラーになるのを防ぐためです。
    [Required(ErrorMessage = "商品名を入力してください。")]
    public string Name { get; set; } = string.Empty;

    // カテゴリです。
    [Required(ErrorMessage = "カテゴリを入力してください。")]
    public string Category { get; set; } = string.Empty;

    // 在庫数です。int.MaxValue は、int で扱える一番大きな数です。
    [Range(0, int.MaxValue, ErrorMessage = "在庫数は0以上で入力してください。")]
    public int Stock { get; set; }

    // 単価（円）です。
    [Range(0, int.MaxValue, ErrorMessage = "単価は0以上で入力してください。")]
    public int Price { get; set; }
}
