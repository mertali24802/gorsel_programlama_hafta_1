namespace hafta_1
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lbl_saat_1 = new System.Windows.Forms.Label();
            this.lbl_dk_1 = new System.Windows.Forms.Label();
            this.lbl_sn_1 = new System.Windows.Forms.Label();
            this.lbl_ss_1 = new System.Windows.Forms.Label();
            this.lbl_saat_2 = new System.Windows.Forms.Label();
            this.lbl_dk_2 = new System.Windows.Forms.Label();
            this.lbl_sn_2 = new System.Windows.Forms.Label();
            this.lbl_ss_2 = new System.Windows.Forms.Label();
            this.btn_basla = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // lbl_saat_1
            // 
            this.lbl_saat_1.AutoSize = true;
            this.lbl_saat_1.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_saat_1.Location = new System.Drawing.Point(86, 86);
            this.lbl_saat_1.Name = "lbl_saat_1";
            this.lbl_saat_1.Size = new System.Drawing.Size(43, 21);
            this.lbl_saat_1.TabIndex = 0;
            this.lbl_saat_1.Text = "Saat";
            // 
            // lbl_dk_1
            // 
            this.lbl_dk_1.AutoSize = true;
            this.lbl_dk_1.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dk_1.Location = new System.Drawing.Point(159, 86);
            this.lbl_dk_1.Name = "lbl_dk_1";
            this.lbl_dk_1.Size = new System.Drawing.Size(31, 21);
            this.lbl_dk_1.TabIndex = 1;
            this.lbl_dk_1.Text = "Dk";
            // 
            // lbl_sn_1
            // 
            this.lbl_sn_1.AutoSize = true;
            this.lbl_sn_1.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sn_1.Location = new System.Drawing.Point(255, 86);
            this.lbl_sn_1.Name = "lbl_sn_1";
            this.lbl_sn_1.Size = new System.Drawing.Size(29, 21);
            this.lbl_sn_1.TabIndex = 2;
            this.lbl_sn_1.Text = "Sn";
            // 
            // lbl_ss_1
            // 
            this.lbl_ss_1.AutoSize = true;
            this.lbl_ss_1.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ss_1.Location = new System.Drawing.Point(317, 86);
            this.lbl_ss_1.Name = "lbl_ss_1";
            this.lbl_ss_1.Size = new System.Drawing.Size(26, 21);
            this.lbl_ss_1.TabIndex = 3;
            this.lbl_ss_1.Text = "Ss";
            // 
            // lbl_saat_2
            // 
            this.lbl_saat_2.AutoSize = true;
            this.lbl_saat_2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_saat_2.Location = new System.Drawing.Point(86, 125);
            this.lbl_saat_2.Name = "lbl_saat_2";
            this.lbl_saat_2.Size = new System.Drawing.Size(43, 21);
            this.lbl_saat_2.TabIndex = 4;
            this.lbl_saat_2.Text = "Saat";
            // 
            // lbl_dk_2
            // 
            this.lbl_dk_2.AutoSize = true;
            this.lbl_dk_2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dk_2.Location = new System.Drawing.Point(159, 125);
            this.lbl_dk_2.Name = "lbl_dk_2";
            this.lbl_dk_2.Size = new System.Drawing.Size(31, 21);
            this.lbl_dk_2.TabIndex = 5;
            this.lbl_dk_2.Text = "Dk";
            // 
            // lbl_sn_2
            // 
            this.lbl_sn_2.AutoSize = true;
            this.lbl_sn_2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sn_2.Location = new System.Drawing.Point(255, 125);
            this.lbl_sn_2.Name = "lbl_sn_2";
            this.lbl_sn_2.Size = new System.Drawing.Size(29, 21);
            this.lbl_sn_2.TabIndex = 6;
            this.lbl_sn_2.Text = "Sn";
            // 
            // lbl_ss_2
            // 
            this.lbl_ss_2.AutoSize = true;
            this.lbl_ss_2.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ss_2.Location = new System.Drawing.Point(317, 125);
            this.lbl_ss_2.Name = "lbl_ss_2";
            this.lbl_ss_2.Size = new System.Drawing.Size(26, 21);
            this.lbl_ss_2.TabIndex = 7;
            this.lbl_ss_2.Text = "Ss";
            // 
            // btn_basla
            // 
            this.btn_basla.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_basla.Location = new System.Drawing.Point(417, 97);
            this.btn_basla.Name = "btn_basla";
            this.btn_basla.Size = new System.Drawing.Size(99, 29);
            this.btn_basla.TabIndex = 8;
            this.btn_basla.Text = "BAŞLA";
            this.btn_basla.UseVisualStyleBackColor = true;
            this.btn_basla.Click += new System.EventHandler(this.btn_basla_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 10;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_basla);
            this.Controls.Add(this.lbl_ss_2);
            this.Controls.Add(this.lbl_sn_2);
            this.Controls.Add(this.lbl_dk_2);
            this.Controls.Add(this.lbl_saat_2);
            this.Controls.Add(this.lbl_ss_1);
            this.Controls.Add(this.lbl_sn_1);
            this.Controls.Add(this.lbl_dk_1);
            this.Controls.Add(this.lbl_saat_1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_saat_1;
        private System.Windows.Forms.Label lbl_dk_1;
        private System.Windows.Forms.Label lbl_sn_1;
        private System.Windows.Forms.Label lbl_ss_1;
        private System.Windows.Forms.Label lbl_saat_2;
        private System.Windows.Forms.Label lbl_dk_2;
        private System.Windows.Forms.Label lbl_sn_2;
        private System.Windows.Forms.Label lbl_ss_2;
        private System.Windows.Forms.Button btn_basla;
        private System.Windows.Forms.Timer timer1;
    }
}

