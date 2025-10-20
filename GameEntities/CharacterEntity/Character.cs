using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.GameEntities.CharacterEntity;
using WindowsFormsApp1.GameEntities.WeaponEntity;
using WindowsFormsApp1.GlobalVariables;
using static WindowsFormsApp1.ENUMs.Enums;

namespace WindowsFormsApp1.GameEntities.Characters.CharacterEntity
{
    public class Character : ICharacter
    {
        public PictureBox CharacterImage { get; set; }
        public int pX, pY, Health;
        public Direction Direction { get; set; }
        public Weapon Gun { get; set; }

        public Character( int pX, int pY, int health, Direction direction, Weapon gun)
        {
            this.pX = pX;
            this.pY = pY;
            this.Health = health;
            this.Direction = direction;
            this.Gun = gun;
            this.CharacterImage = new PictureBox();
            this.CharacterImage.Size = new Size(100, 100); // or whatever size you want
            this.CharacterImage.SizeMode = PictureBoxSizeMode.Zoom;
            this.CharacterImage.Image = Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\1\\walk\\1_terrorist_1_Walk_000.png");
            this.CharacterImage.BackColor = Color.Transparent;
            this.CharacterImage.Location = new Point(pX, pY);

        }
        public virtual void MoveCharacter(Direction direction)
        {
            const int speed = 15;
            int characterWidth = CharacterImage.Width;
            int characterHeight = CharacterImage.Height;

            if (direction == Direction.Left && pX - speed < 0) return;
            if (direction == Direction.Right && pX + speed + characterWidth > GVariables.formWidth) return;
            if (direction == Direction.Up && pY - speed < 0) return;
            if (direction == Direction.Down && pY + speed + characterHeight > GVariables.formHeight) return;

            switch (direction)
            {
                case Direction.Left:
                    this.pX -= speed;
                    break;
                case Direction.Right:
                    this.pX += speed;
                    break;
                case Direction.Up:
                    this.pY -= speed;
                    break;
                case Direction.Down:
                    this.pY += speed;
                    break;

            }
            this.Direction = direction;

            // Load appropriate image based on direction and weapon

            if (Gun.weaponType == WeaponType.AssaultRifle)
            {
                if (this.Direction == Direction.Right)
                {
                    this.CharacterImage.Image = Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\1\\Attack1\\1_terrorist_1_Attack1_000.png");
                }
                else
                {
                    this.CharacterImage.Image = RotateImage180Degrees(Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\1\\Attack1\\1_terrorist_1_Attack1_000.png"));
                }
            }
            else
            {
                if (this.Direction == Direction.Right)
                {
                    this.CharacterImage.Image = Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\1\\Attack3\\1_terrorist_1_Attack3_000.png");
                }
                else
                {
                    this.CharacterImage.Image = RotateImage180Degrees(Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\1\\Attack3\\1_terrorist_1_Attack3_000.png"));
                }
            }

            this.CharacterImage.Location = new Point(pX, pY);
        }
        public void Attack(Direction direction, WeaponType gun)
        {
            throw new NotImplementedException();
        }

        public int GetHealth()
        {
            throw new NotImplementedException();
        }
        public void ToggleWeapon()
        {
            if (this.Gun.weaponType == WeaponType.AssaultRifle)
                this.Gun.weaponType = WeaponType.Knife;
            else
                this.Gun.weaponType = WeaponType.AssaultRifle;
        }
        public WeaponType GetWeaponType()
        {
            return this.Gun.weaponType;
        }

        
        protected Image RotateImage180Degrees(Image originalImage)
        {
            Bitmap flippedImage = new Bitmap(originalImage.Width, originalImage.Height);
            using (Graphics g = Graphics.FromImage(flippedImage))
            {
                // Flip horizontally by scaling X by -1 and moving image to the right
                g.TranslateTransform(originalImage.Width, 0);
                g.ScaleTransform(-1, 1);

                g.DrawImage(originalImage, 0, 0);
            }
            return flippedImage;
        }
    }

}


