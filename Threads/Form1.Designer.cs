namespace Threads
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pcbColor = new PictureBox();
            btnIniciar = new Button();
            pcbColor2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pcbColor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbColor2).BeginInit();
            SuspendLayout();
            // 
            // pcbColor
            // 
            pcbColor.BorderStyle = BorderStyle.Fixed3D;
            pcbColor.Location = new Point(54, 54);
            pcbColor.Name = "pcbColor";
            pcbColor.Size = new Size(367, 292);
            pcbColor.TabIndex = 0;
            pcbColor.TabStop = false;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(402, 373);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(75, 23);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // pcbColor2
            // 
            pcbColor2.BorderStyle = BorderStyle.Fixed3D;
            pcbColor2.Location = new Point(465, 54);
            pcbColor2.Name = "pcbColor2";
            pcbColor2.Size = new Size(367, 292);
            pcbColor2.TabIndex = 2;
            pcbColor2.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1033, 424);
            Controls.Add(pcbColor2);
            Controls.Add(btnIniciar);
            Controls.Add(pcbColor);
            Name = "Form1";
            Text = "Threads";
            ((System.ComponentModel.ISupportInitialize)pcbColor).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbColor2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pcbColor;
        private Button btnIniciar;
        private PictureBox pcbColor2;
    }
}
