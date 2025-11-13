namespace GAMEP
{
    partial class Difficult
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
            this.EasyDiff = new System.Windows.Forms.Button();
            this.HardDiff = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // EasyDiff
            // 
            this.EasyDiff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(179)))), ((int)(((byte)(198)))));
            this.EasyDiff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EasyDiff.Font = new System.Drawing.Font("Tahoma", 12.75F, System.Drawing.FontStyle.Bold);
            this.EasyDiff.Location = new System.Drawing.Point(17, 111);
            this.EasyDiff.Name = "EasyDiff";
            this.EasyDiff.Size = new System.Drawing.Size(119, 44);
            this.EasyDiff.TabIndex = 0;
            this.EasyDiff.Text = "Легкий";
            this.EasyDiff.UseVisualStyleBackColor = false;
            this.EasyDiff.Click += new System.EventHandler(this.EasyDiff_Click);
            // 
            // HardDiff
            // 
            this.HardDiff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(179)))), ((int)(((byte)(198)))));
            this.HardDiff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HardDiff.Font = new System.Drawing.Font("Tahoma", 12.75F, System.Drawing.FontStyle.Bold);
            this.HardDiff.Location = new System.Drawing.Point(256, 111);
            this.HardDiff.Name = "HardDiff";
            this.HardDiff.Size = new System.Drawing.Size(119, 44);
            this.HardDiff.TabIndex = 1;
            this.HardDiff.Text = "Сложный";
            this.HardDiff.UseVisualStyleBackColor = false;
            this.HardDiff.Click += new System.EventHandler(this.HardDiff_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(363, 27);
            this.label1.TabIndex = 2;
            this.label1.Text = "Выберите уровень сложности:";
            // 
            // Difficult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(87)))), ((int)(((byte)(121)))));
            this.ClientSize = new System.Drawing.Size(395, 179);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.HardDiff);
            this.Controls.Add(this.EasyDiff);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Difficult";
            this.Text = "Difficult";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button EasyDiff;
        private System.Windows.Forms.Button HardDiff;
        private System.Windows.Forms.Label label1;
    }
}