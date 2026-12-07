using InventoryBlazor.Models;

namespace InventoryBlazor.Data;

// 商品データを保管し、検索・追加・更新・削除を受け持つクラス。
// データはメモリ上にあるだけなので、アプリを止めると初期の3件に戻る。
//
// 画面側に直接データを持たせず、このクラスにまとめる理由：
// 後でデータベースに変えたくなったとき、主にここを直せば済むため。
public class ProductStore
{
    // 商品の一覧。JS の配列のように、後から追加や削除ができる。
    // private にして、外から勝手に書き換えられないようにしている
    private readonly List<Product> products = new()
    {
        new Product { Id = 1, Name = "ノート", Category = "文房具", Stock = 50, Price = 150 },
        new Product { Id = 2, Name = "マグカップ", Category = "食器", Stock = 20, Price = 800 },
        new Product { Id = 3, Name = "USBケーブル", Category = "電子機器", Stock = 35, Price = 1200 }
    };

    // 次に登録する商品に付ける番号。初期データが3番までなので4から始める。
    // 「件数 + 1」で決めると、削除した後に番号が重複することがあるため、
    // 専用の変数で数えている
    private int nextProductId = 4;

    // 同時アクセスによる事故を防ぐための「鍵」。
    // このクラスは全利用者で共有するので、2人が同時に操作する可能性がある。
    // lock (storeLock) { ... } の中は、一度に1人しか実行できない
    private readonly object storeLock = new();

    // 全商品を取得する
    public List<Product> GetAll()
    {
        lock (storeLock)
        {
            // Select は JS の map と同じで、全件を変換する。
            // ToList は、その結果を新しいリストにする
            return products.Select(CopyProduct).ToList();
        }
    }

    // 番号で商品を1件探す。
    // 戻り値の「Product?」の ? は、見つからなければ null を返すという意味
    public Product? FindById(int productId)
    {
        lock (storeLock)
        {
            // FirstOrDefault は JS の find とほぼ同じ
            var foundProduct = products.FirstOrDefault(product => product.Id == productId);

            return foundProduct is null ? null : CopyProduct(foundProduct);
        }
    }

    // 商品を追加する
    public void Add(Product newProduct)
    {
        lock (storeLock)
        {
            var productToAdd = CopyProduct(newProduct);

            // 番号の重複を防ぐため、画面側ではなくここで番号を決める
            productToAdd.Id = nextProductId;
            nextProductId++;

            products.Add(productToAdd);
        }
    }

    // 商品を更新する。成功なら true、対象がなければ false を返す。
    // 編集中に別の人が削除している場合があるので、結果を知らせる必要がある
    public bool Update(Product editedProduct)
    {
        lock (storeLock)
        {
            var existingProduct = products.FirstOrDefault(product => product.Id == editedProduct.Id);

            if (existingProduct is null)
            {
                return false;
            }

            // Id は商品を見分ける番号なので変更しない
            existingProduct.Name = editedProduct.Name;
            existingProduct.Category = editedProduct.Category;
            existingProduct.Stock = editedProduct.Stock;
            existingProduct.Price = editedProduct.Price;

            return true;
        }
    }

    // 商品を削除する
    public void Delete(int productId)
    {
        lock (storeLock)
        {
            // 条件に合う商品をすべて取り除く。
            // すでに削除済みなら何も起きないだけで、エラーにはならない
            products.RemoveAll(product => product.Id == productId);
        }
    }

    // 同じ内容の商品をもう1つ作る。
    //
    // コピーを渡す理由：
    // JS のオブジェクトと同じく、C# のクラスも「同じ実物」が共有される。
    // 実物を編集画面に渡すと、保存ボタンを押す前の入力中の値まで
    // 保管中のデータに反映されてしまうため。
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
