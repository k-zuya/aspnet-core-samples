using InventoryBlazorWasm.Models;

namespace InventoryBlazorWasm.Services;

// 商品データの保管と、検索・追加・更新・削除を担当するクラスです。
//
// なぜ画面と分けるか：
// データの操作を1か所にまとめると、後から保存先をDBなどに変えるとき、
// 主にこのクラスを直せば済むからです。
public class ProductStore
{
    // 商品の一覧です。ブラウザのメモリ上にあるだけなので、再読み込みすると初期データに戻ります。
    // private にして、ほかのクラスから直接書き換えられないようにしています。
    private readonly List<Product> products = new()
    {
        new Product { Id = 1, Name = "ノート", Category = "文房具", Stock = 50, Price = 150 },
        new Product { Id = 2, Name = "マグカップ", Category = "食器", Stock = 20, Price = 800 },
        new Product { Id = 3, Name = "USBケーブル", Category = "電子機器", Stock = 35, Price = 1200 }
    };

    // 次に登録する商品の Id です。初期データが3件あるので、4から始めます。
    // 「件数 + 1」にしないのは、削除した後に Id が重複することがあるためです。
    private int nextProductId = 4;

    // 全商品を返します。
    // Select は JavaScript の map と同じで、1件ずつ変換します。ここではコピーに変換しています。
    public List<Product> GetAll()
    {
        return products.Select(product => CopyProduct(product)).ToList();
    }

    // Id が一致する商品を1件探します。見つからなければ null を返します。
    // 戻り値の「Product?」の「?」は、null の可能性があるという意味です。
    public Product? FindById(int productId)
    {
        Product? foundProduct = FindStoredProduct(productId);

        // なぜコピーを返すか：
        // 本物を渡すと、編集画面で入力した瞬間に保管中のデータまで変わり、
        // 「キャンセル」しても元に戻せなくなるためです。
        return foundProduct is null ? null : CopyProduct(foundProduct);
    }

    // 商品を追加します。
    public void Add(Product newProduct)
    {
        Product productToStore = CopyProduct(newProduct);

        // Id は重複しないよう、画面ではなくここで決めます。
        productToStore.Id = nextProductId;
        nextProductId++;

        products.Add(productToStore);
    }

    // 商品を更新します。成功したら true、対象が無ければ false を返します。
    public bool Update(Product editedProduct)
    {
        Product? storedProduct = FindStoredProduct(editedProduct.Id);

        if (storedProduct is null)
        {
            return false;
        }

        // Id は商品を区別する番号なので変更せず、ほかの項目だけを書き換えます。
        storedProduct.Name = editedProduct.Name;
        storedProduct.Category = editedProduct.Category;
        storedProduct.Stock = editedProduct.Stock;
        storedProduct.Price = editedProduct.Price;
        return true;
    }

    // 商品を削除します。成功したら true、対象が無ければ false を返します。
    public bool Delete(int productId)
    {
        // RemoveAll は、条件に合うものをすべて消し、消した件数を返します。
        int deletedCount = products.RemoveAll(product => product.Id == productId);
        return deletedCount > 0;
    }

    // 保管中の「本物」の商品を探します。このクラスの中だけで使います。
    // FirstOrDefault は JavaScript の find に近く、見つからなければ null を返します。
    private Product? FindStoredProduct(int productId)
    {
        return products.FirstOrDefault(product => product.Id == productId);
    }

    // 同じ内容を持つ、別の Product を作ります。
    // 「変数 = product」だけでは同じ実体を指すので、new で作り直す必要があります。
    private static Product CopyProduct(Product sourceProduct)
    {
        return new Product
        {
            Id = sourceProduct.Id,
            Name = sourceProduct.Name,
            Category = sourceProduct.Category,
            Stock = sourceProduct.Stock,
            Price = sourceProduct.Price
        };
    }
}
