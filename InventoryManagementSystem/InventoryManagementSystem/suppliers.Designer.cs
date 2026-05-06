namespace InventoryManagementSystem
{
    partial class suppliers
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
            this.ssearchtxtbox = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.companytxtbox = new System.Windows.Forms.TextBox();
            this.addresstxtbox = new System.Windows.Forms.TextBox();
            this.snametxtbox = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnsclear = new System.Windows.Forms.Button();
            this.btnsdelete = new System.Windows.Forms.Button();
            this.btnsedit = new System.Windows.Forms.Button();
            this.btnsadd = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView2s = new System.Windows.Forms.DataGridView();
            this.contacttxtbox = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2s)).BeginInit();
            this.SuspendLayout();
            // 
            // ssearchtxtbox
            // 
            this.ssearchtxtbox.Location = new System.Drawing.Point(543, 50);
            this.ssearchtxtbox.Name = "ssearchtxtbox";
            this.ssearchtxtbox.Size = new System.Drawing.Size(100, 20);
            this.ssearchtxtbox.TabIndex = 35;
            this.ssearchtxtbox.TextChanged += new System.EventHandler(this.ssearchtxtbox_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(460, 49);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 21);
            this.label7.TabIndex = 34;
            this.label7.Text = "Search";
            // 
            // companytxtbox
            // 
            this.companytxtbox.Location = new System.Drawing.Point(155, 256);
            this.companytxtbox.Name = "companytxtbox";
            this.companytxtbox.Size = new System.Drawing.Size(100, 20);
            this.companytxtbox.TabIndex = 33;
            // 
            // addresstxtbox
            // 
            this.addresstxtbox.Location = new System.Drawing.Point(155, 222);
            this.addresstxtbox.Multiline = true;
            this.addresstxtbox.Name = "addresstxtbox";
            this.addresstxtbox.Size = new System.Drawing.Size(100, 20);
            this.addresstxtbox.TabIndex = 32;
            // 
            // snametxtbox
            // 
            this.snametxtbox.Location = new System.Drawing.Point(155, 154);
            this.snametxtbox.Name = "snametxtbox";
            this.snametxtbox.Size = new System.Drawing.Size(100, 20);
            this.snametxtbox.TabIndex = 30;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(155, 118);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 29;
            // 
            // btnsclear
            // 
            this.btnsclear.BackColor = System.Drawing.Color.Gray;
            this.btnsclear.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsclear.Location = new System.Drawing.Point(263, 320);
            this.btnsclear.Name = "btnsclear";
            this.btnsclear.Size = new System.Drawing.Size(79, 34);
            this.btnsclear.TabIndex = 28;
            this.btnsclear.Text = "Clear";
            this.btnsclear.UseVisualStyleBackColor = false;
            this.btnsclear.Click += new System.EventHandler(this.btnsclear_Click);
            // 
            // btnsdelete
            // 
            this.btnsdelete.BackColor = System.Drawing.Color.Red;
            this.btnsdelete.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsdelete.Location = new System.Drawing.Point(178, 320);
            this.btnsdelete.Name = "btnsdelete";
            this.btnsdelete.Size = new System.Drawing.Size(79, 34);
            this.btnsdelete.TabIndex = 27;
            this.btnsdelete.Text = "Delete";
            this.btnsdelete.UseVisualStyleBackColor = false;
            this.btnsdelete.Click += new System.EventHandler(this.btnsdelete_Click);
            // 
            // btnsedit
            // 
            this.btnsedit.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnsedit.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsedit.Location = new System.Drawing.Point(94, 320);
            this.btnsedit.Name = "btnsedit";
            this.btnsedit.Size = new System.Drawing.Size(78, 34);
            this.btnsedit.TabIndex = 26;
            this.btnsedit.Text = "Edit";
            this.btnsedit.UseVisualStyleBackColor = false;
            this.btnsedit.Click += new System.EventHandler(this.btnsedit_Click);
            // 
            // btnsadd
            // 
            this.btnsadd.BackColor = System.Drawing.Color.LimeGreen;
            this.btnsadd.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsadd.Location = new System.Drawing.Point(9, 320);
            this.btnsadd.Name = "btnsadd";
            this.btnsadd.Size = new System.Drawing.Size(79, 34);
            this.btnsadd.TabIndex = 25;
            this.btnsadd.Text = "Add";
            this.btnsadd.UseVisualStyleBackColor = false;
            this.btnsadd.Click += new System.EventHandler(this.btnsadd_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(15, 254);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 21);
            this.label6.TabIndex = 24;
            this.label6.Text = "Company Name";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(15, 221);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 21);
            this.label5.TabIndex = 23;
            this.label5.Text = "Address";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 188);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 21);
            this.label4.TabIndex = 22;
            this.label4.Text = "Contact Number";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 21);
            this.label3.TabIndex = 21;
            this.label3.Text = "Supplier Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 117);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 21);
            this.label2.TabIndex = 20;
            this.label2.Text = "Supplier ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(287, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 31);
            this.label1.TabIndex = 19;
            this.label1.Text = "SUPPLIERS";
            // 
            // dataGridView2s
            // 
            this.dataGridView2s.AllowUserToAddRows = false;
            this.dataGridView2s.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView2s.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView2s.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2s.Location = new System.Drawing.Point(358, 82);
            this.dataGridView2s.Name = "dataGridView2s";
            this.dataGridView2s.ReadOnly = true;
            this.dataGridView2s.Size = new System.Drawing.Size(433, 358);
            this.dataGridView2s.TabIndex = 18;
            this.dataGridView2s.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2s_CellClick);
            // 
            // contacttxtbox
            // 
            this.contacttxtbox.Location = new System.Drawing.Point(155, 188);
            this.contacttxtbox.Name = "contacttxtbox";
            this.contacttxtbox.Size = new System.Drawing.Size(100, 20);
            this.contacttxtbox.TabIndex = 36;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 11);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(36, 22);
            this.button1.TabIndex = 37;
            this.button1.Text = "<<<";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(752, 11);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(36, 22);
            this.button2.TabIndex = 38;
            this.button2.Text = ">>>";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // suppliers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.contacttxtbox);
            this.Controls.Add(this.ssearchtxtbox);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.companytxtbox);
            this.Controls.Add(this.addresstxtbox);
            this.Controls.Add(this.snametxtbox);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnsclear);
            this.Controls.Add(this.btnsdelete);
            this.Controls.Add(this.btnsedit);
            this.Controls.Add(this.btnsadd);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView2s);
            this.Name = "suppliers";
            this.Text = "supplier";
            this.Load += new System.EventHandler(this.suppliers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2s)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox ssearchtxtbox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox companytxtbox;
        private System.Windows.Forms.TextBox addresstxtbox;
        private System.Windows.Forms.TextBox snametxtbox;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnsclear;
        private System.Windows.Forms.Button btnsdelete;
        private System.Windows.Forms.Button btnsedit;
        private System.Windows.Forms.Button btnsadd;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView2s;
        private System.Windows.Forms.TextBox contacttxtbox;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}