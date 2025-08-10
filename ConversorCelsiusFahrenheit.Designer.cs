namespace Ejercicios_WinForms
{
    partial class ConversorCelsiusFahrenheit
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
            components = new System.ComponentModel.Container();
            lbConvertidor = new Label();
            lbTemperatura = new Label();
            lbTipoTemperatura = new Label();
            textBoxTemp = new TextBox();
            comBoxTipoTemp = new ComboBox();
            btnConvertir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lbConvertidor
            // 
            lbConvertidor.AutoSize = true;
            lbConvertidor.BackColor = Color.FromArgb(192, 255, 192);
            lbConvertidor.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lbConvertidor.ForeColor = SystemColors.ActiveCaption;
            lbConvertidor.Location = new Point(39, 25);
            lbConvertidor.Name = "lbConvertidor";
            lbConvertidor.Size = new Size(351, 35);
            lbConvertidor.TabIndex = 0;
            lbConvertidor.Text = "Convertidor de Temperatura";
            // 
            // lbTemperatura
            // 
            lbTemperatura.AutoSize = true;
            lbTemperatura.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbTemperatura.Location = new Point(51, 109);
            lbTemperatura.Name = "lbTemperatura";
            lbTemperatura.Size = new Size(125, 25);
            lbTemperatura.TabIndex = 1;
            lbTemperatura.Text = "Temperatura";
            // 
            // lbTipoTemperatura
            // 
            lbTipoTemperatura.AutoSize = true;
            lbTipoTemperatura.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbTipoTemperatura.Location = new Point(51, 187);
            lbTipoTemperatura.Name = "lbTipoTemperatura";
            lbTipoTemperatura.Size = new Size(170, 25);
            lbTipoTemperatura.TabIndex = 2;
            lbTipoTemperatura.Text = "Tipo Temperatura";
            lbTipoTemperatura.Click += lbTipoTemperatura_Click;
            // 
            // textBoxTemp
            // 
            textBoxTemp.Font = new Font("Segoe UI", 11F);
            textBoxTemp.Location = new Point(242, 109);
            textBoxTemp.Name = "textBoxTemp";
            textBoxTemp.Size = new Size(70, 32);
            textBoxTemp.TabIndex = 3;
            textBoxTemp.TextChanged += textBox1_TextChanged;
            // 
            // comBoxTipoTemp
            // 
            comBoxTipoTemp.DropDownStyle = ComboBoxStyle.DropDownList;
            comBoxTipoTemp.FormattingEnabled = true;
            comBoxTipoTemp.Location = new Point(242, 188);
            comBoxTipoTemp.Name = "comBoxTipoTemp";
            comBoxTipoTemp.Size = new Size(250, 28);
            comBoxTipoTemp.TabIndex = 4;
            comBoxTipoTemp.SelectedIndexChanged += comBoxTipoTemp_SelectedIndexChanged;
            // 
            // btnConvertir
            // 
            btnConvertir.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            btnConvertir.ForeColor = SystemColors.HotTrack;
            btnConvertir.Location = new Point(242, 274);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(148, 50);
            btnConvertir.TabIndex = 5;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            btnConvertir.Click += btnConvertir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ConversorCelsiusFahrenheit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 450);
            Controls.Add(btnConvertir);
            Controls.Add(comBoxTipoTemp);
            Controls.Add(textBoxTemp);
            Controls.Add(lbTipoTemperatura);
            Controls.Add(lbTemperatura);
            Controls.Add(lbConvertidor);
            Name = "ConversorCelsiusFahrenheit";
            Text = "ConversorCelsiusFahrenheit";
            Load += ConversorCelsiusFahrenheit_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbConvertidor;
        private Label lbTemperatura;
        private Label lbTipoTemperatura;
        private TextBox textBoxTemp;
        private ComboBox comBoxTipoTemp;
        private Button btnConvertir;
        private ErrorProvider errorProvider1;
    }
}