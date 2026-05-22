
using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {
        // Инициализируем персонажа
        Character pers = new Character();

        // Массив строк с параметрами для создания предметов
        string[] itemsDescriptions = new string[] { "Щит 4", "Сабля 3", "Посох 4" };

        // Вызываем метод Secret
        Secret(pers, itemsDescriptions);
    }

    public static void Secret(Character pers, string[] itemsDescriptions)
    {
        // Создаём массив экземпляров класса Item
        Item[] items = new Item[itemsDescriptions.Length];

        for (int i = 0; i < itemsDescriptions.Length; i++)
        {
            // Разделяем строку на части по запятой
            string[] parts = itemsDescriptions[i].Split(' ');

            string name = parts[0];
            int weight = int.Parse(parts[1]);

            // Используем конструктор с двумя параметрами (по условию задачи)
            items[i] = new Item(name, weight);
        }

        // Инициализируем экземпляр класса Equipment
        Equipment equipment = new Equipment(items);

        // Получаем общий вес снаряжения
        int totalWeight = equipment.GetWeightOfEquipment();
        // Проверяем условие: если вес <= 20, присваиваем снаряжение персонажу
        if (totalWeight <= 20)
        {
            Console.WriteLine("Персонаж забрал снаряжение");
            pers.Equipment = equipment;
        }
        else
        {
            Console.WriteLine("Слишком тяжёлое снаряжение");
        }

    }


    public class Character
    {
        public Equipment equipment;

        public string Name { get; set; }
        public Equipment Equipment { get; set; } // Поле для хранения снаряжения

        public Character(string name)
        {
            Name = name;
            Equipment = null; // Изначально снаряжения нет
        }

        public Character()
        {
        }
    }
    public class Equipment
    {
        public Item[] items;

        public Equipment(Item[] items)
        {
            this.items = items;
        }

        // Метод для получения общего веса снаряжения
        public int GetWeightOfEquipment()
        {
            int totalWeight = 0;
            foreach (var item in items)
            {
                totalWeight += item.Weight;
            }
            return totalWeight;
        }

        // Дополнительный метод для доступа к предметам (если понадобится)
        public Item[] GetItems()
        {
            return items;
        }
    }
    public class Item
    {
        public string Name { get; set; }
        public int Weight { get; set; }
        public string SpecialAbility { get; set; }

        // Конструктор с двумя параметрами
        public Item(string name, int weight)
        {
            Name = name;
            Weight = weight;
            SpecialAbility = "";
        }

        // Конструктор с тремя параметрами
        public Item(string name, int weight, string SpecialAbility)
        {
            Name = name;
            Weight = weight;
            SpecialAbility = SpecialAbility;
        }
    }
}







