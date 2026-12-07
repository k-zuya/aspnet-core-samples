using InventoryRazor.Data;
using InventoryRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryRazor.Pages;

// 編集画面の処理を書くクラス。
public class EditModel : PageModel
{
    // 画面に表示する値と、フォームから送られてきた値の両方をここで扱う。
    [BindProperty]
    public Product Product { get; set; } = new Product();

    // 画面を開いたとき（GET）に呼ばれる。
    // /Edit/1 を開くと、引数の id に 1 が入る。
    public IActionResult OnGet(int id)
    {
        Product? foundProduct = ProductStore.FindById(id);

        // 存在しない番号を URL に直接入力されることもあるので、必ず確認する。
        if (foundProduct == null)
        {
            // 「見つかりません」を表す 404 を返す。
            return NotFound();
        }

        // 見つかった商品を入れておくと、入力欄に今の値が表示される。
        Product = foundProduct;
        return Page();
    }

    // 「更新する」ボタンが押されたとき（POST）に呼ばれる。
    public IActionResult OnPost(int id)
    {
        // 入力に問題があれば、保存せずに同じ画面でエラーを表示する。
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // フォームには番号の入力欄がないので、URL の番号を更新対象として設定する。
        Product.Id = id;

        bool isUpdated = ProductStore.Update(Product);

        // 編集している間に、ほかの人が商品を削除している場合もある。
        if (!isUpdated)
        {
            return NotFound();
        }

        return RedirectToPage("/Index");
    }
}
