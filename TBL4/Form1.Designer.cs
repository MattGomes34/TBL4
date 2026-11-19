using System.Reflection.Emit;

namespace TBL4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTopo1 = new Panel();
            panel2 = new Panel();
            buttonClose = new Button();
            panelLeft1 = new Panel();
            panel1 = new Panel();
            label1 = new System.Windows.Forms.Label();
            panelMenu = new Panel();
            panelConteudo = new Panel();
            buttonClientes = new Button();
            buttonProd = new Button();
            buttonVendas = new Button();
            buttonForn = new Button();
            panelForms = new Panel();
            panelTopo1.SuspendLayout();
            panelMenu.SuspendLayout();
            panelConteudo.SuspendLayout();
            SuspendLayout();
            // 
            // panelTopo1
            // 
            panelTopo1.BackColor = Color.Navy;
            panelTopo1.Controls.Add(panel2);
            panelTopo1.Controls.Add(buttonClose);
            panelTopo1.Controls.Add(panelLeft1);
            panelTopo1.Controls.Add(panel1);
            panelTopo1.Controls.Add(label1);
            panelTopo1.Dock = DockStyle.Top;
            panelTopo1.Location = new Point(0, 0);
            panelTopo1.Name = "panelTopo1";
            panelTopo1.Size = new Size(884, 140);
            panelTopo1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Cyan;
            panel2.BackgroundImageLayout = ImageLayout.None;
            panel2.Location = new Point(3, 141);
            panel2.Name = "panel2";
            panel2.Size = new Size(163, 307);
            panel2.TabIndex = 1;
            // 
            // buttonClose
            // 
            buttonClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClose.FlatAppearance.BorderSize = 0;
            buttonClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            buttonClose.FlatAppearance.MouseOverBackColor = Color.Red;
            buttonClose.FlatStyle = FlatStyle.Flat;
            buttonClose.Location = new Point(841, 3);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(40, 40);
            buttonClose.TabIndex = 1;
            buttonClose.Text = "X";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // panelLeft1
            // 
            panelLeft1.BackColor = SystemColors.ControlDark;
            panelLeft1.Location = new Point(0, 141);
            panelLeft1.Name = "panelLeft1";
            panelLeft1.Size = new Size(200, 100);
            panelLeft1.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Cyan;
            panel1.Location = new Point(0, 141);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 310);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(169, 37);
            label1.TabIndex = 0;
            label1.Text = "Meu Sistema";
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.Cyan;
            panelMenu.Controls.Add(panelConteudo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 140);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(167, 609);
            panelMenu.TabIndex = 2;
            // 
            // panelConteudo
            // 
            panelConteudo.BackColor = Color.Red;
            panelConteudo.Controls.Add(buttonForn);
            panelConteudo.Controls.Add(buttonVendas);
            panelConteudo.Controls.Add(buttonProd);
            panelConteudo.Controls.Add(buttonClientes);
            panelConteudo.Dock = DockStyle.Fill;
            panelConteudo.ForeColor = SystemColors.ControlText;
            panelConteudo.Location = new Point(0, 0);
            panelConteudo.Name = "panelConteudo";
            panelConteudo.Size = new Size(167, 609);
            panelConteudo.TabIndex = 3;
            // 
            // buttonClientes
            // 
            buttonClientes.FlatAppearance.BorderSize = 0;
            buttonClientes.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            buttonClientes.FlatStyle = FlatStyle.Flat;
            buttonClientes.ForeColor = Color.White;
            buttonClientes.Location = new Point(1, 0);
            buttonClientes.Name = "buttonClientes";
            buttonClientes.Size = new Size(165, 44);
            buttonClientes.TabIndex = 3;
            buttonClientes.Text = "Clientes";
            buttonClientes.UseVisualStyleBackColor = true;
            
            // 
            // buttonProd
            // 
            buttonProd.FlatAppearance.BorderSize = 0;
            buttonProd.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            buttonProd.FlatStyle = FlatStyle.Flat;
            buttonProd.ForeColor = Color.White;
            buttonProd.Location = new Point(1, 50);
            buttonProd.Name = "buttonProd";
            buttonProd.Size = new Size(165, 44);
            buttonProd.TabIndex = 4;
            buttonProd.Text = "Produtos";
            buttonProd.UseVisualStyleBackColor = true;
            
            // 
            // buttonVendas
            // 
            buttonVendas.FlatAppearance.BorderSize = 0;
            buttonVendas.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            buttonVendas.FlatStyle = FlatStyle.Flat;
            buttonVendas.ForeColor = Color.White;
            buttonVendas.Location = new Point(3, 107);
            buttonVendas.Name = "buttonVendas";
            buttonVendas.Size = new Size(165, 44);
            buttonVendas.TabIndex = 5;
            buttonVendas.Text = "Vendas";
            buttonVendas.UseVisualStyleBackColor = true;
          
            // 
            // buttonForn
            // 
            buttonForn.FlatAppearance.BorderSize = 0;
            buttonForn.FlatAppearance.MouseOverBackColor = Color.Goldenrod;
            buttonForn.FlatStyle = FlatStyle.Flat;
            buttonForn.ForeColor = Color.White;
            buttonForn.Location = new Point(2, 157);
            buttonForn.Name = "buttonForn";
            buttonForn.Size = new Size(165, 44);
            buttonForn.TabIndex = 6;
            buttonForn.Text = "Fornecedor";
            buttonForn.UseVisualStyleBackColor = true;
          
            // 
            // panelForms
            // 
            panelForms.BackColor = Color.WhiteSmoke;
            panelForms.Dock = DockStyle.Fill;
            panelForms.Location = new Point(167, 140);
            panelForms.Name = "panelForms";
            panelForms.Size = new Size(717, 609);
            panelForms.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 749);
            Controls.Add(panelForms);
            Controls.Add(panelMenu);
            Controls.Add(panelTopo1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panelTopo1.ResumeLayout(false);
            panelTopo1.PerformLayout();
            panelMenu.ResumeLayout(false);
            panelConteudo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTopo1;
        private System.Windows.Forms.Label label1;
        private Button buttonClose;
        private Panel panel1;
        private Panel panelLeft1;
        private Panel panel2;
        private Panel panelMenu;
        private Panel panelConteudo;
        private Panel panelForms;
        private Button buttonClientes;
        private Button buttonForn;
        private Button buttonProd;
        private Button buttonVendas;
    }
}