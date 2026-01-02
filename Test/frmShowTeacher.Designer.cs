namespace Test
{
    partial class frmShowTeacher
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnadd = new System.Windows.Forms.Button();
            this.btnremove = new System.Windows.Forms.Button();
            this.btnedit = new System.Windows.Forms.Button();
            this.btngetall = new System.Windows.Forms.Button();
            this.Teacherdgv = new System.Windows.Forms.DataGridView();
            this.clnname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnlastname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnnationcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clngender = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnaddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clncourse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnmobile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.splitter1 = new System.Windows.Forms.Splitter();
            this.button1 = new System.Windows.Forms.Button();
            this.txtsearch = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Teacherdgv)).BeginInit();
            this.SuspendLayout();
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
            this.splitContainer1.Panel2.Controls.Add(this.Teacherdgv);
            this.splitContainer1.Size = new System.Drawing.Size(797, 450);
            this.splitContainer1.SplitterDistance = 258;
            this.splitContainer1.TabIndex = 3;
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
            // Teacherdgv
            // 
            this.Teacherdgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Teacherdgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnname,
            this.clnlastname,
            this.clnnationcode,
            this.clngender,
            this.clnaddress,
            this.clncourse,
            this.clnmobile});
            this.Teacherdgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Teacherdgv.Location = new System.Drawing.Point(0, 0);
            this.Teacherdgv.Name = "Teacherdgv";
            this.Teacherdgv.RowHeadersWidth = 62;
            this.Teacherdgv.RowTemplate.Height = 28;
            this.Teacherdgv.Size = new System.Drawing.Size(535, 450);
            this.Teacherdgv.TabIndex = 0;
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
            // clngender
            // 
            this.clngender.DataPropertyName = "Gender";
            this.clngender.HeaderText = "جنسیت";
            this.clngender.MinimumWidth = 8;
            this.clngender.Name = "clngender";
            this.clngender.Width = 150;
            // 
            // clnaddress
            // 
            this.clnaddress.HeaderText = "ادرس";
            this.clnaddress.MinimumWidth = 8;
            this.clnaddress.Name = "clnaddress";
            this.clnaddress.Width = 150;
            // 
            // clncourse
            // 
            this.clncourse.DataPropertyName = "Grade";
            this.clncourse.HeaderText = "رشته";
            this.clncourse.MinimumWidth = 8;
            this.clncourse.Name = "clncourse";
            this.clncourse.Width = 150;
            // 
            // clnmobile
            // 
            this.clnmobile.DataPropertyName = "StudentCode";
            this.clnmobile.HeaderText = "موبایل";
            this.clnmobile.MinimumWidth = 8;
            this.clnmobile.Name = "clnmobile";
            this.clnmobile.Width = 150;
            // 
            // splitter1
            // 
            this.splitter1.Location = new System.Drawing.Point(0, 0);
            this.splitter1.Name = "splitter1";
            this.splitter1.Size = new System.Drawing.Size(3, 450);
            this.splitter1.TabIndex = 2;
            this.splitter1.TabStop = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(8, 17);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(69, 94);
            this.button1.TabIndex = 6;
            this.button1.Text = "جستوجو بر اساس موبایل";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtsearch
            // 
            this.txtsearch.Location = new System.Drawing.Point(98, 31);
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Size = new System.Drawing.Size(100, 26);
            this.txtsearch.TabIndex = 7;
            // 
            // frmShowTeacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.splitter1);
            this.Name = "frmShowTeacher";
            this.Text = "frmShowTeacher";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Teacherdgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button btnremove;
        private System.Windows.Forms.Button btnedit;
        private System.Windows.Forms.Button btngetall;
        private System.Windows.Forms.DataGridView Teacherdgv;
        private System.Windows.Forms.Splitter splitter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnname;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnlastname;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnnationcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn clngender;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnaddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn clncourse;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnmobile;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtsearch;
    }
}