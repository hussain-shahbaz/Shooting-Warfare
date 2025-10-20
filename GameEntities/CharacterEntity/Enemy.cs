using static WindowsFormsApp1.ENUMs.Enums;
using System.Drawing;
using System.Windows.Forms;
using System;
using WindowsFormsApp1.GameEntities.Characters.CharacterEntity;
using WindowsFormsApp1.GameEntities.WeaponEntity;
using System.Collections.Generic;
using WindowsFormsApp1.GlobalVariables;

public class Enemy : Character
{
    private Timer movementTimer;
    private Control gameForm;
    private Character target;
    private Timer shootTimer;
    public List<Bullet> Bullets = new List<Bullet>();
    public ProgressBar HealthBar { get; private set; }
    public Enemy(int x, int y, int health, Direction direction, Weapon gun, Control form, Character player)
        : base(x, y, health, direction, gun)
    {
        this.gameForm = form;
        this.target = player;

        this.CharacterImage.Image = Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\2\\Attack1\\2_terrorist_2_Attack1_000.png"); // enemy image
        this.CharacterImage.BackColor = Color.Transparent;

        gameForm.Controls.Add(this.CharacterImage);

        HealthBar = new ProgressBar
        {
            Maximum = Health,
            Value = Health,
            Size = new Size(80, 10),
            Location = new Point(x + 10, y - 15),
            ForeColor = Color.Red,
            BackColor = Color.Gray
        };
        movementTimer = new Timer();
        movementTimer.Interval = 500;
        movementTimer.Tick += MoveCharacter;
        movementTimer.Start();

        shootTimer = new Timer();
        shootTimer.Interval = 2000;
        shootTimer.Tick += ShootAtPlayer;
        shootTimer.Start();
    }
    public void UpdateHealth()
    {

        if (Health < 0) Health = 0; 
        HealthBar.Value = Health;
    }
    public void startTimer()
    {
        shootTimer.Start();
        movementTimer.Start();
    }
    public void stopTimer()
    {
        shootTimer.Stop();
        movementTimer.Stop();
    }
    public void UpdateHealthBarPosition()
    {
        HealthBar.Location = new Point(CharacterImage.Left + 10, CharacterImage.Top - 15);  
    }
    public override void MoveCharacter(Direction direction)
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


        if (Gun.weaponType == WeaponType.AssaultRifle)
        {
            if (this.Direction == Direction.Right)
            {
                this.CharacterImage.Image = Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\2\\Attack1\\2_terrorist_2_Attack1_000.png");
            }
            else
            {
                this.CharacterImage.Image = RotateImage180Degrees(Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Terrorist\\2\\Attack1\\2_terrorist_2_Attack1_000.png"));
            }
        }

        this.CharacterImage.Location = new Point(pX, pY);
    }
    private void MoveCharacter(object sender, EventArgs e)
    {
        int dx = target.pX - this.pX;
        int dy = target.pY - this.pY;

        Direction moveDir;

        if (Math.Abs(dx) > Math.Abs(dy))
        {
            if (dx > 0)
            {
                moveDir = Direction.Right;
            }
            else
            moveDir = Direction.Left;
        }
        else
        {
            moveDir = dy > 0 ? Direction.Down : Direction.Up;
        }

        this.MoveCharacter(moveDir);
    }

    private void ShootAtPlayer(object sender, EventArgs e)
    {
        int dx = target.CharacterImage.Left - this.CharacterImage.Left;
        int dy = target.CharacterImage.Top - this.CharacterImage.Top;

        Direction direction;    
        if (Math.Abs(dx) > Math.Abs(dy))
            direction = dx > 0 ? Direction.Right : Direction.Left;
        else
            direction = dy > 0 ? Direction.Down : Direction.Up;

        Bullet bullet = new Bullet(
            this.CharacterImage.Left + this.CharacterImage.Width / 2,
            this.CharacterImage.Top + this.CharacterImage.Height / 2,
            direction);

        Bullets.Add(bullet);
        gameForm.Controls.Add(bullet.BulletBox);
        bullet.BulletBox.BringToFront();
    }
}
