using InventoryMvc.Models;

namespace InventoryMvc.Data;

// 商品データの保管と、検索・追加・更新・削除を担当するクラスです。
// データ操作をここにまとめると、後でDBに変えるときの修正箇所を減らせます。
//
// データはメモリ上にあるので、アプリを終了すると初期データの3件に戻ります。
public class ProductStore
{
    // 商品の一覧です。List は、JSの配列のように要素を追加・削除できます。
    // private にして、他のクラスから直接書き換えられないようにしています。
    private readonly List<Product> products = new()
    {
        new Product { Id = 1, Name = "ノート", Category = "文房具", Stock = 50, Price = 150 },
        new Product { Id = 2, Name = "マグカップ", Category = "食器", Stock = 20, Price = 800 },
        new Product { Id = 3, Name = "USBケーブル", Category = "電子機器", Stock = 35, Price = 1200 }
    };

    // 次に登録する商品の番号です。初期データが3番まであるので、4から始めます。
    // 「件数 + 1」で決めると、削除した後に番号が重複することがあるため、別に管理します。
    private int nextProductId = 4;

    // 同時に複数の人が操作したときに、データが壊れるのを防ぐための「鍵」です。
    // lock (productsLock) { ... } の中は、一度に1つの処理しか入れません。
    // Webアプリは複数のアクセスを同時に処理するため、この対策が必要です。
    private readonly object productsLock = new();

    // 全商品を返します。
    public List<Product> GetAll()
    {
        lock (productsLock)
        {
            // ToList() で一覧のコピーを作って返します。
            // 画面に表示している途中で商品が増減しても、エラーにならないようにするためです。
            return products.ToList();
        }
    }

    // 番号が一致する商品を1件探します。
    // 戻り値の「Product?」は「見つからなければ null を返す」という意味です。
    public Product? FindById(int productId)
    {
        lock (productsLock)
        {
            // FirstOrDefault は、JSの配列の find とほぼ同じ働きをします。
            return products.FirstOrDefault(product => product.Id == productId);
        }
    }

    // 商品を追加します。
    public void Add(Product newProduct)
    {
        lock (productsLock)
        {
            // 送られてきた番号は使わず、必ずここで番号を付けて重複を防ぎます。
            newProduct.Id = nextProductId;
            nextProductId++;

            products.Add(newProduct);
        }
    }

    // 商品を更新します。成功したら true、対象がなければ false を返します。
    public bool Update(Product updatedProduct)
    {
        lock (productsLock)
        {
            // FindIndex は、条件に合う要素の位置を返します。なければ -1 です。
            int productIndex = products.FindIndex(product => product.Id == updatedProduct.Id);

            if (productIndex == -1)
            {
                return false;
            }

            // 同じ位置の商品を入れ替えるので、一覧の並び順は変わりません。
            products[productIndex] = updatedProduct;
            return true;
        }
    }

    // 商品を削除します。成功したら true、対象がなければ false を返します。
    public bool Delete(int productId)
    {
        lock (productsLock)
        {
            // RemoveAll は条件に合う要素を削除し、削除した件数を返します。
            int deletedCount = products.RemoveAll(product => product.Id == productId);
            return deletedCount > 0;
        }
    }
}
