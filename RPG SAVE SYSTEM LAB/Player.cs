using System;
using System.Collections.Generic;
using System.Text.Json;

namespace RPG_SAVE_SYSTEM_LAB
{
    public class Player : IGameCharacter, ISaveable
    {
        private string _name;
        private int _level;
        private int _health;
        private readonly List<Item> _inventory = new();

        public string Name => _name;
        public int Level => _level;
        public int Health => _health;

        public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();

        public Player(string name, int level = 1, int health = 100)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.", nameof(name));
            _name = name;
            _level = Math.Max(1, level);
            _health = Math.Max(0, health);
        }

        public void AddItem(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            // If item with same name exists, increase quantity
            var existing = _inventory.Find(i => string.Equals(i.Name, item.Name, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                existing.AddQuantity(item.Quantity);
            }
            else
            {
                _inventory.Add(new Item(item.Name, item.Quantity));
            }
        }

        public void TakeDamage(int amount)
        {
            if (amount < 0) throw new ArgumentException("Damage amount cannot be negative.", nameof(amount));
            _health -= amount;
            if (_health < 0) _health = 0;
        }

        public void LevelUp()
        {
            _level++;
            _health += 10;
        }

        public string ToJson()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(this, options);
        }
    }
}


        
    
  
