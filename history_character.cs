using System;

namespace project
{
  interface IHistoryCharacter
  {
    public static void SetValueCharacterHistory(string? nameCharacter, Type type)
    {
      // switch case 
      // задание ___
      switch (type)
      {
        case Type.Hero:
        case Type.NPC:
          System.Console.WriteLine("Предыстория персонажа по имени {0}, гласит: ", nameCharacter);
          string? setValue = Console.ReadLine();
          System.Console.WriteLine("{0}", setValue);
          break;
        case Type.Villian:
          break;
      }



      // if (type == Type.Hero || type == Type.NPC)
      // {

      //   System.Console.WriteLine("ура ура");
      //   // работа со строками задание __

      //   string? setValue = Console.ReadLine().Trim();
      //   System.Console.WriteLine("Предыстория персонажа по имени {0}, гласит: {1}", nameCharacter, setValue);
      //   // return setValue;
      //   // SetValueCharacterHistory(name);
      // }
      // else if (type == Type.Villian)
      // {
      //   System.Console.WriteLine("нет предыстории");
      // }

    }


  }
}