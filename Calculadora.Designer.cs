namespace Ejercicios_WinForms
{
    partial class Calculadora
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
            lbCalculadora = new Label();
            lbPrimerNumero = new Label();
            lbSegundoNumero = new Label();
            textBoxNumero1 = new TextBox();
            textBoxNumero2 = new TextBox();
            lbResultado = new Label();
            lbResultadoNumerico = new Label();
            btnSuma = new Button();
            btnResta = new Button();
            btnMultiplicacion = new Button();
            btnDivision = new Button();
            lbTipoOperacion = new Label();
            Clear = new Button();
            SuspendLayout();
            // 
            // lbCalculadora
            // 
            lbCalculadora.AutoSize = true;
            lbCalculadora.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lbCalculadora.ForeColor = Color.FromArgb(0, 64, 64);
            lbCalculadora.Location = new Point(21, 18);
            lbCalculadora.Name = "lbCalculadora";
            lbCalculadora.Size = new Size(208, 46);
            lbCalculadora.TabIndex = 0;
            lbCalculadora.Text = "Calculadora";
            // 
            // lbPrimerNumero
            // 
            lbPrimerNumero.AutoSize = true;
            lbPrimerNumero.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbPrimerNumero.Location = new Point(84, 103);
            lbPrimerNumero.Name = "lbPrimerNumero";
            lbPrimerNumero.Size = new Size(118, 20);
            lbPrimerNumero.TabIndex = 1;
            lbPrimerNumero.Text = "Primer Número";
            lbPrimerNumero.Click += lbPrimerNumero_Click;
            // 
            // lbSegundoNumero
            // 
            lbSegundoNumero.AutoSize = true;
            lbSegundoNumero.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbSegundoNumero.Location = new Point(274, 103);
            lbSegundoNumero.Name = "lbSegundoNumero";
            lbSegundoNumero.Size = new Size(132, 20);
            lbSegundoNumero.TabIndex = 2;
            lbSegundoNumero.Text = "Segundo Número";
            // 
            // textBoxNumero1
            // 
            textBoxNumero1.Location = new Point(84, 163);
            textBoxNumero1.Name = "textBoxNumero1";
            textBoxNumero1.Size = new Size(125, 27);
            textBoxNumero1.TabIndex = 3;
            // 
            // textBoxNumero2
            // 
            textBoxNumero2.Location = new Point(274, 163);
            textBoxNumero2.Name = "textBoxNumero2";
            textBoxNumero2.Size = new Size(125, 27);
            textBoxNumero2.TabIndex = 4;
            // 
            // lbResultado
            // 
            lbResultado.AutoSize = true;
            lbResultado.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lbResultado.Location = new Point(102, 325);
            lbResultado.Name = "lbResultado";
            lbResultado.Size = new Size(127, 32);
            lbResultado.TabIndex = 5;
            lbResultado.Text = "Resultado";
            // 
            // lbResultadoNumerico
            // 
            lbResultadoNumerico.AutoSize = true;
            lbResultadoNumerico.BackColor = SystemColors.GradientInactiveCaption;
            lbResultadoNumerico.Font = new Font("Segoe UI", 18F);
            lbResultadoNumerico.Location = new Point(274, 317);
            lbResultadoNumerico.Name = "lbResultadoNumerico";
            lbResultadoNumerico.Size = new Size(73, 41);
            lbResultadoNumerico.TabIndex = 6;
            lbResultadoNumerico.Text = "0.00";
            // 
            // btnSuma
            // 
            btnSuma.BackColor = Color.FromArgb(192, 255, 192);
            btnSuma.Location = new Point(586, 142);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(126, 29);
            btnSuma.TabIndex = 7;
            btnSuma.Text = "Suma";
            btnSuma.UseVisualStyleBackColor = false;
            btnSuma.Click += btnSuma_Click;
            // 
            // btnResta
            // 
            btnResta.BackColor = Color.FromArgb(192, 255, 255);
            btnResta.Location = new Point(586, 191);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(126, 29);
            btnResta.TabIndex = 8;
            btnResta.Text = "Resta";
            btnResta.UseVisualStyleBackColor = false;
            btnResta.Click += btnResta_Click;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.BackColor = Color.FromArgb(255, 255, 192);
            btnMultiplicacion.Location = new Point(586, 240);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(126, 29);
            btnMultiplicacion.TabIndex = 9;
            btnMultiplicacion.Text = "Multiplicacion";
            btnMultiplicacion.UseVisualStyleBackColor = false;
            btnMultiplicacion.Click += btnMultiplicacion_Click;
            // 
            // btnDivision
            // 
            btnDivision.BackColor = Color.FromArgb(255, 224, 192);
            btnDivision.Location = new Point(586, 287);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(126, 29);
            btnDivision.TabIndex = 10;
            btnDivision.Text = "División";
            btnDivision.UseVisualStyleBackColor = false;
            btnDivision.Click += btnDivision_Click;
            // 
            // lbTipoOperacion
            // 
            lbTipoOperacion.AutoSize = true;
            lbTipoOperacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbTipoOperacion.ForeColor = Color.Maroon;
            lbTipoOperacion.Location = new Point(586, 103);
            lbTipoOperacion.Name = "lbTipoOperacion";
            lbTipoOperacion.Size = new Size(172, 20);
            lbTipoOperacion.TabIndex = 11;
            lbTipoOperacion.Text = "Seleccione la Operacion";
            lbTipoOperacion.Click += lbTipoOperacion_Click;
            // 
            // Clear
            // 
            Clear.Location = new Point(586, 353);
            Clear.Name = "Clear";
            Clear.Size = new Size(126, 29);
            Clear.TabIndex = 12;
            Clear.Text = "Clear";
            Clear.UseVisualStyleBackColor = true;
            Clear.Click += Clear_Click;
            // 
            // Calculadora
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Clear);
            Controls.Add(lbTipoOperacion);
            Controls.Add(btnDivision);
            Controls.Add(btnMultiplicacion);
            Controls.Add(btnResta);
            Controls.Add(btnSuma);
            Controls.Add(lbResultadoNumerico);
            Controls.Add(lbResultado);
            Controls.Add(textBoxNumero2);
            Controls.Add(textBoxNumero1);
            Controls.Add(lbSegundoNumero);
            Controls.Add(lbPrimerNumero);
            Controls.Add(lbCalculadora);
            Name = "Calculadora";
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbCalculadora;
        private Label lbPrimerNumero;
        private Label lbSegundoNumero;
        private TextBox textBoxNumero1;
        private TextBox textBoxNumero2;
        private Label lbResultado;
        private Label lbResultadoNumerico;
        private Button btnSuma;
        private Button btnResta;
        private Button btnMultiplicacion;
        private Button btnDivision;
        private Label lbTipoOperacion;
        private Button Clear;
    }
}