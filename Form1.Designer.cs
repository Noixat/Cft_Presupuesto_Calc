namespace CFTPresupuestoCalculador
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
            transporte = new ComboBox();
            diasSemanales = new NumericUpDown();
            presupuestoBox = new TextBox();
            almuerzoChk = new CheckBox();
            calcularBtn = new Button();
            porcentajeOcupadoBar = new ProgressBar();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)diasSemanales).BeginInit();
            SuspendLayout();
            // 
            // transporte
            // 
            transporte.FormattingEnabled = true;
            transporte.Location = new Point(106, 99);
            transporte.Name = "transporte";
            transporte.Size = new Size(128, 23);
            transporte.TabIndex = 0;
            // 
            // diasSemanales
            // 
            diasSemanales.Location = new Point(347, 100);
            diasSemanales.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            diasSemanales.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            diasSemanales.Name = "diasSemanales";
            diasSemanales.Size = new Size(29, 23);
            diasSemanales.TabIndex = 1;
            diasSemanales.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // presupuestoBox
            // 
            presupuestoBox.Location = new Point(149, 33);
            presupuestoBox.Name = "presupuestoBox";
            presupuestoBox.Size = new Size(100, 23);
            presupuestoBox.TabIndex = 2;
            presupuestoBox.TextChanged += textBox1_TextChanged;
            // 
            // almuerzoChk
            // 
            almuerzoChk.AutoSize = true;
            almuerzoChk.Location = new Point(279, 35);
            almuerzoChk.Name = "almuerzoChk";
            almuerzoChk.Size = new Size(127, 19);
            almuerzoChk.TabIndex = 3;
            almuerzoChk.Text = "Almuerza en el CFT";
            almuerzoChk.UseVisualStyleBackColor = true;
            // 
            // calcularBtn
            // 
            calcularBtn.Location = new Point(125, 172);
            calcularBtn.Name = "calcularBtn";
            calcularBtn.Size = new Size(154, 56);
            calcularBtn.TabIndex = 4;
            calcularBtn.Text = "Calcular presupuesto";
            calcularBtn.UseVisualStyleBackColor = true;
            // 
            // porcentajeOcupadoBar
            // 
            porcentajeOcupadoBar.Location = new Point(106, 234);
            porcentajeOcupadoBar.Name = "porcentajeOcupadoBar";
            porcentajeOcupadoBar.Size = new Size(195, 24);
            porcentajeOcupadoBar.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 36);
            label1.Name = "label1";
            label1.Size = new Size(119, 15);
            label1.TabIndex = 6;
            label1.Text = "Presupuesto Maximo";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(253, 102);
            label2.Name = "label2";
            label2.Size = new Size(88, 15);
            label2.TabIndex = 7;
            label2.Text = "Dias Semanales";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 102);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 8;
            label3.Text = "Transporte";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 382);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(porcentajeOcupadoBar);
            Controls.Add(calcularBtn);
            Controls.Add(almuerzoChk);
            Controls.Add(presupuestoBox);
            Controls.Add(diasSemanales);
            Controls.Add(transporte);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)diasSemanales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox transporte;
        private NumericUpDown diasSemanales;
        private TextBox presupuestoBox;
        private CheckBox almuerzoChk;
        private Button calcularBtn;
        private ProgressBar porcentajeOcupadoBar;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
