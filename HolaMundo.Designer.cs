namespace Ejercicios_WinForms
{
    partial class HolaMundo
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
            lbHelloWorld = new Label();
            btnHelloWorld = new Button();
            SuspendLayout();
            // 
            // lbHelloWorld
            // 
            lbHelloWorld.AutoSize = true;
            lbHelloWorld.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbHelloWorld.Location = new Point(313, 70);
            lbHelloWorld.Name = "lbHelloWorld";
            lbHelloWorld.Size = new Size(155, 35);
            lbHelloWorld.TabIndex = 0;
            lbHelloWorld.Text = "Hello World";
            lbHelloWorld.Click += lbHelloWorld_Click;
            // 
            // btnHelloWorld
            // 
            btnHelloWorld.Location = new Point(273, 217);
            btnHelloWorld.Name = "btnHelloWorld";
            btnHelloWorld.Size = new Size(225, 42);
            btnHelloWorld.TabIndex = 1;
            btnHelloWorld.Text = "Change text label";
            btnHelloWorld.UseVisualStyleBackColor = true;
            btnHelloWorld.Click += btnHelloWorld_Click;
            // 
            // HolaMundo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHelloWorld);
            Controls.Add(lbHelloWorld);
            Name = "HolaMundo";
            Text = "HolaMundo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbHelloWorld;
        private Button btnHelloWorld;
    }
}
