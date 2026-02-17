using System;
using System.Collections.Generic;
using System.Text;

namespace RPG_SAVE_SYSTEM_LAB
{
    public class Player : IGameCharacter, ISaveable
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int Health { get; set; }
        public int InventoryCapacity { get; set; }  
        public void AddItem()
        {
            if()
        }
        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health < 0) Health = 0;
        }
        public void LevelUp()
        {
            Level++;
            Health += 10; // Increase health 
        }
        public string ToJson()
        {
            return JasonSerializer.Serialize(this); /*$"{{\"Name\":\"{Name}\",\"Level\":{Level},\"Health\":{Health}}}";*/
        }

    }
}


        
    
  
