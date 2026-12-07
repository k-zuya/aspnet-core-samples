using InventoryRazor.Data;
using InventoryRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryRazor.Pages;

// 登録画面の処理を書くクラス。
public class CreateModel : PageModel
{
    // [BindProperty] を付けると、フォームの入力値が送信時に自動でここへ入る。
    // 入力欄の値を1つずつ取り出すコードを書かずに済む。
    [BindProperty]
    public Product Product { get; set; } = new Product();

    // 画面を開いたとき（GET）に呼ばれる。
    public void OnGet()
    {
        // 空の入力欄を表示するだけなので、処理は必要ない。
    }

    // 「登録する」ボタンが押されたとき（POST）に呼ばれる。
    public IActionResult OnPost()
    {
        // ModelState.IsValid は、Product.cs に書いた入力チェックの結果。
        // ブラウザ側の制限は回避できるので、サーバー側でも必ず確認する。
        if (!ModelState.IsValid)
        {
            // 同じ画面をもう一度表示する。入力済みの値は残り、エラーメッセージが出る。
            return Page();
        }

        ProductStore.Add(Product);

        // 一覧画面へ移動する。
        // 移動しておくと、再読み込みで同じ商品が二重に登録されるのを防げる。
        return RedirectToPage("/Index");
    }
}
