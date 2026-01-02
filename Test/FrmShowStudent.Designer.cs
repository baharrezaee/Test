namespace Test
{
    partial class FrmShowStudent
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
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnremove = new System.Windows.Forms.Button();
            this.btnedit = new System.Windows.Forms.Button();
            this.btngetall = new System.Windows.Forms.Button();
            this.studentdgv = new System.Windows.Forms.DataGridView();
            this.clnname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnlastname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnnationcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colgender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colgrade = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnstucode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentdgv)).BeginInit();
            this.SuspendLayout();
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 450);
            this.splitter1.TabIndex = 0;
            this.splitter1.TabStop = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.button1);
            this.splitContainer1.Panel1.Controls.Add(this.txtsearch);
            this.splitContainer1.Panel1.Controls.Add(this.btnadd);
            this.splitContainer1.Panel1.Controls.Add(this.btnremove);
            this.splitContainer1.Panel1.Controls.Add(this.btnedit);
            this.splitContainer1.Panel1.Controls.Add(this.btngetall);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.studentdgv);
            this.splitContainer1.Size = new System.Drawing.Size(938, 450);
            this.splitContainer1.SplitterDistance = 304;
            this.splitContainer1.TabIndex = 1;
            // 
            // btnadd
            // 
            this.btnadd.AutoSize = true;
            this.btnadd.Location = new System.Drawing.Point(98, 142);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(98, 51);
            this.btnadd.TabIndex = 5;
            this.btnadd.Text = "ثبت جدید";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // btnremove
            // 
            this.btnremove.AutoSize = true;
            this.btnremove.Location = new System.Drawing.Point(98, 222);
            this.btnremove.Name = "btnremove";
            this.btnremove.Size = new System.Drawing.Size(98, 51);
            this.btnremove.TabIndex = 4;
            this.btnremove.Text = "حذف";
            this.btnremove.UseVisualStyleBackColor = true;
            this.btnremove.Click += new System.EventHandler(this.btnremove_Click);
            // 
            // btnedit
            // 
            this.btnedit.AutoSize = true;
            this.btnedit.Location = new System.Drawing.Point(98, 296);
            this.btnedit.Name = "btnedit";
            this.btnedit.Size = new System.Drawing.Size(98, 51);
            this.btnedit.TabIndex = 3;
            this.btnedit.Text = "به روزرسانی";
            this.btnedit.UseVisualStyleBackColor = true;
            this.btnedit.Click += new System.EventHandler(this.btnedit_Click);
            // 
            // btngetall
            // 
            this.btngetall.AutoSize = true;
            this.btngetall.Location = new System.Drawing.Point(98, 373);
            this.btngetall.Name = "btngetall";
            this.btngetall.Size = new System.Drawing.Size(98, 51);
            this.btngetall.TabIndex = 2;
            this.btngetall.Text = "نمایش";
            this.btngetall.UseVisualStyleBackColor = true;
            this.btngetall.Click += new System.EventHandler(this.btngetall_Click);
            // 
            // studentdgv
            // 
            this.studentdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.studentdgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnname,
            this.clnlastname,
            this.clnnationcode,
            this.colgender,
            this.colgrade,
            this.clnstucode});
            this.studentdgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentdgv.Location = new System.Drawing.Point(0, 0);
            this.studentdgv.Name = "studentdgv";
            this.studentdgv.RowHeadersWidth = 62;
            this.studentdgv.RowTemplate.Height = 28;
            this.studentdgv.Size = new System.Drawing.Size(630, 450);
            this.studentdgv.TabIndex = 0;
            // 
            // clnname
            // 
            this.clnname.DataPropertyName = "Name";
            this.clnname.HeaderText = "نام";
            this.clnname.MinimumWidth = 8;
            this.clnname.Name = "clnname";
            this.clnname.Width = 150;
            // 
            // clnlastname
            // 
            this.clnlastname.DataPropertyName = "LastName";
            this.clnlastname.HeaderText = "نام خانوادگی";
            this.clnlastname.MinimumWidth = 8;
            this.clnlastname.Name = "clnlastname";
            this.clnlastname.Width = 150;
            // 
            // clnnationcode
            // 
            this.clnnationcode.DataPropertyName = "CodeNationality";
            this.clnnationcode.HeaderText = "کدملی";
            this.clnnationcode.MinimumWidth = 8;
            this.clnnationcode.Name = "clnnationcode";
            this.clnnationcode.Width = 150;
            // 
            // colgender
            // 
            this.colgender.DataPropertyName = "Gender";
            this.colgender.HeaderText = "جنسیت";
            this.colgender.MinimumWidth = 8;
            this.colgender.Name = "colgender";
            this.colgender.Width = 150;
            // 
            // colgrade
            // 
            this.colgrade.DataPropertyName = "Grade";
            this.colgrade.HeaderText = "مقطع";
            this.colgrade.MinimumWidth = 8;
            this.colgrade.Name = "colgrade";
            this.colgrade.Width = 150;
            // 
            // clnstucode
            // 
            this.clnstucode.DataPropertyName = "StudentCode";
            this.clnstucode.HeaderText = "کد دانش آموزی";
            this.clnstucode.MinimumWidth = 8;
            this.clnstucode.Name = "clnstucode";
            this.clnstucode.Width = 150;
            // 
            // txtsearch
            // 
            this.txtsearch.Location = new System.Drawing.Point(108, 26);
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Size = new System.Drawing.Size(100, 26);
            this.txtsearch.TabIndex = 1;
            this.txtsearch.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(18, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(69, 94);
            this.button1.TabIndex = 1;
            this.button1.Text = "جستوجوبرا اساس کد دانش آموزی";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // FrmShowStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(941, 450);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.splitter1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmShowStudent";
            this.Text = "FrmShowStudent";
            this.Load += new System.EventHandler(this.FrmShowStudent_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.studentdgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnremove;
        private System.Windows.Forms.Button btnedit;
        private System.Windows.Forms.Button btngetall;
        private System.Windows.Forms.DataGridView studentdgv;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnname;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnlastname;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnnationcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colgender;
        private System.Windows.Forms.DataGridViewTextBoxColumn colgrade;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnstucode;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtsearch;
    }
}