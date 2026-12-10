using Roguelike.Models;

namespace Roguelike.Logic
{
    // Создаёт случайный предмет для сундука
    public static class ItemFactory
    {
        public static Item CreateRandomItem()
        {
            int number = Dice.Next(1, 3);
            if (number == 1) return new HealthPotion();
            if (number == 2) return CreateRandomWeapon();
            return CreateRandomArmor();
        }

        public static Weapon CreateRandomWeapon()
        {
            int number = Dice.Next(1, 4);
            if (number == 1) return new Weapon("Кинжал", "/Images/dagger.png", 14);
            if (number == 2) return new Weapon("Лук", "/Images/bow.png", 16);
            if (number == 3) return new Weapon("Парные мечи", "/Images/sword.png", 20);
            return new Weapon("Топор", "/Images/axe.png", 25);
        }

        public static Armor CreateRandomArmor()
        {
            int number = Dice.Next(1, 3);
            if (number == 1) return new Armor("Кожаный жилет", "/Images/armor_leather.png", 4);
            if (number == 2) return new Armor("Кимоно мастера", "/Images/armor_chain.png", 7);
            return new Armor("Рыцарский щит", "/Images/armor_plate.png", 10);
        }
    }
}
