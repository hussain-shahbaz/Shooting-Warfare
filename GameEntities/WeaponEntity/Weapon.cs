using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static WindowsFormsApp1.ENUMs.Enums;

namespace WindowsFormsApp1.GameEntities.WeaponEntity
{
    public class Weapon : IWeapon
    {
        public int Range { get; set; }
        public int Damage { get; set; }
        public WeaponType weaponType { get; set; }
        public Weapon(int Range, int Damage, WeaponType wp)
        {
            this.Range = Range;
            this.Damage = Damage;
            this.weaponType = wp;
        }
        public Weapon(WeaponType wp)
        {
            weaponType = wp;
            if(weaponType == WeaponType.Knife)
            {
                Range = 1;
                Damage = 10;
            }
            else if (weaponType == WeaponType.AssaultRifle)
            {
                Range = 100;
                Damage = 30;
            }
        }
        public virtual void Attack()
        {
            throw new NotImplementedException();
        }

        public void Reload()
        {
            throw new NotImplementedException();
        }
    }
}
