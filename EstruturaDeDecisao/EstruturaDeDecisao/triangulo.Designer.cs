namespace EstruturaDeDecisao
{
    partial class triangulo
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
            lblA = new Label();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            calculadoraIMCToolStripMenuItem = new ToolStripMenuItem();
            classificaçãoNataçãoToolStripMenuItem = new ToolStripMenuItem();
            tipoTriânguloToolStripMenuItem = new ToolStripMenuItem();
            calculoDeRaízesToolStripMenuItem = new ToolStripMenuItem();
            lblB = new Label();
            lblC = new Label();
            txtA = new TextBox();
            txtB = new TextBox();
            txtC = new TextBox();
            lblResp = new Label();
            btnCalcu = new Button();
            btnReset = new Button();
            btnExit = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblA
            // 
            lblA.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblA.Location = new Point(330, 38);
            lblA.Name = "lblA";
            lblA.Size = new Size(189, 36);
            lblA.TabIndex = 4;
            lblA.Text = "Lado A";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(887, 24);
            menuStrip1.TabIndex = 5;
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
            // lblB
            // 
            lblB.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblB.Location = new Point(330, 122);
            lblB.Name = "lblB";
            lblB.Size = new Size(189, 36);
            lblB.TabIndex = 6;
            lblB.Text = "Lado B";
            // 
            // lblC
            // 
            lblC.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblC.Location = new Point(330, 209);
            lblC.Name = "lblC";
            lblC.Size = new Size(189, 36);
            lblC.TabIndex = 7;
            lblC.Text = "Lado C";
            // 
            // txtA
            // 
            txtA.Location = new Point(330, 77);
            txtA.Name = "txtA";
            txtA.Size = new Size(153, 23);
            txtA.TabIndex = 8;
            // 
            // txtB
            // 
            txtB.Location = new Point(330, 161);
            txtB.Name = "txtB";
            txtB.Size = new Size(153, 23);
            txtB.TabIndex = 9;
            // 
            // txtC
            // 
            txtC.Location = new Point(330, 248);
            txtC.Name = "txtC";
            txtC.Size = new Size(153, 23);
            txtC.TabIndex = 10;
            // 
            // lblResp
            // 
            lblResp.BorderStyle = BorderStyle.Fixed3D;
            lblResp.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResp.Location = new Point(279, 286);
            lblResp.Name = "lblResp";
            lblResp.RightToLeft = RightToLeft.No;
            lblResp.Size = new Size(272, 220);
            lblResp.TabIndex = 15;
            lblResp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCalcu
            // 
            btnCalcu.Location = new Point(564, 133);
            btnCalcu.Name = "btnCalcu";
            btnCalcu.Size = new Size(88, 77);
            btnCalcu.TabIndex = 16;
            btnCalcu.Text = "Qual tipo";
            btnCalcu.UseVisualStyleBackColor = true;
            btnCalcu.Click += btnCalcu_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(800, 406);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(59, 50);
            btnReset.TabIndex = 17;
            btnReset.Text = "reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(802, 475);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(57, 45);
            btnExit.TabIndex = 18;
            btnExit.Text = "exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // triangulo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(887, 532);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalcu);
            Controls.Add(lblResp);
            Controls.Add(txtC);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(lblC);
            Controls.Add(lblB);
            Controls.Add(lblA);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "triangulo";
            Text = "triangulo";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblA;
        private MenuStrip menuStrip1;
        private Label lblB;
        private Label lblC;
        private TextBox txtA;
        private TextBox txtB;
        private TextBox txtC;
        private Label lblResp;
        private Button btnCalcu;
        private Button btnReset;
        private Button btnExit;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem calculadoraIMCToolStripMenuItem;
        private ToolStripMenuItem classificaçãoNataçãoToolStripMenuItem;
        private ToolStripMenuItem tipoTriânguloToolStripMenuItem;
        private ToolStripMenuItem calculoDeRaízesToolStripMenuItem;
    }
}