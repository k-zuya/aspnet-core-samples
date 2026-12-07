using InventoryRazor.Data;
using InventoryRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace InventoryRazor.Pages;

// 一覧画面の処理を書くクラス。見た目は Index.cshtml に書く。
// 見た目と処理を分けるのは、どちらかを直すときに読む場所を絞れるから。
public class IndexModel : PageModel
{
    // 画面に表示する商品の一覧。Index.cshtml から Model.Products として使う。
    // private set にして、このクラスの外から一覧を差し替えられないようにする。
    public List<Product> Products { get; private set; } = new List<Product>();

    // 画面を開いたとき（GET）に呼ばれる。
    public void OnGet()
    {
        Products = ProductStore.GetAll();
    }

    // 削除ボタンが押されたとき（POST）に呼ばれる。
    // 名前は「OnPost + ハンドラ名」という決まり。画面側の asp-page-handler="Delete" と対応する。
    // 引数の id には、画面側の asp-route-id の値が自動で入る。
    public IActionResult OnPostDelete(int id)
    {
        // すでに削除済みでも「商品がない」という結果は同じなので、戻り値は確認しない。
        ProductStore.Delete(id);

        // 処理後に一覧画面を開き直す。
        // こうすると、ブラウザを再読み込みしても削除の送信が繰り返されない。
        return RedirectToPage("/Index");
    }
}
