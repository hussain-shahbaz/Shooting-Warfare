using System.Drawing;
using System.Windows.Forms;
using static WindowsFormsApp1.ENUMs.Enums;
using WindowsFormsApp1.ENUMs;
using WindowsFormsApp1.GameEntities.WeaponEntity;

namespace GameProject.Entities
{
    public abstract class CharacterBase
    {
        public int Health { get; set; }
        public PictureBox CharacterImage { get; set; }
        public Direction Direction { get; set; }
        public Weapon Weapon { get; set; }

        protected CharacterBase(int health, int x, int y, Direction direction, Weapon weapon)
        {
            Health = health;
            Direction = direction;
            Weapon = weapon;

            CharacterImage = new PictureBox
            {
                Size = new Size(60, 60),
                Location = new Point(x, y),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.StretchImage
            };
        }

        public virtual void MoveCharacter(Direction direction)
        {
            int speed = 5;
            Direction = direction;

            Point location = CharacterImage.Location;

            switch (direction)
            {
                case Direction.Up: location.Y -= speed; break;
                case Direction.Down: location.Y += speed; break;
                case Direction.Left: location.X -= speed; break;
                case Direction.Right: location.X += speed; break;
            }

            CharacterImage.Location = location;
        }

        public abstract void Attack();
    }
}
