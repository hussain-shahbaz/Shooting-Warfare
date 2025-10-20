using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WindowsFormsApp1.ENUMs.Enums;

namespace WindowsFormsApp1.GameEntities.WeaponEntity
{
    public class Knife : Weapon
    {
        public Knife(int Range, int Damage, WeaponType wp) : base(Range, Damage, wp)
        {
        }
        public override void Attack()
        {
            // Implement knife-specific attack logic here
            Console.WriteLine($"Stabbing with {weaponType} for {Damage} damage at range {Range}");
        }
        public void Sharpen()
        {
            // Implement sharpening logic here
            Console.WriteLine($"Sharpening {weaponType}");
        }
    }
}
