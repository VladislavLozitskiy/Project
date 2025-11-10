using UnityEngine;
using System.Collections.Generic;

// Обычный класс для хранения данных предмета (НЕ MonoBehaviour)
public class Item
{
    // Приватные поля - инкапсуляция
    private string _name;
    private float _weight;
    private float _price;

    // Конструктор класса
    public Item(string name, float weight, float price)
    {
        _name = name;
        _weight = weight;
        _price = price;
    }

    // Методы доступа к приватным полям - инкапсуляция
    public string GetName() { return _name; }
    public float GetWeight() { return _weight; }
    public float GetPrice() { return _price; }

    // Метод возвращает строку с информацией о предмете
    public string GetInfo() { return _name + " " + _weight + "кг " + _price + "монет"; }

    // Метод увеличивает цену на указанный процент
    public void IncreasePrice(float percent) { _price += _price * (percent / 100f); }
}

// MonoBehaviour класс для управления инвентарем
public class InventorySystem : MonoBehaviour
{
    // Приватное поле для хранения списка предметов
    private List<Item> _items = new List<Item>();

    // Добавляет предмет в инвентарь
    public void AddItem(Item item)
    {
        _items.Add(item);
        Debug.Log("Добавлен: " + item.GetInfo()); // Вывод результата
    }

    // Удаляет предмет по названию
    public void RemoveItem(string name)
    {
        // Цикл for для поиска предмета по имени
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].GetName() == name)
            {
                Debug.Log("Удален: " + _items[i].GetInfo()); // Вывод результата
                _items.RemoveAt(i);
                return; // Выход после удаления
            }
        }
    }

    // Показывает все предметы в инвентаре
    public void ShowInventory()
    {
        // Цикл foreach для перебора всех предметов
        foreach (Item item in _items)
            Debug.Log(item.GetInfo()); // Вывод информации о каждом предмете
    }

    // Рассчитывает и выводит общий вес
    public void GetTotalWeight()
    {
        float total = 0;
        // Цикл foreach для суммирования веса
        foreach (Item item in _items)
            total += item.GetWeight();
        Debug.Log("Общий вес: " + total); // Вывод результата
    }

    // Рассчитывает и выводит общую стоимость
    public void GetTotalValue()
    {
        float total = 0;
        // Цикл foreach для суммирования стоимости
        foreach (Item item in _items)
            total += item.GetPrice();
        Debug.Log("Общая стоимость: " + total); // Вывод результата
    }

    // Находит самый дорогой предмет
    public void FindMostExpensive()
    {
        if (_items.Count == 0) return; // Проверка на пустой список

        Item most = _items[0];
        // Цикл for для поиска максимальной цены
        for (int i = 1; i < _items.Count; i++)
        {
            if (_items[i].GetPrice() > most.GetPrice())
                most = _items[i]; // Обновляем самый дорогой предмет
        }
        Debug.Log("Самый дорогой: " + most.GetInfo()); // Вывод результата
    }

    // Находит предмет по имени
    public void FindByName(string name)
    {
        // Цикл foreach для поиска по имени
        foreach (Item item in _items)
        {
            if (item.GetName() == name)
            {
                Debug.Log("Найден: " + item.GetInfo()); // Вывод результата
                return; // Выход после нахождения
            }
        }
    }

    // Метод Start для демонстрации работы системы
    void Start()
    {
        // Создание тестовых предметов через конструктор
        AddItem(new Item("Меч", 2.5f, 150f));
        AddItem(new Item("Щит", 5f, 200f));
        AddItem(new Item("Зелье", 0.3f, 50f));

        // Демонстрация работы всех методов
        ShowInventory();        // Показать инвентарь
        GetTotalWeight();       // Посчитать общий вес
        GetTotalValue();        // Посчитать общую стоимость
        FindMostExpensive();    // Найти самый дорогой предмет
        FindByName("Меч");      // Найти предмет по имени
        RemoveItem("Зелье");    // Удалить предмет
        ShowInventory();        // Показать обновленный инвентарь
    }
}