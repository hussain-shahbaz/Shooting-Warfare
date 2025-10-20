using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WindowsFormsApp1.ENUMs.Enums;

namespace WindowsFormsApp1.GameEntities.WeaponEntity
{
    internal interface IWeapon
    {
        void Attack();
        void Reload();
    }
}
