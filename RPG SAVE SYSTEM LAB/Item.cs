using System;

namespace RPG_SAVE_SYSTEM_LAB;
public class Item
{
    private string _name;
    private int _quantity;

    public string Name
    {
        get => _name;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be null or empty.");
            _name = value;
        }
    }

    public int Quantity
    {
        get => _quantity;
        private set
        {
            if (value < 0)
                throw new ArgumentException("Quantity cannot be negative.");
            _quantity = value;
        }
    }

    public Item(string name, int quantity)
    {
        Name = name;
        Quantity = quantity;
    }

    public void AddQuantity(int amount)
    {
        if (amount < 0) throw new ArgumentException("Amount to add cannot be negative.");
        Quantity += amount;
    }

    public override string ToString() => $"{Name} x{Quantity}";
}
