namespace Test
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnadd = new System.Windows.Forms.Button();
            this.pnl = new System.Windows.Forms.Panel();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtLastname = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnremove = new System.Windows.Forms.Button();
            this.btnchange = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdbwoman = new System.Windows.Forms.RadioButton();
            this.rdbman = new System.Windows.Forms.RadioButton();
            this.rdbprefer = new System.Windows.Forms.RadioButton();
            this.clnname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnnationality = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnlastname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clngender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblid = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnl.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeight = 34;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnname,
            this.clnnationality,
            this.clnlastname,
            this.clngender,
            this.clnid});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dataGridView1.Location = new System.Drawing.Point(0, 168);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(800, 368);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(654, 59);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(122, 43);
            this.btnadd.TabIndex = 1;
            this.btnadd.Text = "اضافه کردن فرد";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.button1_Click);
            // 
            // pnl
            // 
            this.pnl.Controls.Add(this.label5);
            this.pnl.Controls.Add(this.lblid);
            this.pnl.Controls.Add(this.btnupdate);
            this.pnl.Controls.Add(this.btnsave);
            this.pnl.Controls.Add(this.label4);
            this.pnl.Controls.Add(this.label3);
            this.pnl.Controls.Add(this.label2);
            this.pnl.Controls.Add(this.label1);
            this.pnl.Controls.Add(this.txtCode);
            this.pnl.Controls.Add(this.txtLastname);
            this.pnl.Controls.Add(this.txtName);
            this.pnl.Location = new System.Drawing.Point(12, 14);
            this.pnl.Name = "pnl";
            this.pnl.Size = new System.Drawing.Size(610, 148);
            this.pnl.TabIndex = 2;
            this.pnl.Visible = false;
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(160, 85);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(136, 44);
            this.btnupdate.TabIndex = 9;
            this.btnupdate.Text = "UPDATE";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Visible = false;
            this.btnupdate.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(18, 85);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(136, 44);
            this.btnsave.TabIndex = 5;
            this.btnsave.Text = "ADD";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(499, 57);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(94, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "نام خانوادگی";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(238, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "جنسیت";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(512, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "کدملی";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(521, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "نام";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode.Location = new System.Drawing.Point(314, 103);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(172, 30);
            this.txtCode.TabIndex = 2;
            this.txtCode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCode_KeyPress);
            // 
            // txtLastname
            // 
            this.txtLastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastname.Location = new System.Drawing.Point(313, 54);
            this.txtLastname.Name = "txtLastname";
            this.txtLastname.Size = new System.Drawing.Size(172, 30);
            this.txtLastname.TabIndex = 1;
            this.txtLastname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLastname_KeyPress);
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(313, 7);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(172, 30);
            this.txtName.TabIndex = 0;
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // btnremove
            // 
            this.btnremove.Location = new System.Drawing.Point(654, 109);
            this.btnremove.Name = "btnremove";
            this.btnremove.Size = new System.Drawing.Size(122, 43);
            this.btnremove.TabIndex = 3;
            this.btnremove.Text = "حذف کردن فرد";
            this.btnremove.UseVisualStyleBackColor = true;
            this.btnremove.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnchange
            // 
            this.btnchange.Location = new System.Drawing.Point(654, 6);
            this.btnchange.Name = "btnchange";
            this.btnchange.Size = new System.Drawing.Size(122, 45);
            this.btnchange.TabIndex = 4;
            this.btnchange.Text = "ویزایش کردن";
            this.btnchange.UseVisualStyleBackColor = true;
            this.btnchange.Click += new System.EventHandler(this.button2_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdbprefer);
            this.panel1.Controls.Add(this.rdbman);
            this.panel1.Controls.Add(this.rdbwoman);
            this.panel1.Location = new System.Drawing.Point(30, 26);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(214, 67);
            this.panel1.TabIndex = 4;
            this.panel1.Visible = false;
            // 
            // rdbwoman
            // 
            this.rdbwoman.AutoSize = true;
            this.rdbwoman.Location = new System.Drawing.Point(13, 3);
            this.rdbwoman.Name = "rdbwoman";
            this.rdbwoman.Size = new System.Drawing.Size(50, 24);
            this.rdbwoman.TabIndex = 6;
            this.rdbwoman.Text = "زن";
            this.rdbwoman.UseVisualStyleBackColor = true;
            // 
            // rdbman
            // 
            this.rdbman.AutoSize = true;
            this.rdbman.Location = new System.Drawing.Point(13, 33);
            this.rdbman.Name = "rdbman";
            this.rdbman.Size = new System.Drawing.Size(52, 24);
            this.rdbman.TabIndex = 7;
            this.rdbman.Text = "مرد";
            this.rdbman.UseVisualStyleBackColor = true;
            // 
            // rdbprefer
            // 
            this.rdbprefer.AutoSize = true;
            this.rdbprefer.Checked = true;
            this.rdbprefer.Location = new System.Drawing.Point(80, 24);
            this.rdbprefer.Name = "rdbprefer";
            this.rdbprefer.Size = new System.Drawing.Size(127, 24);
            this.rdbprefer.TabIndex = 8;
            this.rdbprefer.TabStop = true;
            this.rdbprefer.Text = "ترحیج میدهم نگویم";
            this.rdbprefer.UseVisualStyleBackColor = true;
            // 
            // clnname
            // 
            this.clnname.DataPropertyName = "Name";
            this.clnname.HeaderText = "نام";
            this.clnname.MinimumWidth = 8;
            this.clnname.Name = "clnname";
            this.clnname.Width = 150;
            // 
            // clnnationality
            // 
            this.clnnationality.DataPropertyName = "CodeNationality";
            this.clnnationality.HeaderText = "کدملی";
            this.clnnationality.MinimumWidth = 8;
            this.clnnationality.Name = "clnnationality";
            this.clnnationality.Width = 150;
            // 
            // clnlastname
            // 
            this.clnlastname.DataPropertyName = "LastName";
            this.clnlastname.HeaderText = "نام خانوادگی";
            this.clnlastname.MinimumWidth = 8;
            this.clnlastname.Name = "clnlastname";
            this.clnlastname.Width = 150;
            // 
            // clngender
            // 
            this.clngender.DataPropertyName = "Gender";
            this.clngender.HeaderText = "جنسیت";
            this.clngender.MinimumWidth = 8;
            this.clngender.Name = "clngender";
            this.clngender.Width = 150;
            // 
            // clnid
            // 
            this.clnid.DataPropertyName = "Id";
            this.clnid.HeaderText = "ردیف";
            this.clnid.MinimumWidth = 8;
            this.clnid.Name = "clnid";
            this.clnid.Width = 150;
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Location = new System.Drawing.Point(572, 30);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(14, 20);
            this.lblid.TabIndex = 10;
            this.lblid.Text = "-";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(561, 7);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 20);
            this.label5.TabIndex = 11;
            this.label5.Text = "ردیف";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 536);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnchange);
            this.Controls.Add(this.btnremove);
            this.Controls.Add(this.pnl);
            this.Controls.Add(this.btnadd);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnl.ResumeLayout(false);
            this.pnl.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Panel pnl;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.TextBox txtLastname;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button btnremove;
        private System.Windows.Forms.Button btnchange;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdbman;
        private System.Windows.Forms.RadioButton rdbwoman;
        private System.Windows.Forms.RadioButton rdbprefer;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnname;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnnationality;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnlastname;
        private System.Windows.Forms.DataGridViewTextBoxColumn clngender;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnid;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblid;
    }
}

