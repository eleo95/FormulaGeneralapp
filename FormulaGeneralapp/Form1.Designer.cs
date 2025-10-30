namespace FormulaGeneralapp
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btn_solve = new System.Windows.Forms.Button();
            this.input_a = new System.Windows.Forms.TextBox();
            this.input_b = new System.Windows.Forms.TextBox();
            this.input_c = new System.Windows.Forms.TextBox();
            this.label_a = new System.Windows.Forms.Label();
            this.label_b = new System.Windows.Forms.Label();
            this.label_c = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_solve
            // 
            this.btn_solve.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_solve.Location = new System.Drawing.Point(86, 403);
            this.btn_solve.Name = "btn_solve";
            this.btn_solve.Size = new System.Drawing.Size(103, 35);
            this.btn_solve.TabIndex = 0;
            this.btn_solve.Text = "Calcular";
            this.btn_solve.UseVisualStyleBackColor = true;
            this.btn_solve.Click += new System.EventHandler(this.button1_Click);
            // 
            // input_a
            // 
            this.input_a.BackColor = System.Drawing.SystemColors.Window;
            this.input_a.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input_a.Location = new System.Drawing.Point(86, 167);
            this.input_a.Name = "input_a";
            this.input_a.Size = new System.Drawing.Size(164, 40);
            this.input_a.TabIndex = 1;
            this.input_a.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // input_b
            // 
            this.input_b.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input_b.Location = new System.Drawing.Point(86, 222);
            this.input_b.Name = "input_b";
            this.input_b.Size = new System.Drawing.Size(164, 40);
            this.input_b.TabIndex = 2;
            this.input_b.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.input_b.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // input_c
            // 
            this.input_c.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input_c.Location = new System.Drawing.Point(86, 278);
            this.input_c.Name = "input_c";
            this.input_c.Size = new System.Drawing.Size(164, 40);
            this.input_c.TabIndex = 3;
            this.input_c.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label_a
            // 
            this.label_a.AutoSize = true;
            this.label_a.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_a.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.label_a.Location = new System.Drawing.Point(12, 168);
            this.label_a.Name = "label_a";
            this.label_a.Size = new System.Drawing.Size(68, 39);
            this.label_a.TabIndex = 4;
            this.label_a.Text = "a =";
            // 
            // label_b
            // 
            this.label_b.AutoSize = true;
            this.label_b.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_b.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.label_b.Location = new System.Drawing.Point(13, 223);
            this.label_b.Name = "label_b";
            this.label_b.Size = new System.Drawing.Size(68, 39);
            this.label_b.TabIndex = 5;
            this.label_b.Text = "b =";
            // 
            // label_c
            // 
            this.label_c.AutoSize = true;
            this.label_c.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_c.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.label_c.Location = new System.Drawing.Point(13, 278);
            this.label_c.Name = "label_c";
            this.label_c.Size = new System.Drawing.Size(67, 39);
            this.label_c.TabIndex = 6;
            this.label_c.Text = "c =";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(16, 128);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(263, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "* Donde a,b y c son números reales y a ≠ 0.";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(31, 52);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(231, 73);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AllowDrop = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(8, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(271, 40);
            this.label2.TabIndex = 12;
            this.label2.Text = "Ingrese los valores de a, b y c para resolver la ecuación general.";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Menu;
            this.ClientSize = new System.Drawing.Size(291, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label_c);
            this.Controls.Add(this.label_b);
            this.Controls.Add(this.label_a);
            this.Controls.Add(this.input_c);
            this.Controls.Add(this.input_b);
            this.Controls.Add(this.input_a);
            this.Controls.Add(this.btn_solve);
            this.Name = "Form1";
            this.Text = "FormulaGeneralapp";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_solve;
        private System.Windows.Forms.TextBox input_a;
        private System.Windows.Forms.TextBox input_b;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.TextBox input_c;
        private System.Windows.Forms.Label label_a;
        private System.Windows.Forms.Label label_b;
        private System.Windows.Forms.Label label_c;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
    }
}

