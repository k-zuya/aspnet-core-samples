using InventoryMvc.Data;
using InventoryMvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryMvc.Controllers;

// ブラウザからの要求を受け取り、データ操作と画面表示をつなぐクラスです。
// クラス名から「Controller」を除いた「Products」がURLに使われます。
//
// GET  … 画面を表示するとき（データは変更しない）
// POST … フォームを送信してデータを変更するとき
public class ProductsController : Controller
{
    private readonly ProductStore productStore;

    // Program.cs で登録した ProductStore が、自動でここに渡されます。
    // これを「依存性の注入（DI）」と呼びます。
    // 自分で new すると別の保管場所ができてしまうため、共有のものを受け取ります。
    public ProductsController(ProductStore productStore)
    {
        this.productStore = productStore;
    }

    // 一覧画面を表示します。 GET /Products
    [HttpGet]
    public IActionResult Index()
    {
        List<Product> allProducts = productStore.GetAll();

        // View(データ) と書くと、Views/Products/Index.cshtml にデータが渡ります。
        // メソッド名と同じ名前の画面ファイルが、自動で選ばれる決まりです。
        return View(allProducts);
    }

    // 登録画面を表示します。 GET /Products/Create
    [HttpGet]
    public IActionResult Create()
    {
        // フォームの初期表示用に、空の商品を渡します。
        return View(new Product());
    }

    // 登録フォームの内容を受け取ります。 POST /Products/Create
    // フォームの各入力欄の値は、名前が同じ Product の項目に自動で入ります。
    //
    // ValidateAntiForgeryToken は、別のサイトから勝手に送信される攻撃（CSRF）を
    // 防ぐため、このアプリの画面から送られたものかを確認します。
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product newProduct)
    {
        // ModelState.IsValid は、Product.cs の入力ルールを全て満たすと true になります。
        if (!ModelState.IsValid)
        {
            // 入力し直しの手間を減らすため、入力済みの内容を残して画面に戻します。
            return View(newProduct);
        }

        productStore.Add(newProduct);

        // 保存後は一覧へ移動させます。
        // 画面をそのまま返すと、再読み込みで同じ商品が二重登録されることがあるためです。
        // nameof(Index) は "Index" と同じ意味で、書き間違いをビルド時に発見できます。
        return RedirectToAction(nameof(Index));
    }

    // 編集画面を表示します。 GET /Products/Edit/2
    // 引数名の id は、Program.cs のURL設定「{id?}」に合わせています。
    [HttpGet]
    public IActionResult Edit(int id)
    {
        Product? foundProduct = productStore.FindById(id);

        // 存在しない番号をURLに入力されることもあるため、必ず確認します。
        if (foundProduct == null)
        {
            // 「見つからない」を表す 404 を返します。
            return NotFound();
        }

        return View(foundProduct);
    }

    // 編集フォームの内容を受け取ります。 POST /Products/Edit/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Product updatedProduct)
    {
        // 更新対象を確実に決めるため、URLの番号を使います。
        updatedProduct.Id = id;

        if (!ModelState.IsValid)
        {
            return View(updatedProduct);
        }

        bool isUpdated = productStore.Update(updatedProduct);

        // 編集中に、他の人がその商品を削除している場合があります。
        if (!isUpdated)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    // 商品を削除します。 POST /Products/Delete/2
    // GET で削除できると、リンクやURLを開いただけでデータが消えてしまいます。
    // そのため、削除は POST だけで受け付けます。
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        bool isDeleted = productStore.Delete(id);

        if (!isDeleted)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
