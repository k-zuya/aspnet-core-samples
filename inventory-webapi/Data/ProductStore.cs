using InventoryWebApi.Models;

namespace InventoryWebApi.Data;

// 商品データをメモリ上に保管し、検索・追加・更新・削除を行うクラスです。
//
// なぜコントローラーと分けるのか：
//   「リクエストの受付」と「データの管理」を分けておくと、
//   あとでDBに変えたくなったとき、主にこのクラスの修正で済むからです。
//
// 注意：メモリ上のデータなので、アプリを止めると初期データの3件に戻ります。
public class ProductStore
{
    // 商品の一覧。List は、JSの配列のように後から増減できる入れ物です。
    // private にして、このクラスのメソッド以外から勝手に変更されるのを防ぎます。
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "ノート", Category = "文房具", Stock = 50, Price = 150 },
        new Product { Id = 2, Name = "マグカップ", Category = "食器", Stock = 20, Price = 800 },
        new Product { Id = 3, Name = "USBケーブル", Category = "電子機器", Stock = 35, Price = 1200 }
    };

    // 次に登録する商品のId。初期データが3まで使っているので、4から始めます。
    // 「件数 + 1」で決めないのは、途中の商品を削除したときにIdが重複するからです。
    private int _nextProductId = 4;

    // 同時アクセスによるデータの破損を防ぐための「鍵」です。
    // Web APIでは複数のリクエストが同時に処理されることがあります。
    // lock (_lockObject) { ... } の中は、一度に1つの処理しか入れません。
    private readonly object _lockObject = new();

    // 全商品を取得します。
    public List<Product> GetAll()
    {
        lock (_lockObject)
        {
            // ToList() で一覧のコピーを作って返します。
            // 元の一覧を渡すと、読み取り中に別のリクエストが追加や削除をした場合に
            // エラーになる可能性があるためです。
            return _products.ToList();
        }
    }

    // 指定したIdの商品を1件探します。
    // 戻り値の「Product?」の ? は、「見つからず null になることもある」という意味です。
    public Product? FindById(int productId)
    {
        lock (_lockObject)
        {
            // FirstOrDefault は、JSの配列の find とほぼ同じです。
            // 条件に合う最初の1件を返し、なければ null を返します。
            return _products.FirstOrDefault(product => product.Id == productId);
        }
    }

    // 商品を追加し、Idが決まった商品を返します。
    public Product Add(Product inputProduct)
    {
        lock (_lockObject)
        {
            // 送られてきた Id は使わず、サーバー側で決めた番号を付けます。
            // 利用者が自由に決められると、既存の商品とIdが重複するおそれがあるためです。
            var newProduct = new Product
            {
                Id = _nextProductId,
                Name = inputProduct.Name,
                Category = inputProduct.Category,
                Stock = inputProduct.Stock,
                Price = inputProduct.Price
            };

            _products.Add(newProduct);

            // 次の登録に備えて、番号を1つ進めます。
            _nextProductId++;

            return newProduct;
        }
    }

    // 指定したIdの商品を更新し、更新後の商品を返します。なければ null を返します。
    public Product? Update(int productId, Product inputProduct)
    {
        lock (_lockObject)
        {
            // FindIndex は、JSの findIndex と同じです。見つからなければ -1 を返します。
            var productIndex = _products.FindIndex(product => product.Id == productId);

            if (productIndex == -1)
            {
                return null;
            }

            // 元の商品の項目を1つずつ書き換えず、新しい商品を作って丸ごと差し替えます。
            // 別のリクエストが元の商品を読んでいる途中でも、
            // 「名前だけ新しく、価格は古い」という中途半端な状態を見せないためです。
            var updatedProduct = new Product
            {
                Id = productId,
                Name = inputProduct.Name,
                Category = inputProduct.Category,
                Stock = inputProduct.Stock,
                Price = inputProduct.Price
            };

            _products[productIndex] = updatedProduct;

            return updatedProduct;
        }
    }

    // 指定したIdの商品を削除します。削除できたら true、なければ false を返します。
    public bool Delete(int productId)
    {
        lock (_lockObject)
        {
            // RemoveAll は、条件に合うものを削除し、削除した件数を返します。
            // 1件以上なら「削除できた」と判断できます。
            var deletedCount = _products.RemoveAll(product => product.Id == productId);

            return deletedCount > 0;
        }
    }
}
