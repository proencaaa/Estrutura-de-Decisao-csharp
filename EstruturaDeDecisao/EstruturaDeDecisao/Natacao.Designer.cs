namespace EstruturaDeDecisao
{
    partial class Natacao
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
            lblIdade = new Label();
            txtIdade = new TextBox();
            lblResp = new Label();
            btnCalcu = new Button();
            btnReset = new Button();
            btnExit = new Button();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            calculadoraDeIMCToolStripMenuItem = new ToolStripMenuItem();
            classificaçãoNatacãoToolStripMenuItem = new ToolStripMenuItem();
            tipoTriânguloToolStripMenuItem = new ToolStripMenuItem();
            calculoDeRaízesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblIdade
            // 
            lblIdade.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIdade.Location = new Point(321, 118);
            lblIdade.Name = "lblIdade";
            lblIdade.Size = new Size(189, 36);
            lblIdade.TabIndex = 2;
            lblIdade.Text = "Qual sua Idade??";
            // 
            // txtIdade
            // 
            txtIdade.Location = new Point(321, 179);
            txtIdade.Name = "txtIdade";
            txtIdade.Size = new Size(153, 23);
            txtIdade.TabIndex = 5;
            // 
            // lblResp
            // 
            lblResp.BorderStyle = BorderStyle.Fixed3D;
            lblResp.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResp.Location = new Point(266, 267);
            lblResp.Name = "lblResp";
            lblResp.RightToLeft = RightToLeft.No;
            lblResp.Size = new Size(272, 220);
            lblResp.TabIndex = 9;
            lblResp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCalcu
            // 
            btnCalcu.Location = new Point(591, 151);
            btnCalcu.Name = "btnCalcu";
            btnCalcu.Size = new Size(88, 77);
            btnCalcu.TabIndex = 10;
            btnCalcu.Text = "Classificação";
            btnCalcu.UseVisualStyleBackColor = true;
            btnCalcu.Click += btnCalcu_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(759, 396);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(59, 50);
            btnReset.TabIndex = 11;
            btnReset.Text = "reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(761, 466);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(57, 45);
            btnExit.TabIndex = 12;
            btnExit.Text = "exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(855, 24);
            menuStrip1.TabIndex = 13;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { calculadoraDeIMCToolStripMenuItem, classificaçãoNatacãoToolStripMenuItem, tipoTriânguloToolStripMenuItem, calculoDeRaízesToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // calculadoraDeIMCToolStripMenuItem
            // 
            calculadoraDeIMCToolStripMenuItem.Name = "calculadoraDeIMCToolStripMenuItem";
            calculadoraDeIMCToolStripMenuItem.Size = new Size(189, 22);
            calculadoraDeIMCToolStripMenuItem.Text = "Calculadora de IMC";
            calculadoraDeIMCToolStripMenuItem.Click += calculadoraDeIMCToolStripMenuItem_Click;
            // 
            // classificaçãoNatacãoToolStripMenuItem
            // 
            classificaçãoNatacãoToolStripMenuItem.Name = "classificaçãoNatacãoToolStripMenuItem";
            classificaçãoNatacãoToolStripMenuItem.Size = new Size(189, 22);
            classificaçãoNatacãoToolStripMenuItem.Text = "Classificação Natacão";
            classificaçãoNatacãoToolStripMenuItem.Click += classificaçãoNatacãoToolStripMenuItem_Click;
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
            // Natacao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(855, 541);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalcu);
            Controls.Add(lblResp);
            Controls.Add(txtIdade);
            Controls.Add(lblIdade);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Natacao";
            Text = "Natacao";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIdade;
        private TextBox txtIdade;
        private Label lblResp;
        private Button btnCalcu;
        private Button btnReset;
        private Button btnExit;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem calculadoraDeIMCToolStripMenuItem;
        private ToolStripMenuItem classificaçãoNatacãoToolStripMenuItem;
        private ToolStripMenuItem tipoTriânguloToolStripMenuItem;
        private ToolStripMenuItem calculoDeRaízesToolStripMenuItem;
    }
}