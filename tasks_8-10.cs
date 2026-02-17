using System;
using System.Collections.Generic;
// задания с 8го по 19?
namespace project
{
  enum Type { Hero, Villian, NPC }
  class CardCharacter : CharacterInfo
  {
    // базовые параметры карточки
    private string? name;
    private string? role;
    private int? health;
    public Type Type { get; set; }
    // вывод переменных вне класса, через аксессор
    public string? Name
    {
      get
      {
        return name;
      }
      private set { }
    }
    public string? Role
    {
      get
      {
        return role;
      }
      private set { }
    }
    public int? Health
    {
      get
      {
        return health;
      }
      private set { }
    }



    // public int Mana { get; set; }

    // ============================

    public CardCharacter(string? name, string? role, int? health, int? mana, Type type)
    {
      DataVerfication(name, role, health);
      this.name = name;
      this.role = role;
      this.health = health;
      Type = type;
      Mana = mana;
    }



    public CardCharacter(string name, string role, int health, Type type)
    {
      DataVerfication(name, role, health);
      this.name = name;
      this.role = role;
      this.health = health;
      Type = type;

    }
    // ==========================
    public CardCharacter()
    {
      // CreateCard card = new CreateCard("", "", 100, 100)
    }

    // метод проверки карточки на наличие ошибок
    private static void DataVerfication(string? name, string? role, int? health)
    {
      // сами ошибки которым прописываю свой месендж
      // можно попробоваать case
      if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Введите корректное имя");
      if (string.IsNullOrWhiteSpace(role)) throw new ArgumentException("Введите корректнную роль");
      if (health == null || health <= 0) throw new ArgumentException("Введите корректное количество здоровья");

    }

    // метод проверки на о
  }

}