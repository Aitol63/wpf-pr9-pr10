using System.Windows;
using BuilderPC.Models;

namespace BuilderPC
{
    public partial class App : Application
    {
        // Текущая сборка: комплектующие, которые выбрал пользователь
        public static List<Basepart> Build = new List<Basepart>();
    }
}
