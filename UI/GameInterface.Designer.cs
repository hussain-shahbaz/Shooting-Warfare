namespace WindowsFormsApp1
{
    partial class GameInterface
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameInterface));
            this.PlayerIcon_PC = new System.Windows.Forms.PictureBox();
            this.PlayerHealth_BR = new System.Windows.Forms.ProgressBar();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.PlayerAmmo_BR = new System.Windows.Forms.ProgressBar();
            this.Kill_lbl = new System.Windows.Forms.Label();
            this.playerHealth_lbl = new System.Windows.Forms.Label();
            this.playerAmmo_lbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PlayerIcon_PC)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // PlayerIcon_PC
            // 
            this.PlayerIcon_PC.BackColor = System.Drawing.Color.Transparent;
            this.PlayerIcon_PC.BackgroundImage = global::WindowsFormsApp1.Properties.Resources._1_terrorist_1_Idle_007;
            this.PlayerIcon_PC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.PlayerIcon_PC.Image = ((System.Drawing.Image)(resources.GetObject("PlayerIcon_PC.Image")));
            this.PlayerIcon_PC.Location = new System.Drawing.Point(-62, 9);
            this.PlayerIcon_PC.Name = "PlayerIcon_PC";
            this.PlayerIcon_PC.Size = new System.Drawing.Size(225, 162);
            this.PlayerIcon_PC.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PlayerIcon_PC.TabIndex = 0;
            this.PlayerIcon_PC.TabStop = false;
            // 
            // PlayerHealth_BR
            // 
            this.PlayerHealth_BR.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.PlayerHealth_BR.Location = new System.Drawing.Point(124, 32);
            this.PlayerHealth_BR.Name = "PlayerHealth_BR";
            this.PlayerHealth_BR.Size = new System.Drawing.Size(222, 28);
            this.PlayerHealth_BR.TabIndex = 1;
            this.PlayerHealth_BR.Value = 100;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // PlayerAmmo_BR
            // 
            this.PlayerAmmo_BR.Location = new System.Drawing.Point(124, 84);
            this.PlayerAmmo_BR.Name = "PlayerAmmo_BR";
            this.PlayerAmmo_BR.Size = new System.Drawing.Size(151, 27);
            this.PlayerAmmo_BR.TabIndex = 2;
            this.PlayerAmmo_BR.Value = 100;
            // 
            // Kill_lbl
            // 
            this.Kill_lbl.AutoSize = true;
            this.Kill_lbl.BackColor = System.Drawing.Color.Transparent;
            this.Kill_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Kill_lbl.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Kill_lbl.Location = new System.Drawing.Point(1136, 32);
            this.Kill_lbl.Name = "Kill_lbl";
            this.Kill_lbl.Size = new System.Drawing.Size(100, 37);
            this.Kill_lbl.TabIndex = 3;
            this.Kill_lbl.Text = "Kills: ";
            // 
            // playerHealth_lbl
            // 
            this.playerHealth_lbl.AutoSize = true;
            this.playerHealth_lbl.BackColor = System.Drawing.Color.Transparent;
            this.playerHealth_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.playerHealth_lbl.ForeColor = System.Drawing.SystemColors.Control;
            this.playerHealth_lbl.Location = new System.Drawing.Point(120, 9);
            this.playerHealth_lbl.Name = "playerHealth_lbl";
            this.playerHealth_lbl.Size = new System.Drawing.Size(72, 20);
            this.playerHealth_lbl.TabIndex = 4;
            this.playerHealth_lbl.Text = "Health: ";
            // 
            // playerAmmo_lbl
            // 
            this.playerAmmo_lbl.AutoSize = true;
            this.playerAmmo_lbl.BackColor = System.Drawing.Color.Transparent;
            this.playerAmmo_lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.playerAmmo_lbl.ForeColor = System.Drawing.SystemColors.Control;
            this.playerAmmo_lbl.Location = new System.Drawing.Point(120, 63);
            this.playerAmmo_lbl.Name = "playerAmmo_lbl";
            this.playerAmmo_lbl.Size = new System.Drawing.Size(64, 20);
            this.playerAmmo_lbl.TabIndex = 5;
            this.playerAmmo_lbl.Text = "Ammo:";
            // 
            // GameInterface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GrayText;
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.Background_desert;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1312, 763);
            this.Controls.Add(this.playerAmmo_lbl);
            this.Controls.Add(this.playerHealth_lbl);
            this.Controls.Add(this.Kill_lbl);
            this.Controls.Add(this.PlayerAmmo_BR);
            this.Controls.Add(this.PlayerHealth_BR);
            this.Controls.Add(this.PlayerIcon_PC);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GameInterface";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Interface";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PlayerIcon_PC)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox PlayerIcon_PC;
        private System.Windows.Forms.ProgressBar PlayerHealth_BR;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ProgressBar PlayerAmmo_BR;
        private System.Windows.Forms.Label Kill_lbl;
        private System.Windows.Forms.Label playerHealth_lbl;
        private System.Windows.Forms.Label playerAmmo_lbl;
    }
}

