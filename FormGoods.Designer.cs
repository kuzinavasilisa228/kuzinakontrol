namespace ivanovkontr2
{
    partial class FormGoods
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGoods));
            this.labelRole = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonLeft = new System.Windows.Forms.Button();
            this.buttonRight = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.goodUserControl6 = new ivanovkontr2.GoodUserControl();
            this.goodUserControl5 = new ivanovkontr2.GoodUserControl();
            this.goodUserControl4 = new ivanovkontr2.GoodUserControl();
            this.goodUserControl3 = new ivanovkontr2.GoodUserControl();
            this.goodUserControl2 = new ivanovkontr2.GoodUserControl();
            this.goodUserControl1 = new ivanovkontr2.GoodUserControl();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelRole
            // 
            this.labelRole.AutoSize = true;
            this.labelRole.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelRole.Location = new System.Drawing.Point(690, 87);
            this.labelRole.Name = "labelRole";
            this.labelRole.Size = new System.Drawing.Size(117, 19);
            this.labelRole.TabIndex = 12;
            this.labelRole.Text = "Администратор";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.goodUserControl6);
            this.groupBox1.Controls.Add(this.goodUserControl5);
            this.groupBox1.Controls.Add(this.goodUserControl4);
            this.groupBox1.Controls.Add(this.goodUserControl3);
            this.groupBox1.Controls.Add(this.goodUserControl2);
            this.groupBox1.Controls.Add(this.goodUserControl1);
            this.groupBox1.Location = new System.Drawing.Point(49, 162);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(739, 495);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            // 
            // buttonLeft
            // 
            this.buttonLeft.Location = new System.Drawing.Point(12, 368);
            this.buttonLeft.Name = "buttonLeft";
            this.buttonLeft.Size = new System.Drawing.Size(31, 82);
            this.buttonLeft.TabIndex = 14;
            this.buttonLeft.Text = "<";
            this.buttonLeft.UseVisualStyleBackColor = true;
            this.buttonLeft.Click += new System.EventHandler(this.buttonLeft_Click);
            // 
            // buttonRight
            // 
            this.buttonRight.Location = new System.Drawing.Point(795, 358);
            this.buttonRight.Name = "buttonRight";
            this.buttonRight.Size = new System.Drawing.Size(30, 82);
            this.buttonRight.TabIndex = 15;
            this.buttonRight.Text = ">";
            this.buttonRight.UseVisualStyleBackColor = true;
            this.buttonRight.Click += new System.EventHandler(this.buttonRight_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(36, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 19);
            this.label1.TabIndex = 11;
            this.label1.Text = "label";
            // 
            // goodUserControl6
            // 
            this.goodUserControl6.Location = new System.Drawing.Point(551, 272);
            this.goodUserControl6.Name = "goodUserControl6";
            this.goodUserControl6.Size = new System.Drawing.Size(154, 199);
            this.goodUserControl6.TabIndex = 5;
            // 
            // goodUserControl5
            // 
            this.goodUserControl5.Location = new System.Drawing.Point(304, 272);
            this.goodUserControl5.Name = "goodUserControl5";
            this.goodUserControl5.Size = new System.Drawing.Size(154, 199);
            this.goodUserControl5.TabIndex = 4;
            // 
            // goodUserControl4
            // 
            this.goodUserControl4.Location = new System.Drawing.Point(6, 272);
            this.goodUserControl4.Name = "goodUserControl4";
            this.goodUserControl4.Size = new System.Drawing.Size(154, 217);
            this.goodUserControl4.TabIndex = 3;
            // 
            // goodUserControl3
            // 
            this.goodUserControl3.Location = new System.Drawing.Point(551, 20);
            this.goodUserControl3.Name = "goodUserControl3";
            this.goodUserControl3.Size = new System.Drawing.Size(154, 199);
            this.goodUserControl3.TabIndex = 2;
            // 
            // goodUserControl2
            // 
            this.goodUserControl2.Location = new System.Drawing.Point(304, 20);
            this.goodUserControl2.Name = "goodUserControl2";
            this.goodUserControl2.Size = new System.Drawing.Size(154, 199);
            this.goodUserControl2.TabIndex = 1;
            // 
            // goodUserControl1
            // 
            this.goodUserControl1.Location = new System.Drawing.Point(6, 19);
            this.goodUserControl1.Name = "goodUserControl1";
            this.goodUserControl1.Size = new System.Drawing.Size(154, 199);
            this.goodUserControl1.TabIndex = 0;
            // 
            // FormGoods
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(837, 669);
            this.Controls.Add(this.buttonRight);
            this.Controls.Add(this.buttonLeft);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.labelRole);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormGoods";
            this.Text = "FormGoods";
            this.Load += new System.EventHandler(this.FormGoods_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label labelRole;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonLeft;
        private System.Windows.Forms.Button buttonRight;
        private GoodUserControl goodUserControl6;
        private GoodUserControl goodUserControl5;
        private GoodUserControl goodUserControl4;
        private GoodUserControl goodUserControl3;
        private GoodUserControl goodUserControl2;
        private GoodUserControl goodUserControl1;
        private System.Windows.Forms.Label label1;
    }
}