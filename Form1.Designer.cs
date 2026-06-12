namespace PromedioCincoNumeros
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            LblResultado = new Label();
            BtnPromediar = new Button();
            BtnCerrar = new Button();
            TbNumUno = new TextBox();
            TbNumDos = new TextBox();
            TbNumTres = new TextBox();
            TbNumCuatro = new TextBox();
            TbNumCinco = new TextBox();
            BtnLimpiar = new Button();
            LblSuma = new Label();
            label9 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Bold);
            label1.Location = new Point(69, 128);
            label1.Name = "label1";
            label1.Size = new Size(149, 26);
            label1.TabIndex = 0;
            label1.Text = "Número Uno";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(70, 176);
            label2.Name = "label2";
            label2.Size = new Size(146, 26);
            label2.TabIndex = 1;
            label2.Text = "Número Dos";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(69, 227);
            label3.Name = "label3";
            label3.Size = new Size(153, 26);
            label3.TabIndex = 2;
            label3.Text = "Número Tres";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Bold);
            label4.Location = new Point(68, 278);
            label4.Name = "label4";
            label4.Size = new Size(180, 26);
            label4.TabIndex = 3;
            label4.Text = "Número Cuatro";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("MS Reference Sans Serif", 12F, FontStyle.Bold);
            label5.Location = new Point(68, 336);
            label5.Name = "label5";
            label5.Size = new Size(166, 26);
            label5.TabIndex = 4;
            label5.Text = "Número Cinco";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cascadia Mono", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(42, 29);
            label6.Name = "label6";
            label6.Size = new Size(615, 62);
            label6.TabIndex = 12;
            label6.Text = "Promedio de 5 números";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Cascadia Mono", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(438, 126);
            label7.Name = "label7";
            label7.Size = new Size(145, 37);
            label7.TabIndex = 13;
            label7.Text = "Promedio";
            label7.Click += label7_Click;
            // 
            // LblResultado
            // 
            LblResultado.Font = new Font("Cascadia Mono", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblResultado.Location = new Point(400, 174);
            LblResultado.Name = "LblResultado";
            LblResultado.Size = new Size(214, 79);
            LblResultado.TabIndex = 14;
            LblResultado.Text = "0,0";
            LblResultado.TextAlign = ContentAlignment.MiddleCenter;
            LblResultado.Click += label8_Click;
            // 
            // BtnPromediar
            // 
            BtnPromediar.BackColor = Color.FromArgb(255, 255, 192);
            BtnPromediar.Cursor = Cursors.Hand;
            BtnPromediar.Font = new Font("Cascadia Mono", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnPromediar.ForeColor = SystemColors.ActiveCaptionText;
            BtnPromediar.Location = new Point(58, 406);
            BtnPromediar.Name = "BtnPromediar";
            BtnPromediar.Size = new Size(161, 57);
            BtnPromediar.TabIndex = 15;
            BtnPromediar.Text = "PROMEDIAR";
            BtnPromediar.UseVisualStyleBackColor = false;
            BtnPromediar.Click += button1_Click;
            // 
            // BtnCerrar
            // 
            BtnCerrar.BackColor = Color.Red;
            BtnCerrar.Font = new Font("Cascadia Mono", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnCerrar.Location = new Point(453, 406);
            BtnCerrar.Name = "BtnCerrar";
            BtnCerrar.Size = new Size(161, 57);
            BtnCerrar.TabIndex = 16;
            BtnCerrar.Text = "CERRAR";
            BtnCerrar.UseVisualStyleBackColor = false;
            BtnCerrar.Click += button1_Click_1;
            // 
            // TbNumUno
            // 
            TbNumUno.BackColor = SystemColors.Info;
            TbNumUno.Font = new Font("Cascadia Mono SemiBold", 10.8F, FontStyle.Bold);
            TbNumUno.Location = new Point(254, 126);
            TbNumUno.Name = "TbNumUno";
            TbNumUno.Size = new Size(89, 28);
            TbNumUno.TabIndex = 17;
            TbNumUno.TextAlign = HorizontalAlignment.Center;
            TbNumUno.TextChanged += textBox1_TextChanged;
            // 
            // TbNumDos
            // 
            TbNumDos.BackColor = SystemColors.Info;
            TbNumDos.Font = new Font("Cascadia Mono SemiBold", 10.8F, FontStyle.Bold);
            TbNumDos.Location = new Point(254, 174);
            TbNumDos.Name = "TbNumDos";
            TbNumDos.Size = new Size(89, 28);
            TbNumDos.TabIndex = 18;
            TbNumDos.TextAlign = HorizontalAlignment.Center;
            TbNumDos.TextChanged += TbNumDos_TextChanged;
            // 
            // TbNumTres
            // 
            TbNumTres.BackColor = SystemColors.Info;
            TbNumTres.Font = new Font("Cascadia Mono SemiBold", 10.8F, FontStyle.Bold);
            TbNumTres.Location = new Point(254, 225);
            TbNumTres.Name = "TbNumTres";
            TbNumTres.Size = new Size(89, 28);
            TbNumTres.TabIndex = 19;
            TbNumTres.TextAlign = HorizontalAlignment.Center;
            TbNumTres.TextChanged += TbNumTres_TextChanged;
            // 
            // TbNumCuatro
            // 
            TbNumCuatro.BackColor = SystemColors.Info;
            TbNumCuatro.Font = new Font("Cascadia Mono SemiBold", 10.8F, FontStyle.Bold);
            TbNumCuatro.Location = new Point(254, 276);
            TbNumCuatro.Name = "TbNumCuatro";
            TbNumCuatro.Size = new Size(89, 28);
            TbNumCuatro.TabIndex = 20;
            TbNumCuatro.TextAlign = HorizontalAlignment.Center;
            TbNumCuatro.TextChanged += TbNumCuatro_TextChanged;
            // 
            // TbNumCinco
            // 
            TbNumCinco.BackColor = SystemColors.Info;
            TbNumCinco.Font = new Font("Cascadia Mono SemiBold", 10.8F, FontStyle.Bold);
            TbNumCinco.Location = new Point(254, 334);
            TbNumCinco.Name = "TbNumCinco";
            TbNumCinco.Size = new Size(89, 28);
            TbNumCinco.TabIndex = 21;
            TbNumCinco.TextAlign = HorizontalAlignment.Center;
            TbNumCinco.TextChanged += TbNumCinco_TextChanged;
            // 
            // BtnLimpiar
            // 
            BtnLimpiar.BackColor = Color.FromArgb(255, 128, 0);
            BtnLimpiar.Font = new Font("Cascadia Mono", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnLimpiar.Location = new Point(259, 406);
            BtnLimpiar.Name = "BtnLimpiar";
            BtnLimpiar.Size = new Size(161, 57);
            BtnLimpiar.TabIndex = 22;
            BtnLimpiar.Text = "LIMPIAR";
            BtnLimpiar.UseVisualStyleBackColor = false;
            BtnLimpiar.Click += button1_Click_2;
            // 
            // LblSuma
            // 
            LblSuma.Font = new Font("Cascadia Mono", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblSuma.Location = new Point(400, 305);
            LblSuma.Name = "LblSuma";
            LblSuma.Size = new Size(214, 69);
            LblSuma.TabIndex = 24;
            LblSuma.Text = "0,0";
            LblSuma.TextAlign = ContentAlignment.MiddleCenter;
            LblSuma.Click += label8_Click_1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Cascadia Mono", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(465, 254);
            label9.Name = "label9";
            label9.Size = new Size(81, 37);
            label9.TabIndex = 23;
            label9.Text = "Suma";
            label9.Click += label9_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(687, 522);
            Controls.Add(LblSuma);
            Controls.Add(label9);
            Controls.Add(BtnLimpiar);
            Controls.Add(TbNumCinco);
            Controls.Add(TbNumCuatro);
            Controls.Add(TbNumTres);
            Controls.Add(TbNumDos);
            Controls.Add(TbNumUno);
            Controls.Add(BtnCerrar);
            Controls.Add(BtnPromediar);
            Controls.Add(LblResultado);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "Form1";
            Text = "PROMEDIO";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label LblResultado;
        private Button BtnPromediar;
        private Button BtnCerrar;
        private TextBox TbNumUno;
        private TextBox TbNumDos;
        private TextBox TbNumTres;
        private TextBox TbNumCuatro;
        private TextBox TbNumCinco;
        private Button BtnLimpiar;
        private Label LblSuma;
        private Label label9;
    }
}
