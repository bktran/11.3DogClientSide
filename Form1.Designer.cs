namespace _11._3DogClientSide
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
            dgDogs = new DataGridView();
            btnGET = new Button();
            btnCREATE = new Button();
            btnUPDATE = new Button();
            btnDELETE = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnPupulate = new Button();
            label9 = new Label();
            label10 = new Label();
            tbAddName = new TextBox();
            tbAddAge = new TextBox();
            tbAddBreed = new TextBox();
            tbAddColor = new TextBox();
            tbUpdateColor = new TextBox();
            tbUpdateBreed = new TextBox();
            tbUpdateAge = new TextBox();
            tbUpdateName = new TextBox();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgDogs).BeginInit();
            SuspendLayout();
            // 
            // dgDogs
            // 
            dgDogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgDogs.Location = new Point(12, 85);
            dgDogs.Name = "dgDogs";
            dgDogs.Size = new Size(396, 353);
            dgDogs.TabIndex = 0;
            // 
            // btnGET
            // 
            btnGET.Location = new Point(482, 21);
            btnGET.Name = "btnGET";
            btnGET.Size = new Size(125, 45);
            btnGET.TabIndex = 1;
            btnGET.Text = "GET LIST";
            btnGET.UseVisualStyleBackColor = true;
            btnGET.Click += btnGET_Click;
            // 
            // btnCREATE
            // 
            btnCREATE.BackColor = Color.Khaki;
            btnCREATE.Location = new Point(556, 227);
            btnCREATE.Name = "btnCREATE";
            btnCREATE.Size = new Size(101, 21);
            btnCREATE.TabIndex = 2;
            btnCREATE.Text = "CREATE";
            btnCREATE.UseVisualStyleBackColor = false;
            btnCREATE.Click += btnCREATE_Click;
            // 
            // btnUPDATE
            // 
            btnUPDATE.BackColor = Color.FromArgb(0, 192, 192);
            btnUPDATE.Location = new Point(642, 405);
            btnUPDATE.Name = "btnUPDATE";
            btnUPDATE.Size = new Size(113, 33);
            btnUPDATE.TabIndex = 3;
            btnUPDATE.Text = "UPDATE";
            btnUPDATE.UseVisualStyleBackColor = false;
            btnUPDATE.Click += btnUPDATE_Click;
            // 
            // btnDELETE
            // 
            btnDELETE.BackColor = Color.Red;
            btnDELETE.Location = new Point(630, 21);
            btnDELETE.Name = "btnDELETE";
            btnDELETE.Size = new Size(125, 45);
            btnDELETE.TabIndex = 4;
            btnDELETE.Text = "DELETE SELECTED";
            btnDELETE.UseVisualStyleBackColor = false;
            btnDELETE.Click += btnDELETE_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(438, 123);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 5;
            label1.Text = "Name: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(452, 149);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 6;
            label2.Text = "Age:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(443, 178);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 7;
            label3.Text = "Breed:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(445, 206);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 8;
            label4.Text = "Color:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(445, 387);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 12;
            label5.Text = "Color:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(443, 359);
            label6.Name = "label6";
            label6.Size = new Size(40, 15);
            label6.TabIndex = 11;
            label6.Text = "Breed:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(452, 330);
            label7.Name = "label7";
            label7.Size = new Size(31, 15);
            label7.TabIndex = 10;
            label7.Text = "Age:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(438, 304);
            label8.Name = "label8";
            label8.Size = new Size(45, 15);
            label8.TabIndex = 9;
            label8.Text = "Name: ";
            // 
            // btnPupulate
            // 
            btnPupulate.BackColor = SystemColors.ControlDark;
            btnPupulate.Location = new Point(482, 405);
            btnPupulate.Name = "btnPupulate";
            btnPupulate.Size = new Size(113, 33);
            btnPupulate.TabIndex = 13;
            btnPupulate.Text = "Pupulate Selection";
            btnPupulate.UseVisualStyleBackColor = false;
            btnPupulate.Click += btnPupulate_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.LemonChiffon;
            label9.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(430, 85);
            label9.Name = "label9";
            label9.Size = new Size(355, 30);
            label9.TabIndex = 14;
            label9.Text = "~~~~~~~~Add A Dog~~~~~~~~";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.LemonChiffon;
            label10.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(433, 264);
            label10.Name = "label10";
            label10.Size = new Size(352, 30);
            label10.TabIndex = 15;
            label10.Text = "~~~~~~Update A Dog~~~~~~~";
            // 
            // tbAddName
            // 
            tbAddName.BackColor = Color.FromArgb(255, 192, 128);
            tbAddName.Location = new Point(482, 115);
            tbAddName.Name = "tbAddName";
            tbAddName.Size = new Size(273, 23);
            tbAddName.TabIndex = 16;
            // 
            // tbAddAge
            // 
            tbAddAge.BackColor = Color.FromArgb(255, 192, 128);
            tbAddAge.Location = new Point(482, 141);
            tbAddAge.Name = "tbAddAge";
            tbAddAge.Size = new Size(273, 23);
            tbAddAge.TabIndex = 17;
            // 
            // tbAddBreed
            // 
            tbAddBreed.BackColor = Color.FromArgb(255, 192, 128);
            tbAddBreed.Location = new Point(482, 170);
            tbAddBreed.Name = "tbAddBreed";
            tbAddBreed.Size = new Size(273, 23);
            tbAddBreed.TabIndex = 18;
            // 
            // tbAddColor
            // 
            tbAddColor.BackColor = Color.FromArgb(255, 192, 128);
            tbAddColor.Location = new Point(482, 198);
            tbAddColor.Name = "tbAddColor";
            tbAddColor.Size = new Size(273, 23);
            tbAddColor.TabIndex = 19;
            // 
            // tbUpdateColor
            // 
            tbUpdateColor.BackColor = Color.FromArgb(192, 255, 255);
            tbUpdateColor.Location = new Point(482, 379);
            tbUpdateColor.Name = "tbUpdateColor";
            tbUpdateColor.Size = new Size(273, 23);
            tbUpdateColor.TabIndex = 23;
            // 
            // tbUpdateBreed
            // 
            tbUpdateBreed.BackColor = Color.FromArgb(192, 255, 255);
            tbUpdateBreed.Location = new Point(482, 351);
            tbUpdateBreed.Name = "tbUpdateBreed";
            tbUpdateBreed.Size = new Size(273, 23);
            tbUpdateBreed.TabIndex = 22;
            // 
            // tbUpdateAge
            // 
            tbUpdateAge.BackColor = Color.FromArgb(192, 255, 255);
            tbUpdateAge.Location = new Point(482, 322);
            tbUpdateAge.Name = "tbUpdateAge";
            tbUpdateAge.Size = new Size(273, 23);
            tbUpdateAge.TabIndex = 21;
            // 
            // tbUpdateName
            // 
            tbUpdateName.BackColor = Color.FromArgb(192, 255, 255);
            tbUpdateName.Location = new Point(482, 296);
            tbUpdateName.Name = "tbUpdateName";
            tbUpdateName.Size = new Size(273, 23);
            tbUpdateName.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(85, 34);
            label11.Name = "label11";
            label11.Size = new Size(232, 32);
            label11.TabIndex = 24;
            label11.Text = "Dogs For Adoption";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label11);
            Controls.Add(tbUpdateColor);
            Controls.Add(tbUpdateBreed);
            Controls.Add(tbUpdateAge);
            Controls.Add(tbUpdateName);
            Controls.Add(tbAddColor);
            Controls.Add(tbAddBreed);
            Controls.Add(tbAddAge);
            Controls.Add(tbAddName);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(btnPupulate);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDELETE);
            Controls.Add(btnUPDATE);
            Controls.Add(btnCREATE);
            Controls.Add(btnGET);
            Controls.Add(dgDogs);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgDogs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgDogs;
        private Button btnGET;
        private Button btnCREATE;
        private Button btnUPDATE;
        private Button btnDELETE;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnPupulate;
        private Label label9;
        private Label label10;
        private TextBox tbAddName;
        private TextBox tbAddAge;
        private TextBox tbAddBreed;
        private TextBox tbAddColor;
        private TextBox tbUpdateColor;
        private TextBox tbUpdateBreed;
        private TextBox tbUpdateAge;
        private TextBox tbUpdateName;
        private Label label11;
    }
}
