namespace EstruturaDeDecisao
{
    partial class raizes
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
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            calculadoraIMCToolStripMenuItem = new ToolStripMenuItem();
            classificaçãoNataçãoToolStripMenuItem = new ToolStripMenuItem();
            tipoTriânguloToolStripMenuItem = new ToolStripMenuItem();
            calculoDeRaízesToolStripMenuItem = new ToolStripMenuItem();
            lblNum1 = new Label();
            lblNum2 = new Label();
            lblNum3 = new Label();
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            txtNum3 = new TextBox();
            btnExit = new Button();
            btnReset = new Button();
            btnCalcu = new Button();
            lblResul = new Label();
            lblResul2 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(973, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { calculadoraIMCToolStripMenuItem, classificaçãoNataçãoToolStripMenuItem, tipoTriânguloToolStripMenuItem, calculoDeRaízesToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // calculadoraIMCToolStripMenuItem
            // 
            calculadoraIMCToolStripMenuItem.Name = "calculadoraIMCToolStripMenuItem";
            calculadoraIMCToolStripMenuItem.Size = new Size(189, 22);
            calculadoraIMCToolStripMenuItem.Text = "Calculadora IMC";
            calculadoraIMCToolStripMenuItem.Click += calculadoraIMCToolStripMenuItem_Click;
            // 
            // classificaçãoNataçãoToolStripMenuItem
            // 
            classificaçãoNataçãoToolStripMenuItem.Name = "classificaçãoNataçãoToolStripMenuItem";
            classificaçãoNataçãoToolStripMenuItem.Size = new Size(189, 22);
            classificaçãoNataçãoToolStripMenuItem.Text = "Classificação Natação";
            classificaçãoNataçãoToolStripMenuItem.Click += classificaçãoNataçãoToolStripMenuItem_Click;
            // 
            // tipoTriânguloToolStripMenuItem
            // 
            tipoTriânguloToolStripMenuItem.Name = "tipoTriânguloToolStripMenuItem";
            tipoTriânguloToolStripMenuItem.Size = new Size(189, 22);
            tipoTriânguloToolStripMenuItem.Text = "Tipo Triângulo";
            tipoTriânguloToolStripMenuItem.Click += tipoTriânguloToolStripMenuItem_Click;
            // 
            // calculoDeRaízesToolStripMenuItem
            // 
            calculoDeRaízesToolStripMenuItem.Name = "calculoDeRaízesToolStripMenuItem";
            calculoDeRaízesToolStripMenuItem.Size = new Size(189, 22);
            calculoDeRaízesToolStripMenuItem.Text = "Calculo de Raízes";
            calculoDeRaízesToolStripMenuItem.Click += calculoDeRaízesToolStripMenuItem_Click;
            // 
            // lblNum1
            // 
            lblNum1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNum1.Location = new Point(94, 54);
            lblNum1.Name = "lblNum1";
            lblNum1.Size = new Size(189, 36);
            lblNum1.TabIndex = 5;
            lblNum1.Text = "Número A";
            // 
            // lblNum2
            // 
            lblNum2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNum2.Location = new Point(392, 54);
            lblNum2.Name = "lblNum2";
            lblNum2.Size = new Size(189, 36);
            lblNum2.TabIndex = 6;
            lblNum2.Text = "Número B";
            // 
            // lblNum3
            // 
            lblNum3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNum3.Location = new Point(672, 54);
            lblNum3.Name = "lblNum3";
            lblNum3.Size = new Size(189, 36);
            lblNum3.TabIndex = 7;
            lblNum3.Text = "Número C";
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(94, 115);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(153, 23);
            txtNum1.TabIndex = 10;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(392, 115);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(153, 23);
            txtNum2.TabIndex = 11;
            // 
            // txtNum3
            // 
            txtNum3.Location = new Point(672, 115);
            txtNum3.Name = "txtNum3";
            txtNum3.Size = new Size(153, 23);
            txtNum3.TabIndex = 12;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(891, 446);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(61, 56);
            btnExit.TabIndex = 17;
            btnExit.Text = "Sair";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(891, 367);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(61, 59);
            btnReset.TabIndex = 18;
            btnReset.Text = "Reiniciar";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnCalcu
            // 
            btnCalcu.Location = new Point(873, 198);
            btnCalcu.Name = "btnCalcu";
            btnCalcu.Size = new Size(88, 77);
            btnCalcu.TabIndex = 19;
            btnCalcu.Text = "Calcular";
            btnCalcu.UseVisualStyleBackColor = true;
            btnCalcu.Click += btnCalcu_Click;
            // 
            // lblResul
            // 
            lblResul.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResul.Location = new Point(94, 240);
            lblResul.Name = "lblResul";
            lblResul.Size = new Size(232, 244);
            lblResul.TabIndex = 20;
            // 
            // lblResul2
            // 
            lblResul2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResul2.Location = new Point(579, 240);
            lblResul2.Name = "lblResul2";
            lblResul2.Size = new Size(232, 244);
            lblResul2.TabIndex = 21;
            lblResul2.Click += lblResul2_Click;
            // 
            // raizes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(973, 524);
            Controls.Add(lblResul2);
            Controls.Add(lblResul);
            Controls.Add(btnCalcu);
            Controls.Add(btnReset);
            Controls.Add(btnExit);
            Controls.Add(txtNum3);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Controls.Add(lblNum3);
            Controls.Add(lblNum2);
            Controls.Add(lblNum1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "raizes";
            Text = "raizes";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem calculadoraIMCToolStripMenuItem;
        private ToolStripMenuItem classificaçãoNataçãoToolStripMenuItem;
        private ToolStripMenuItem tipoTriânguloToolStripMenuItem;
        private ToolStripMenuItem calculoDeRaízesToolStripMenuItem;
        private Label lblNum1;
        private Label lblNum2;
        private Label lblNum3;
        private TextBox txtNum1;
        private TextBox txtNum2;
        private TextBox txtNum3;
        private Button btnExit;
        private Button btnReset;
        private Button btnCalcu;
        private Label lblResul;
        private Label lblResul2;
    }
}