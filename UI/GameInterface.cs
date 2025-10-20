using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.GameEntities.Characters.CharacterEntity;
using static WindowsFormsApp1.ENUMs.Enums;
using WindowsFormsApp1.GameEntities.WeaponEntity;
using WindowsFormsApp1.ENUMs;
using System.Linq;
using WindowsFormsApp1.GlobalVariables;
using WindowsFormsApp1.UI;

namespace WindowsFormsApp1
{
    public partial class GameInterface : Form
    {
        private Character ch;
        private Timer gameTimer;
        private HashSet<Keys> keysPressed;
        private List<Bullet> bullets = new List<Bullet>();
        private List<Enemy> enemies = new List<Enemy>();
        private Random random = new Random();
        private int enemySpawnCount = 2;
        private int enemyKills = 0;
        private bool isGameOver = false;
        private int bulletCount = 25;
        public static GameInterface Instance { get; set; }

        public GameInterface()
        {
            InitializeComponent();
            keysPressed = new HashSet<Keys>();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GVariables.formWidth = this.ClientSize.Width;
            GVariables.formHeight = this.ClientSize.Height;


            Weapon weapon = new Weapon(WeaponType.AssaultRifle);
            ch = new Character(100, 100, 100, Direction.Right, weapon);
            this.Controls.Add(ch.CharacterImage);
            this.KeyPreview = true;
            this.KeyDown += GameInterface_KeyDown;
            this.KeyUp += GameInterface_KeyUp;

            PlayerHealth_BR.Value = ch.Health;
            PlayerAmmo_BR.Value = 4 * bulletCount;
            playerHealth_lbl.Text = "Health: " + ch.Health;
            playerAmmo_lbl.Text = "Ammo: " + bulletCount;

            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
             
            for (int i = 0; i < enemySpawnCount; i++)
            {
                SpawnEnemy();
            }
        }
        private void SpawnEnemy()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;  

            int x = random.Next(0, formWidth - 100);   
            int y = random.Next(0, formHeight - 100);

            Direction randomDirection = (Direction)random.Next(0, 4);
            Weapon enemyWeapon = new Weapon(WeaponType.AssaultRifle);

            Enemy enemy = new Enemy(x, y, 100, randomDirection, enemyWeapon, this, ch);
            this.Controls.Add(enemy.HealthBar);
            enemy.HealthBar.BringToFront();
            enemies.Add(enemy);
        }
        private void YouWin()
        {
            MessageBox.Show("You win!");
            this.Close();
            Application.Exit();
        }
        private void enemyBullets()
        {
            foreach (Enemy enemy in enemies)
            {

                enemy.UpdateHealthBarPosition();
                enemy.UpdateHealth();
                for (int i = enemy.Bullets.Count - 1; i >= 0; i--)
                {
                    Bullet bullet = enemy.Bullets[i];
                    bullet.Move();

                    if (bullet.IsOffScreen(this.ClientSize))
                    {
                        this.Controls.Remove(bullet.BulletBox);
                        enemy.Bullets.RemoveAt(i);
                    }

                    if (bullet.BulletBox.Bounds.IntersectsWith(ch.CharacterImage.Bounds))
                    {
                        ch.Health -= 10;
                        playerHealth_lbl.Text = "Health: " + ch.Health;
                        if (ch.Health < 0)
                        {
                            Utility.PlaySound("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Sound\\Fail Trumpet (Sound FX).wav");
                            ch.Health = 0;
                            isGameOver = true;
                            MessageBox.Show("Game Over");
                            this.Close();
                            break;
                        }
                        PlayerHealth_BR.Value = ch.Health;

                        this.Controls.Remove(bullet.BulletBox);
                        enemy.Bullets.RemoveAt(i);
                    }
                }
            }
        }
        private void KnifeAttack()
        {
            int knifeRange = 30;

            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                double distance = Math.Sqrt(
                    Math.Pow(ch.CharacterImage.Left - enemy.CharacterImage.Left, 2) +
                    Math.Pow(ch.CharacterImage.Top - enemy.CharacterImage.Top, 2)
                );

                if (distance <= knifeRange)
                {
                    enemy.Health -= 20; // knife damage
                    enemy.UpdateHealthBarPosition();
                    enemy.UpdateHealth();
                    if (enemy.Health <= 0)
                    {
                        enemyKills++;
                        Kill_lbl.Text = "Kills: " + enemyKills;
                        foreach (var eb in enemy.Bullets)
                            this.Controls.Remove(eb.BulletBox);

                        enemy.Bullets.Clear();
                        this.Controls.Remove(enemy.CharacterImage);
                        this.Controls.Remove(enemy.HealthBar);
                        enemies.Remove(enemy);
                        break;
                    }

                }
            }
        }
        private void playerBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                PlayerAmmo_BR.Value = 4 * bulletCount;
                playerAmmo_lbl.Text = "Ammo: " + bulletCount;
                Bullet b = bullets[i];
                b.Move();

                if (b.IsOffScreen(this.ClientSize))
                {
                    this.Controls.Remove(b.BulletBox);
                    bullets.RemoveAt(i);
                    continue;
                }
                foreach (Enemy enemy in enemies.ToList())
                {
                    if (b.BulletBox.Bounds.IntersectsWith(enemy.CharacterImage.Bounds))
                    {
                        enemy.Health -= 10;
                        if (enemy.Health <= 0)
                        {
                            enemyKills++;
                            Kill_lbl.Text = "Kills: " + enemyKills;
                            foreach (var eb in enemy.Bullets)
                                this.Controls.Remove(eb.BulletBox);

                            enemy.Bullets.Clear();
                            this.Controls.Remove(enemy.CharacterImage);
                            this.Controls.Remove(enemy.HealthBar);
                            enemies.Remove(enemy);
                            break;
                        }

                        this.Controls.Remove(b.BulletBox);
                        bullets.RemoveAt(i);
                        break;
                    }
                }
            }
        }
        private void GameLoop(object sender, EventArgs e)
        {
            if (isGameOver) return;
            if (keysPressed.Contains(Keys.W)) ch.MoveCharacter(Direction.Up);
            if (keysPressed.Contains(Keys.S)) ch.MoveCharacter(Direction.Down);
            if (keysPressed.Contains(Keys.A)) ch.MoveCharacter(Direction.Left);
            if (keysPressed.Contains(Keys.D)) ch.MoveCharacter(Direction.Right);

            if (enemyKills == enemySpawnCount)
            {
                isGameOver = true;
                YouWin();
            }
            playerBullets();
            enemyBullets();
            
        }

        private void GameInterface_KeyDown(object sender, KeyEventArgs e)
        {
            keysPressed.Add(e.KeyCode);

            if (e.KeyCode == Keys.Tab)
            {
                ch.ToggleWeapon();
            }
            if (e.KeyCode == Keys.Space)
            {
                if (bulletCount == 0) return;
                if(ch.GetWeaponType() == WeaponType.Knife)
                {

                    KnifeAttack();
                }
                else
                {
                    FireBullet();
                }
            }
            if (e.KeyCode == Keys.R)
            {
                Utility.PlaySound("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Sound\\gun-load-88938.wav");
                playerAmmo_lbl.Text = "Ammo: " + bulletCount;
                bulletCount = 25;
                PlayerAmmo_BR.Value = bulletCount * 4;
            }
            if(e.KeyCode == Keys.Escape)
            {
                PauseGame();
            }
        }
        private void PauseGame()
        {
            gameTimer.Stop(); // Stop the game
            foreach(Enemy e in enemies)
            {
                e.stopTimer();
            }       

            Pause pauseForm = new Pause(); // Custom pause form
            pauseForm.ShowDialog(); // Show it modally

            foreach (Enemy e in enemies)
            {
                e.startTimer();
            }
            gameTimer.Start(); // Resume the game
        }
        private void FireBullet()
        {
            Utility.PlaySound("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Sound\\Gunshot Sound Effect.wav");
            int startX = ch.CharacterImage.Location.X + ch.CharacterImage.Width / 2 - 5;
            int startY = ch.CharacterImage.Location.Y + ch.CharacterImage.Height / 2 - 9;

            Bullet newBullet = new Bullet(startX, startY, ch.Direction);
            bulletCount--;
            bullets.Add(newBullet);
            this.Controls.Add(newBullet.BulletBox);
            newBullet.BulletBox.BringToFront();
        }

        private void GameInterface_KeyUp(object sender, KeyEventArgs e)
        {
            keysPressed.Remove(e.KeyCode);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Kill_lbl_Click(object sender, EventArgs e)
        {

        }
    }
}
