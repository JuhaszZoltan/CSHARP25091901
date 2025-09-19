namespace BarlangokGUI
{
    partial class FrmBarlangok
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
            lblUI001 = new Label();
            btnBarlangKeresese = new Button();
            txtHosszusag = new TextBox();
            lblUI002 = new Label();
            lblUI003 = new Label();
            lblUI004 = new Label();
            btnAdatokMentese = new Button();
            txtAzonosito = new TextBox();
            txtMelyseg = new TextBox();
            lblBarlangNeve = new Label();
            SuspendLayout();
            // 
            // lblUI001
            // 
            lblUI001.AutoSize = true;
            lblUI001.Location = new Point(48, 35);
            lblUI001.Name = "lblUI001";
            lblUI001.Size = new Size(105, 28);
            lblUI001.TabIndex = 0;
            lblUI001.Text = "Azonosító:";
            // 
            // btnBarlangKeresese
            // 
            btnBarlangKeresese.Location = new Point(319, 24);
            btnBarlangKeresese.Name = "btnBarlangKeresese";
            btnBarlangKeresese.Size = new Size(224, 51);
            btnBarlangKeresese.TabIndex = 2;
            btnBarlangKeresese.Text = "Barlang keresése";
            btnBarlangKeresese.UseVisualStyleBackColor = true;
            // 
            // txtHosszusag
            // 
            txtHosszusag.Enabled = false;
            txtHosszusag.Location = new Point(162, 194);
            txtHosszusag.Name = "txtHosszusag";
            txtHosszusag.Size = new Size(125, 34);
            txtHosszusag.TabIndex = 3;
            // 
            // lblUI002
            // 
            lblUI002.AutoSize = true;
            lblUI002.Location = new Point(48, 116);
            lblUI002.Name = "lblUI002";
            lblUI002.Size = new Size(128, 28);
            lblUI002.TabIndex = 0;
            lblUI002.Text = "Barlang neve:";
            // 
            // lblUI003
            // 
            lblUI003.AutoSize = true;
            lblUI003.Location = new Point(48, 197);
            lblUI003.Name = "lblUI003";
            lblUI003.Size = new Size(108, 28);
            lblUI003.TabIndex = 0;
            lblUI003.Text = "Hosszúság:";
            // 
            // lblUI004
            // 
            lblUI004.AutoSize = true;
            lblUI004.Location = new Point(48, 278);
            lblUI004.Name = "lblUI004";
            lblUI004.Size = new Size(89, 28);
            lblUI004.TabIndex = 0;
            lblUI004.Text = "Mélység:";
            // 
            // btnAdatokMentese
            // 
            btnAdatokMentese.Enabled = false;
            btnAdatokMentese.Location = new Point(319, 230);
            btnAdatokMentese.Name = "btnAdatokMentese";
            btnAdatokMentese.Size = new Size(224, 51);
            btnAdatokMentese.TabIndex = 5;
            btnAdatokMentese.Text = "Adatok mentése";
            btnAdatokMentese.UseVisualStyleBackColor = true;
            // 
            // txtAzonosito
            // 
            txtAzonosito.Location = new Point(162, 32);
            txtAzonosito.Name = "txtAzonosito";
            txtAzonosito.Size = new Size(125, 34);
            txtAzonosito.TabIndex = 1;
            // 
            // txtMelyseg
            // 
            txtMelyseg.Enabled = false;
            txtMelyseg.Location = new Point(162, 275);
            txtMelyseg.Name = "txtMelyseg";
            txtMelyseg.Size = new Size(125, 34);
            txtMelyseg.TabIndex = 4;
            // 
            // lblBarlangNeve
            // 
            lblBarlangNeve.AutoSize = true;
            lblBarlangNeve.Location = new Point(182, 116);
            lblBarlangNeve.Name = "lblBarlangNeve";
            lblBarlangNeve.Size = new Size(0, 28);
            lblBarlangNeve.TabIndex = 0;
            // 
            // FrmBarlangok
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 353);
            Controls.Add(lblBarlangNeve);
            Controls.Add(txtAzonosito);
            Controls.Add(txtMelyseg);
            Controls.Add(txtHosszusag);
            Controls.Add(btnAdatokMentese);
            Controls.Add(btnBarlangKeresese);
            Controls.Add(lblUI004);
            Controls.Add(lblUI003);
            Controls.Add(lblUI002);
            Controls.Add(lblUI001);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            MaximizeBox = false;
            MaximumSize = new Size(600, 400);
            MinimumSize = new Size(600, 400);
            Name = "FrmBarlangok";
            Text = "Barlangok";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUI001;
        private Button btnBarlangKeresese;
        private TextBox txtHosszusag;
        private Label lblUI002;
        private Label lblUI003;
        private Label lblUI004;
        private Button btnAdatokMentese;
        private TextBox txtAzonosito;
        private TextBox txtMelyseg;
        private Label lblBarlangNeve;
    }
}
