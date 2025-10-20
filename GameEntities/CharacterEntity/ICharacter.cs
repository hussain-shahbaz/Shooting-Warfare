using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WindowsFormsApp1.ENUMs.Enums;

namespace WindowsFormsApp1.GameEntities.CharacterEntity
{
    public interface ICharacter
    {
        void MoveCharacter(Direction direction);
        int GetHealth();
        void Attack(Direction direction, WeaponType gun);
        
    }
}
