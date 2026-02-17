using System;
using System.Collections.Generic;
using System.IO;

namespace project
{
  class Program : CardCharacter
  {
    static void Main()
    {
      // CardCharacter card = new CardCharacter("Барабашка", "Варвар", 1000, Type.Hero);
      // System.Console.WriteLine($"Имя: {card.Name}, Роль: {card.Role}, Здоровье: {card.Health}");
      List<CardCharacter> characters = new List<CardCharacter>();
      try
      {
        characters.Add(new CardCharacter("Барабашка", "Варвар", 1000, Type.Hero));
        characters.Add(new CardCharacter("Варвара", "Монашка", 10, Type.NPC));
        characters.Add(new CardCharacter("Генадий", "Чернокнижник", 666, 444, Type.Villian));

      }
      catch (ArgumentException mes)
      {
        System.Console.WriteLine("Ой, кажется возникла ошибка: {0}", mes.Message);
        return;
      }

      foreach (CardCharacter el in characters)
      {
        // string IHistoryChar = SetValueCharacterHistory(el.Name);
        if (el.Mana > 0)
          System.Console.WriteLine($"Имя: {el.Name}, Роль: {el.Role}, Здоровье: {el.Health}, Мана: {el.Mana}");
        else
          System.Console.WriteLine($"Имя: {el.Name}, Роль: {el.Role}, Здоровье: {el.Health}");
        IHistoryCharacter.SetValueCharacterHistory(el.Name, el.Type);
      }
      // SaveCharactersToFile(characters);
    }
    // private static void SaveCharactersToFile(List<CardCharacter> characters)
    // {
    //   // Определяем путь к файлу
    //   string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Characters.txt");

    //   // Открываем файл для записи (создаётся, если не существует)
    //   using StreamWriter writer = new StreamWriter(filePath);

    //   // Перебираем персонажей и записываем их данные
    //   foreach (var character in characters)
    //   {
    //     writer.WriteLine($"Имя: {character.Name}, Роль: {character.Role}, Здоровье: {character.Health}, Мана: {character.Mana}, Тип: {character.Type}");
    //     // writer.WriteLine($"Имя: {character.Name}, Роль: {character.Role}, Здоровье: {character.Health}, Мана: {character.Mana}, Тип: {character.Type}, История: {character.History}");
    //   }
    //   Console.WriteLine("Данные сохранены в файл Characters.txt");
    // }


  }

}