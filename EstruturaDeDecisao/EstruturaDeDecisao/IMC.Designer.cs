namespace EstruturaDeDecisao
{
    partial class IMC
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
            lblAltura = new Label();
            lblPeso = new Label();
            txtAltu = new TextBox();
            txtPeso = new TextBox();
            btnCalcu = new Button();
            btnReset = new Button();
            btnExit = new Button();
            lblResp = new Label();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            calculadoraIMCToolStripMenuItem = new ToolStripMenuItem();
            classificaçãoNataçãoToolStripMenuItem = new ToolStripMenuItem();
            tipoTriânguloToolStripMenuItem = new ToolStripMenuItem();
            calculoDeRaízesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblAltura
            // 
            lblAltura.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAltura.Location = new Point(357, 69);
            lblAltura.Name = "lblAltura";
            lblAltura.Size = new Size(189, 36);
            lblAltura.TabIndex = 3;
            lblAltura.Text = "Qual sua Altura??";
            lblAltura.Click += lblIdade_Click;
            // 
            // lblPeso
            // 
            lblPeso.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPeso.Location = new Point(357, 163);
            lblPeso.Name = "lblPeso";
            lblPeso.Size = new Size(189, 36);
            lblPeso.TabIndex = 4;
            lblPeso.Text = "Qual sua Peso??";
            // 
            // txtAltu
            // 
            txtAltu.Location = new Point(357, 108);
            txtAltu.Name = "txtAltu";
            txtAltu.Size = new Size(153, 23);
            txtAltu.TabIndex = 6;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(357, 202);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(153, 23);
            txtPeso.TabIndex = 7;
            // 
            // btnCalcu
            // 
            btnCalcu.Location = new Point(571, 148);
            btnCalcu.Name = "btnCalcu";
            btnCalcu.Size = new Size(88, 77);
            btnCalcu.TabIndex = 11;
            btnCalcu.Text = "Calcular";
            btnCalcu.UseVisualStyleBackColor = true;
            btnCalcu.Click += btnCalcu_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(829, 431);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(59, 50);
            btnReset.TabIndex = 12;
            btnReset.Text = "reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(829, 501);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(57, 45);
            btnExit.TabIndex = 13;
            btnExit.Text = "exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblResp
            // 
            lblResp.BorderStyle = BorderStyle.Fixed3D;
            lblResp.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResp.Location = new Point(305, 270);
            lblResp.Name = "lblResp";
            lblResp.RightToLeft = RightToLeft.No;
            lblResp.Size = new Size(272, 220);
            lblResp.TabIndex = 14;
            lblResp.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(923, 24);
            menuStrip1.TabIndex = 15;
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
            // IMC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(923, 558);
            Controls.Add(lblResp);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalcu);
            Controls.Add(txtPeso);
            Controls.Add(txtAltu);
            Controls.Add(lblPeso);
            Controls.Add(lblAltura);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "IMC";
            Text = "IMC";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAltura;
        private Label lblPeso;
        private TextBox txtAltu;
        private TextBox txtPeso;
        private Button btnCalcu;
        private Button btnReset;
        private Button btnExit;
        private Label lblResp;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem calculadoraIMCToolStripMenuItem;
        private ToolStripMenuItem classificaçãoNataçãoToolStripMenuItem;
        private ToolStripMenuItem tipoTriânguloToolStripMenuItem;
        private ToolStripMenuItem calculoDeRaízesToolStripMenuItem;
    }
}