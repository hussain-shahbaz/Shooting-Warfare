using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp1.ENUMs.Enums;

namespace WindowsFormsApp1.GameEntities.WeaponEntity
{
    public class Gun : Weapon
    {
        public int MagazineSize { get; set; }
        public int Ammo { get; set; }
        public Gun(int Range, int Damage, WeaponType wp) : base(Range, Damage, wp)
        {
        }
    }
}
