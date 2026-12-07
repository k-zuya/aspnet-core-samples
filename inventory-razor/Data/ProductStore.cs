using InventoryRazor.Models;

namespace InventoryRazor.Data;

// 商品データの保管と、検索・追加・更新・削除を担当するクラス。
//
// static にする理由：
// 画面のクラスはアクセスのたびに作り直されるため、そこにデータを置くと消えてしまう。
// static にすると、アプリが動いている間は同じデータを全画面で共有できる。
//
// 注意：メモリ上にあるだけなので、アプリを止めるとデータは初期状態に戻る。
public static class ProductStore
{
    // 商品の一覧。private にして、必ず下のメソッドを通して操作させる。
    // 好きな場所から直接書き換えられると、不具合の原因を探しにくくなるため。
    private static readonly List<Product> products = new List<Product>
    {
        new Product { Id = 1, Name = "ノート", Category = "文房具", Stock = 50, Price = 150 },
        new Product { Id = 2, Name = "マグカップ", Category = "食器", Stock = 20, Price = 800 },
        new Product { Id = 3, Name = "USBケーブル", Category = "電子機器", Stock = 35, Price = 1200 }
    };

    // 次に登録する商品の番号。初期データで3番まで使っているので、4から始める。
    // 「件数 + 1」にしないのは、削除後に番号が重複することがあるため。
    private static int nextProductId = 4;

    // lock で使う「鍵」。
    // Web アプリには複数の人が同時にアクセスすることがある。
    // 同時に一覧を書き換えると壊れるおそれがあるので、1人ずつ順番に処理させる。
    private static readonly object productsLock = new object();

    // 商品を全件返す。
    public static List<Product> GetAll()
    {
        lock (productsLock)
        {
            // ToList() で一覧のコピーを作って返す。
            // 画面に表示している途中で、元の一覧に追加や削除があっても影響を受けないようにするため。
            return products.OrderBy(product => product.Id).ToList();
        }
    }

    // 番号が一致する商品を1件探す。
    // 戻り値の「Product?」の ? は、「見つからず null を返すことがある」という意味。
    public static Product? FindById(int productId)
    {
        lock (productsLock)
        {
            // FirstOrDefault は JavaScript の find とほぼ同じ働きをする。
            return products.FirstOrDefault(product => product.Id == productId);
        }
    }

    // 商品を追加する。
    public static void Add(Product newProduct)
    {
        lock (productsLock)
        {
            // 番号の重複を防ぐため、画面から届いた値は使わず、必ずここで番号を付ける。
            newProduct.Id = nextProductId;
            nextProductId++;

            products.Add(newProduct);
        }
    }

    // 商品を更新する。更新できたら true、対象がなければ false を返す。
    public static bool Update(Product updatedProduct)
    {
        lock (productsLock)
        {
            // 同じ番号の商品が、一覧の何番目にあるかを調べる。
            int productIndex = products.FindIndex(product => product.Id == updatedProduct.Id);

            // FindIndex は、見つからないと -1 を返す（JavaScript の findIndex と同じ）。
            if (productIndex == -1)
            {
                return false;
            }

            // 見つかった位置の商品を、新しい内容に置き換える。
            products[productIndex] = updatedProduct;
            return true;
        }
    }

    // 商品を削除する。削除できたら true、対象がなければ false を返す。
    public static bool Delete(int productId)
    {
        lock (productsLock)
        {
            // RemoveAll は、条件に合うものを削除して「削除した件数」を返す。
            int deletedCount = products.RemoveAll(product => product.Id == productId);
            return deletedCount > 0;
        }
    }
}
