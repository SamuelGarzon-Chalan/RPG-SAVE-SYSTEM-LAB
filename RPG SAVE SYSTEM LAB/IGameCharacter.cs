using System;
using System.Collections.Generic;
using System.Text;

namespace RPG_SAVE_SYSTEM_LAB;
public interface IGameCharacter
{
    void TakeDamage(int amount);
    void LevelUp();
}