namespace Test
{
    partial class FrmTeacher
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
            this.btnsave_newsave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdbprefer = new System.Windows.Forms.RadioButton();
            this.rdbman = new System.Windows.Forms.RadioButton();
            this.rdbwoman = new System.Windows.Forms.RadioButton();
            this.txtnationcode = new System.Windows.Forms.TextBox();
            this.btnave_return = new System.Windows.Forms.Button();
            this.txtmobile = new System.Windows.Forms.TextBox();
            this.txtlastname = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.lblstucode = new System.Windows.Forms.Label();
            this.lblgrade = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbllastname = new System.Windows.Forms.Label();
            this.lblncode = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.txtcource = new System.Windows.Forms.TextBox();
            this.رشته = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnsave_newsave
            // 
            this.btnsave_newsave.AutoSize = true;
            this.btnsave_newsave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnsave_newsave.Location = new System.Drawing.Point(47, 301);
            this.btnsave_newsave.Name = "btnsave_newsave";
            this.btnsave_newsave.Size = new System.Drawing.Size(109, 39);
            this.btnsave_newsave.TabIndex = 7;
            this.btnsave_newsave.Text = "ذخیره و ثبت جدید";
            this.btnsave_newsave.UseVisualStyleBackColor = false;
            this.btnsave_newsave.Click += new System.EventHandler(this.btnave_return_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdbprefer);
            this.panel1.Controls.Add(this.rdbman);
            this.panel1.Controls.Add(this.rdbwoman);
            this.panel1.Location = new System.Drawing.Point(47, 41);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(264, 96);
            this.panel1.TabIndex = 26;
            // 
            // rdbprefer
            // 
            this.rdbprefer.AutoSize = true;
            this.rdbprefer.Checked = true;
            this.rdbprefer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbprefer.Location = new System.Drawing.Point(86, 34);
            this.rdbprefer.Name = "rdbprefer";
            this.rdbprefer.Size = new System.Drawing.Size(181, 33);
            this.rdbprefer.TabIndex = 8;
            this.rdbprefer.TabStop = true;
            this.rdbprefer.Text = "ترحیج میدهم نگویم";
            this.rdbprefer.UseVisualStyleBackColor = true;
            // 
            // rdbman
            // 
            this.rdbman.AutoSize = true;
            this.rdbman.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbman.Location = new System.Drawing.Point(13, 49);
            this.rdbman.Name = "rdbman";
            this.rdbman.Size = new System.Drawing.Size(67, 33);
            this.rdbman.TabIndex = 7;
            this.rdbman.Text = "مرد";
            this.rdbman.UseVisualStyleBackColor = true;
            // 
            // rdbwoman
            // 
            this.rdbwoman.AutoSize = true;
            this.rdbwoman.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbwoman.Location = new System.Drawing.Point(13, 3);
            this.rdbwoman.Name = "rdbwoman";
            this.rdbwoman.Size = new System.Drawing.Size(63, 33);
            this.rdbwoman.TabIndex = 6;
            this.rdbwoman.Text = "زن";
            this.rdbwoman.UseVisualStyleBackColor = true;
            // 
            // txtnationcode
            // 
            this.txtnationcode.Location = new System.Drawing.Point(409, 164);
            this.txtnationcode.Name = "txtnationcode";
            this.txtnationcode.Size = new System.Drawing.Size(155, 26);
            this.txtnationcode.TabIndex = 2;
            this.txtnationcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnationcode_KeyPress);
            // 
            // btnave_return
            // 
            this.btnave_return.AutoSize = true;
            this.btnave_return.BackColor = System.Drawing.Color.IndianRed;
            this.btnave_return.Location = new System.Drawing.Point(191, 301);
            this.btnave_return.Name = "btnave_return";
            this.btnave_return.Size = new System.Drawing.Size(109, 39);
            this.btnave_return.TabIndex = 6;
            this.btnave_return.Text = "ذخیره و بازگشت";
            this.btnave_return.UseVisualStyleBackColor = false;
            this.btnave_return.Click += new System.EventHandler(this.btnave_return_Click);
            // 
            // txtmobile
            // 
            this.txtmobile.Location = new System.Drawing.Point(409, 250);
            this.txtmobile.Name = "txtmobile";
            this.txtmobile.Size = new System.Drawing.Size(155, 26);
            this.txtmobile.TabIndex = 3;
            this.txtmobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnationcode_KeyPress);
            // 
            // txtlastname
            // 
            this.txtlastname.Location = new System.Drawing.Point(409, 89);
            this.txtlastname.Name = "txtlastname";
            this.txtlastname.Size = new System.Drawing.Size(155, 26);
            this.txtlastname.TabIndex = 1;
            this.txtlastname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtname_KeyPress);
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(409, 19);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(155, 26);
            this.txtname.TabIndex = 0;
            this.txtname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtname_KeyPress);
            // 
            // lblstucode
            // 
            this.lblstucode.AutoSize = true;
            this.lblstucode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstucode.Location = new System.Drawing.Point(621, 246);
            this.lblstucode.Name = "lblstucode";
            this.lblstucode.Size = new System.Drawing.Size(62, 29);
            this.lblstucode.TabIndex = 24;
            this.lblstucode.Text = "موبایل";
            // 
            // lblgrade
            // 
            this.lblgrade.AutoSize = true;
            this.lblgrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgrade.Location = new System.Drawing.Point(623, 320);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(59, 29);
            this.lblgrade.TabIndex = 22;
            this.lblgrade.Text = "آدرس";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(128, -4);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 29);
            this.label4.TabIndex = 21;
            this.label4.Text = "جنسیت";
            // 
            // lbllastname
            // 
            this.lbllastname.AutoSize = true;
            this.lbllastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllastname.Location = new System.Drawing.Point(597, 79);
            this.lbllastname.Name = "lbllastname";
            this.lbllastname.Size = new System.Drawing.Size(110, 29);
            this.lbllastname.TabIndex = 19;
            this.lbllastname.Text = "نام خانوادگی";
            // 
            // lblncode
            // 
            this.lblncode.AutoSize = true;
            this.lblncode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblncode.Location = new System.Drawing.Point(623, 160);
            this.lblncode.Name = "lblncode";
            this.lblncode.Size = new System.Drawing.Size(58, 29);
            this.lblncode.TabIndex = 17;
            this.lblncode.Text = "کدملی";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(636, 12);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(33, 29);
            this.lblName.TabIndex = 15;
            this.lblName.Text = "نام";
            // 
            // txtaddress
            // 
            this.txtaddress.Location = new System.Drawing.Point(384, 324);
            this.txtaddress.Multiline = true;
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Size = new System.Drawing.Size(206, 93);
            this.txtaddress.TabIndex = 4;
            this.txtaddress.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtname_KeyPress);
            // 
            // txtcource
            // 
            this.txtcource.Location = new System.Drawing.Point(27, 177);
            this.txtcource.Name = "txtcource";
            this.txtcource.Size = new System.Drawing.Size(155, 26);
            this.txtcource.TabIndex = 5;
            this.txtcource.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtname_KeyPress);
            // 
            // رشته
            // 
            this.رشته.AutoSize = true;
            this.رشته.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.رشته.Location = new System.Drawing.Point(239, 173);
            this.رشته.Name = "رشته";
            this.رشته.Size = new System.Drawing.Size(53, 29);
            this.رشته.TabIndex = 29;
            this.رشته.Text = "رشته";
            // 
            // FrmTeacher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtcource);
            this.Controls.Add(this.رشته);
            this.Controls.Add(this.txtaddress);
            this.Controls.Add(this.btnsave_newsave);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.txtnationcode);
            this.Controls.Add(this.btnave_return);
            this.Controls.Add(this.txtmobile);
            this.Controls.Add(this.txtlastname);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblstucode);
            this.Controls.Add(this.lblgrade);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbllastname);
            this.Controls.Add(this.lblncode);
            this.Controls.Add(this.lblName);
            this.Name = "FrmTeacher";
            this.Text = "FrmTeacher";
            this.Load += new System.EventHandler(this.FrmTeacher_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdbprefer;
        private System.Windows.Forms.RadioButton rdbman;
        private System.Windows.Forms.RadioButton rdbwoman;
        private System.Windows.Forms.TextBox txtnationcode;
        private System.Windows.Forms.Button btnave_return;
        private System.Windows.Forms.TextBox txtmobile;
        private System.Windows.Forms.TextBox txtlastname;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label lblstucode;
        private System.Windows.Forms.Label lblgrade;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbllastname;
        private System.Windows.Forms.Label lblncode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.TextBox txtcource;
        private System.Windows.Forms.Label رشته;
        public System.Windows.Forms.Button btnsave_newsave;
    }
}