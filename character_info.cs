using System;


namespace project
{


  class CharacterInfo
  {
    private int? mana { get; set; }
    public int? Mana
    {
      get
      {
        return mana;
      }
      set
      {
        if (value >= 1)
          mana = value;
        else
          mana = 0;

      }
    }
  }
}
