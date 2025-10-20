using System;
using System.Media;
using System.Windows.Forms;

public static class Utility
{
    public static void PlaySound(string path)
    {
        try
        {
            using (SoundPlayer player = new SoundPlayer(path))
            {
                player.Play();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error playing sound: " + ex.Message);
        }
    }
}