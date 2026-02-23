namespace Presentation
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            comboBox1 = new ComboBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label4 = new Label();
            BtnAgregar = new Button();
            dateTimePicker1 = new DateTimePicker();
            btnAgregarFecha = new Button();
            ComboBoxFecha = new ComboBox();
            timer1 = new System.Windows.Forms.Timer(components);
            label5 = new Label();
            comboBox2 = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(269, 138);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 1;
            label2.Text = "label2";
            // 
            // button1
            // 
            button1.Location = new Point(516, 404);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 2;
            button1.Text = "Cambiar_Color";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Domingo", "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado" });
            comboBox1.Location = new Point(330, 56);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(178, 45);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 4;
            label3.Text = "label3";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(79, 292);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 253);
            label4.Name = "label4";
            label4.Size = new Size(159, 25);
            label4.TabIndex = 6;
            label4.Text = "ElementoaAgregar";
            // 
            // BtnAgregar
            // 
            BtnAgregar.BackColor = Color.IndianRed;
            BtnAgregar.Location = new Point(75, 376);
            BtnAgregar.Name = "BtnAgregar";
            BtnAgregar.Size = new Size(112, 34);
            BtnAgregar.TabIndex = 7;
            BtnAgregar.Text = "Agregar";
            BtnAgregar.UseVisualStyleBackColor = false;
            BtnAgregar.Click += BtnAgregar_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(402, 194);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(300, 31);
            dateTimePicker1.TabIndex = 8;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // btnAgregarFecha
            // 
            btnAgregarFecha.Location = new Point(590, 154);
            btnAgregarFecha.Name = "btnAgregarFecha";
            btnAgregarFecha.Size = new Size(138, 34);
            btnAgregarFecha.TabIndex = 9;
            btnAgregarFecha.Text = "Agregar Fecha";
            btnAgregarFecha.UseVisualStyleBackColor = true;
            btnAgregarFecha.Click += btnAgregarFecha_Click;
            // 
            // ComboBoxFecha
            // 
            ComboBoxFecha.FormattingEnabled = true;
            ComboBoxFecha.Location = new Point(446, 245);
            ComboBoxFecha.Name = "ComboBoxFecha";
            ComboBoxFecha.Size = new Size(182, 33);
            ComboBoxFecha.TabIndex = 10;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(36, 144);
            label5.Name = "label5";
            label5.Size = new Size(59, 25);
            label5.TabIndex = 11;
            label5.Text = "label5";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(27, 172);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(182, 33);
            comboBox2.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBox2);
            Controls.Add(label5);
            Controls.Add(ComboBoxFecha);
            Controls.Add(btnAgregarFecha);
            Controls.Add(dateTimePicker1);
            Controls.Add(BtnAgregar);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(comboBox1);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
        private ComboBox comboBox1;
        private Label label3;
        private TextBox textBox1;
        private Label label4;
        private Button BtnAgregar;
        private DateTimePicker dateTimePicker1;
        private Button btnAgregarFecha;
        private ComboBox ComboBoxFecha;
        private System.Windows.Forms.Timer timer1;
        private Label label5;
        private ComboBox comboBox2;
    }
}
