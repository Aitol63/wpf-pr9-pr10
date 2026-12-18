using System.Windows;
using BeautySalon.Models;

namespace BeautySalon
{
    public partial class App : Application
    {
        public static User CurrentUser;
        public static MainWindow MainWin;

        public static bool AddToCart(int productId)
        {
            if (CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт");
                MainWin.Open(() => new LoginPage());
                return false;
            }

            using (var db = new BeautyContext())
            {
                var item = db.CartItems.FirstOrDefault(c => c.UserId == CurrentUser.Id && c.ProductId == productId);
                if (item == null)
                {
                    db.CartItems.Add(new CartItem { UserId = CurrentUser.Id, ProductId = productId, Count = 1 });
                }
                else
                {
                    item.Count++;
                }
                db.SaveChanges();
            }

            MessageBox.Show("Товар добавлен в корзину");
            return true;
        }
    }
}
