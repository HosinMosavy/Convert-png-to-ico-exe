namespace convertor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtPngPath = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIcoPath = new System.Windows.Forms.TextBox();
            this.btnSelectPng = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtPngPath
            // 
            this.txtPngPath.Location = new System.Drawing.Point(95, 21);
            this.txtPngPath.Name = "txtPngPath";
            this.txtPngPath.Size = new System.Drawing.Size(135, 20);
            this.txtPngPath.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS Reference Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Png Path :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS Reference Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "output path :";
            // 
            // txtIcoPath
            // 
            this.txtIcoPath.Location = new System.Drawing.Point(130, 62);
            this.txtIcoPath.Name = "txtIcoPath";
            this.txtIcoPath.Size = new System.Drawing.Size(100, 20);
            this.txtIcoPath.TabIndex = 2;
            // 
            // btnSelectPng
            // 
            this.btnSelectPng.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectPng.Image = ((System.Drawing.Image)(resources.GetObject("btnSelectPng.Image")));
            this.btnSelectPng.Location = new System.Drawing.Point(245, 10);
            this.btnSelectPng.Name = "btnSelectPng";
            this.btnSelectPng.Size = new System.Drawing.Size(51, 40);
            this.btnSelectPng.TabIndex = 4;
            this.btnSelectPng.UseVisualStyleBackColor = true;
            this.btnSelectPng.Click += new System.EventHandler(this.btnSelectPng_Click);
            // 
            // btnConvert
            // 
            this.btnConvert.Image = ((System.Drawing.Image)(resources.GetObject("btnConvert.Image")));
            this.btnConvert.Location = new System.Drawing.Point(15, 106);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(63, 53);
            this.btnConvert.TabIndex = 4;
            this.btnConvert.UseVisualStyleBackColor = true;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(313, 179);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnSelectPng);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtIcoPath);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPngPath);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CONVERT";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPngPath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIcoPath;
        private System.Windows.Forms.Button btnSelectPng;
        private System.Windows.Forms.Button btnConvert;
    }
}

