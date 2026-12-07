using InventoryWebApi.Data;
using InventoryWebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryWebApi.Controllers;

// リクエストを受け取り、結果を返す「受付係」のクラスです。
// データの操作は ProductStore に任せ、ここでは主に「どの結果を返すか」を決めます。
//
// [ApiController]：入力チェックで問題があれば自動で 400 を返すなど、API向けの機能を有効にします。
// [Route]：このクラスが担当するURLの共通部分です。
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductStore _productStore;

    // コンストラクター（クラスが作られるときに動く処理）です。
    // Program.cs で登録した ProductStore が、自動でここに渡されます。
    // 自分で new ProductStore() としないのは、リクエストのたびに
    // 新しい保管場所ができ、データが初期状態に戻ってしまうからです。
    public ProductsController(ProductStore productStore)
    {
        _productStore = productStore;
    }

    // 一覧：GET /api/products
    [HttpGet]
    public ActionResult<List<Product>> GetAllProducts()
    {
        // Ok(...) は、200（成功）と一緒にデータを返します。
        // C#のデータは自動でJSONに変換されるため、JSON.stringify のような処理は不要です。
        return Ok(_productStore.GetAll());
    }

    // 1件取得：GET /api/products/1
    // {id:int} の :int は「整数だけ受け付ける」という意味です。
    // URLの {id} の値が、引数の id に入ります。
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetProductById(int id)
    {
        var foundProduct = _productStore.FindById(id);

        if (foundProduct == null)
        {
            // 404（見つからない）を返します。
            // 200で空のデータを返すと、呼び出し側が失敗に気づきにくいためです。
            return NotFound();
        }

        return Ok(foundProduct);
    }

    // 登録：POST /api/products
    // [FromBody] は「リクエスト本文のJSONを Product に変換して受け取る」という意味です。
    [HttpPost]
    public ActionResult<Product> CreateProduct([FromBody] Product inputProduct)
    {
        var createdProduct = _productStore.Add(inputProduct);

        // 201（新しく作成した）を返します。
        // CreatedAtAction を使うと、作った商品のURLも Location ヘッダーに入るので、
        // 呼び出し側は登録した商品をどこから取得できるか分かります。
        // nameof(...) を使うのは、メソッド名の書き間違いを実行前に見つけるためです。
        return CreatedAtAction(
            nameof(GetProductById),
            new { id = createdProduct.Id },
            createdProduct);
    }

    // 更新：PUT /api/products/1
    // どの商品を更新するかは、JSON内のidではなくURLのidで決めます。
    // 2つのidが食い違っても、対象があいまいにならないようにするためです。
    // PUTは「丸ごと置き換える」操作なので、変更しない項目も含めて全項目を送ります。
    [HttpPut("{id:int}")]
    public ActionResult<Product> UpdateProduct(int id, [FromBody] Product inputProduct)
    {
        var updatedProduct = _productStore.Update(id, inputProduct);

        if (updatedProduct == null)
        {
            return NotFound();
        }

        // 更新結果をすぐ確認できるように、更新後の商品を返します。
        return Ok(updatedProduct);
    }

    // 削除：DELETE /api/products/1
    // 返すデータがないので、戻り値は「結果だけ」を表す IActionResult にします。
    [HttpDelete("{id:int}")]
    public IActionResult DeleteProduct(int id)
    {
        var isDeleted = _productStore.Delete(id);

        if (!isDeleted)
        {
            return NotFound();
        }

        // 204（成功したが、返す内容はない）を返します。
        return NoContent();
    }
}
