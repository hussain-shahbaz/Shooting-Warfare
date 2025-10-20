using static WindowsFormsApp1.ENUMs.Enums;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1.ENUMs;

public class Bullet
{
    public PictureBox BulletBox { get; private set; }
    private int speed = 20;
    public Direction Direction { get; private set; }

    public Bullet(int x, int y, Direction direction)
    {
        Direction = direction;
        BulletBox = new PictureBox
        {
            Size = new Size(10, 10),
            Location = new Point(x, y),
            SizeMode = PictureBoxSizeMode.StretchImage
        };
        BulletBox.Image = Image.FromFile("C:\\Users\\User\\Documents\\STUDY\\OOP\\GameFP\\WindowsFormsApp1\\Images\\Bullet\\Bullet.png");
        BulletBox.BackColor = Color.Transparent;
    }

    public void Move()
    {
        Point pos = BulletBox.Location;
        switch (Direction)
        {
            case Direction.Up: pos.Y -= speed; break;
            case Direction.Down: pos.Y += speed; break;
            case Direction.Left: pos.X -= speed; break;
            case Direction.Right: pos.X += speed; break;
        }
        BulletBox.Location = pos;
    }

    public bool IsOffScreen(Size screenSize)
    {
        return BulletBox.Location.X < 0 || BulletBox.Location.X > screenSize.Width ||
               BulletBox.Location.Y < 0 || BulletBox.Location.Y > screenSize.Height;
    }
}
