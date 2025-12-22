namespace Test
{
    partial class frmStudent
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
            this.lblName = new System.Windows.Forms.Label();
            this.lblncode = new System.Windows.Forms.Label();
            this.lbllastname = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblgrade = new System.Windows.Forms.Label();
            this.lblstucode = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtlastname = new System.Windows.Forms.TextBox();
            this.txtnationcode = new System.Windows.Forms.TextBox();
            this.txtstucode = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdbprefer = new System.Windows.Forms.RadioButton();
            this.rdbman = new System.Windows.Forms.RadioButton();
            this.rdbwoman = new System.Windows.Forms.RadioButton();
            this.btnsave_newsave = new System.Windows.Forms.Button();
            this.btnave_return = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rdbdiploma2 = new System.Windows.Forms.RadioButton();
            this.rdbdoctor = new System.Windows.Forms.RadioButton();
            this.rdbunkown = new System.Windows.Forms.RadioButton();
            this.rdblicence2 = new System.Windows.Forms.RadioButton();
            this.rdblicence = new System.Windows.Forms.RadioButton();
            this.rdbelemntary = new System.Windows.Forms.RadioButton();
            this.rdnhigh = new System.Windows.Forms.RadioButton();
            this.rdbdiploma = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(692, 39);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(33, 29);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "نام";
            // 
            // lblncode
            // 
            this.lblncode.AutoSize = true;
            this.lblncode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblncode.Location = new System.Drawing.Point(679, 187);
            this.lblncode.Name = "lblncode";
            this.lblncode.Size = new System.Drawing.Size(58, 29);
            this.lblncode.TabIndex = 1;
            this.lblncode.Text = "کدملی";
            // 
            // lbllastname
            // 
            this.lbllastname.AutoSize = true;
            this.lbllastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllastname.Location = new System.Drawing.Point(653, 106);
            this.lbllastname.Name = "lbllastname";
            this.lbllastname.Size = new System.Drawing.Size(110, 29);
            this.lbllastname.TabIndex = 2;
            this.lbllastname.Text = "نام خانوادگی";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(149, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 29);
            this.label4.TabIndex = 3;
            this.label4.Text = "جنسیت";
            // 
            // lblgrade
            // 
            this.lblgrade.AutoSize = true;
            this.lblgrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgrade.Location = new System.Drawing.Point(688, 347);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(40, 29);
            this.lblgrade.TabIndex = 4;
            this.lblgrade.Text = "پایه";
            // 
            // lblstucode
            // 
            this.lblstucode.AutoSize = true;
            this.lblstucode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstucode.Location = new System.Drawing.Point(642, 273);
            this.lblstucode.Name = "lblstucode";
            this.lblstucode.Size = new System.Drawing.Size(133, 29);
            this.lblstucode.TabIndex = 5;
            this.lblstucode.Text = "کد دانش آموزی";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(430, 46);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(155, 26);
            this.txtname.TabIndex = 0;
            this.txtname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtname_KeyPress);
            // 
            // txtlastname
            // 
            this.txtlastname.Location = new System.Drawing.Point(430, 116);
            this.txtlastname.Name = "txtlastname";
            this.txtlastname.Size = new System.Drawing.Size(155, 26);
            this.txtlastname.TabIndex = 1;
            this.txtlastname.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtname_KeyPress);
            // 
            // txtnationcode
            // 
            this.txtnationcode.Location = new System.Drawing.Point(430, 191);
            this.txtnationcode.Name = "txtnationcode";
            this.txtnationcode.Size = new System.Drawing.Size(155, 26);
            this.txtnationcode.TabIndex = 2;
            this.txtnationcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnationcode_KeyPress);
            // 
            // txtstucode
            // 
            this.txtstucode.Location = new System.Drawing.Point(430, 277);
            this.txtstucode.Name = "txtstucode";
            this.txtstucode.Size = new System.Drawing.Size(155, 26);
            this.txtstucode.TabIndex = 3;
            this.txtstucode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtnationcode_KeyPress);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdbprefer);
            this.panel1.Controls.Add(this.rdbman);
            this.panel1.Controls.Add(this.rdbwoman);
            this.panel1.Location = new System.Drawing.Point(68, 68);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(264, 96);
            this.panel1.TabIndex = 12;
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
            // btnsave_newsave
            // 
            this.btnsave_newsave.AutoSize = true;
            this.btnsave_newsave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnsave_newsave.Location = new System.Drawing.Point(68, 328);
            this.btnsave_newsave.Name = "btnsave_newsave";
            this.btnsave_newsave.Size = new System.Drawing.Size(109, 39);
            this.btnsave_newsave.TabIndex = 6;
            this.btnsave_newsave.Text = "ذخیره و ثبت جدید";
            this.btnsave_newsave.UseVisualStyleBackColor = false;
            this.btnsave_newsave.Click += new System.EventHandler(this.btnsave_newsave_Click);
            // 
            // btnave_return
            // 
            this.btnave_return.AutoSize = true;
            this.btnave_return.BackColor = System.Drawing.Color.IndianRed;
            this.btnave_return.Location = new System.Drawing.Point(212, 328);
            this.btnave_return.Name = "btnave_return";
            this.btnave_return.Size = new System.Drawing.Size(109, 39);
            this.btnave_return.TabIndex = 5;
            this.btnave_return.Text = "ذخیره و بازگشت";
            this.btnave_return.UseVisualStyleBackColor = false;
            this.btnave_return.Click += new System.EventHandler(this.btnsave_newsave_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rdbdiploma2);
            this.panel2.Controls.Add(this.rdbdoctor);
            this.panel2.Controls.Add(this.rdbunkown);
            this.panel2.Controls.Add(this.rdblicence2);
            this.panel2.Controls.Add(this.rdblicence);
            this.panel2.Controls.Add(this.rdbelemntary);
            this.panel2.Controls.Add(this.rdnhigh);
            this.panel2.Controls.Add(this.rdbdiploma);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(377, 329);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(270, 152);
            this.panel2.TabIndex = 13;
            // 
            // rdbdiploma2
            // 
            this.rdbdiploma2.AutoSize = true;
            this.rdbdiploma2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbdiploma2.Location = new System.Drawing.Point(164, 115);
            this.rdbdiploma2.Name = "rdbdiploma2";
            this.rdbdiploma2.Size = new System.Drawing.Size(100, 29);
            this.rdbdiploma2.TabIndex = 14;
            this.rdbdiploma2.Text = "فوق دیپلم ";
            this.rdbdiploma2.UseVisualStyleBackColor = true;
            // 
            // rdbdoctor
            // 
            this.rdbdoctor.AutoSize = true;
            this.rdbdoctor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbdoctor.Location = new System.Drawing.Point(76, 80);
            this.rdbdoctor.Name = "rdbdoctor";
            this.rdbdoctor.Size = new System.Drawing.Size(71, 29);
            this.rdbdoctor.TabIndex = 13;
            this.rdbdoctor.Text = "دکترا";
            this.rdbdoctor.UseVisualStyleBackColor = true;
            // 
            // rdbunkown
            // 
            this.rdbunkown.AutoSize = true;
            this.rdbunkown.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbunkown.Location = new System.Drawing.Point(48, 115);
            this.rdbunkown.Name = "rdbunkown";
            this.rdbunkown.Size = new System.Drawing.Size(99, 29);
            this.rdbunkown.TabIndex = 12;
            this.rdbunkown.Text = "نامشخص";
            this.rdbunkown.UseVisualStyleBackColor = true;
            // 
            // rdblicence2
            // 
            this.rdblicence2.AutoSize = true;
            this.rdblicence2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdblicence2.Location = new System.Drawing.Point(34, 45);
            this.rdblicence2.Name = "rdblicence2";
            this.rdblicence2.Size = new System.Drawing.Size(113, 29);
            this.rdblicence2.TabIndex = 10;
            this.rdblicence2.Text = "فوق لیسانس";
            this.rdblicence2.UseVisualStyleBackColor = true;
            // 
            // rdblicence
            // 
            this.rdblicence.AutoSize = true;
            this.rdblicence.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdblicence.Location = new System.Drawing.Point(64, 10);
            this.rdblicence.Name = "rdblicence";
            this.rdblicence.Size = new System.Drawing.Size(83, 29);
            this.rdblicence.TabIndex = 9;
            this.rdblicence.Text = "لیسانس";
            this.rdblicence.UseVisualStyleBackColor = true;
            // 
            // rdbelemntary
            // 
            this.rdbelemntary.AutoSize = true;
            this.rdbelemntary.Checked = true;
            this.rdbelemntary.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbelemntary.Location = new System.Drawing.Point(183, 10);
            this.rdbelemntary.Name = "rdbelemntary";
            this.rdbelemntary.Size = new System.Drawing.Size(79, 29);
            this.rdbelemntary.TabIndex = 8;
            this.rdbelemntary.TabStop = true;
            this.rdbelemntary.Text = "ابتدایی";
            this.rdbelemntary.UseVisualStyleBackColor = true;
            // 
            // rdnhigh
            // 
            this.rdnhigh.AutoSize = true;
            this.rdnhigh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdnhigh.Location = new System.Drawing.Point(167, 45);
            this.rdnhigh.Name = "rdnhigh";
            this.rdnhigh.Size = new System.Drawing.Size(95, 29);
            this.rdnhigh.TabIndex = 7;
            this.rdnhigh.Text = "راهنمایی";
            this.rdnhigh.UseVisualStyleBackColor = true;
            // 
            // rdbdiploma
            // 
            this.rdbdiploma.AutoSize = true;
            this.rdbdiploma.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbdiploma.Location = new System.Drawing.Point(197, 80);
            this.rdbdiploma.Name = "rdbdiploma";
            this.rdbdiploma.Size = new System.Drawing.Size(65, 29);
            this.rdbdiploma.TabIndex = 6;
            this.rdbdiploma.Text = "دیپلم";
            this.rdbdiploma.UseVisualStyleBackColor = true;
            // 
            // frmStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 493);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnave_return);
            this.Controls.Add(this.btnsave_newsave);
            this.Controls.Add(this.txtstucode);
            this.Controls.Add(this.txtnationcode);
            this.Controls.Add(this.txtlastname);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblstucode);
            this.Controls.Add(this.lblgrade);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbllastname);
            this.Controls.Add(this.lblncode);
            this.Controls.Add(this.lblName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmStudent";
            this.Text = "frmStudent";
            this.Load += new System.EventHandler(this.frmStudent_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblncode;
        private System.Windows.Forms.Label lbllastname;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblgrade;
        private System.Windows.Forms.Label lblstucode;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtlastname;
        private System.Windows.Forms.TextBox txtnationcode;
        private System.Windows.Forms.TextBox txtstucode;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdbprefer;
        private System.Windows.Forms.RadioButton rdbman;
        private System.Windows.Forms.RadioButton rdbwoman;
        private System.Windows.Forms.Button btnave_return;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdbelemntary;
        private System.Windows.Forms.RadioButton rdnhigh;
        private System.Windows.Forms.RadioButton rdbdiploma;
        private System.Windows.Forms.RadioButton rdblicence2;
        private System.Windows.Forms.RadioButton rdblicence;
        private System.Windows.Forms.RadioButton rdbdiploma2;
        private System.Windows.Forms.RadioButton rdbdoctor;
        private System.Windows.Forms.RadioButton rdbunkown;
        public System.Windows.Forms.Button btnsave_newsave;
    }
}