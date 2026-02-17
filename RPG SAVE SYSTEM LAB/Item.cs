using System;
using System.Collections.Generic;
using System.Text;

namespace RPG_SAVE_SYSTEM_LAB;
public class item
{
    private string name { get; set; }
    private int quatitative { get; set; }
    //public string name { get; set; }

    //public int quatity { get; set; }
    public bool SetName(string name)
    {

        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Name cannot be null or empty.");
            }
            ;
        }
    }
    public bool SetQuatitative(int quatitative)
    {
        if (quatitative <= 0)
        {
            throw new ArgumentException("Quatitative cannot be null or empty.");
        }
        return true;
    }
}