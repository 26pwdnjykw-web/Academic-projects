namespace CampusBrew
{
    partial class FrmReceipt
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
            this.lblReceiptTitle = new System.Windows.Forms.Label();
            this.lblReceiptSbutitle = new System.Windows.Forms.Label();
            this.lblCustomerHeading = new System.Windows.Forms.Label();
            this.LblCustomerName = new System.Windows.Forms.Label();
            this.lblDrinkHeading = new System.Windows.Forms.Label();
            this.LblDrink = new System.Windows.Forms.Label();
            this.lblQuantityHeading = new System.Windows.Forms.Label();
            this.LblQuantity = new System.Windows.Forms.Label();
            this.lblPaidHeading = new System.Windows.Forms.Label();
            this.LblPaidStatus = new System.Windows.Forms.Label();
            this.BtnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblReceiptTitle
            // 
            this.lblReceiptTitle.AutoSize = true;
            this.lblReceiptTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(52)))), ((int)(((byte)(46)))));
            this.lblReceiptTitle.Location = new System.Drawing.Point(94, 21);
            this.lblReceiptTitle.Name = "lblReceiptTitle";
            this.lblReceiptTitle.Size = new System.Drawing.Size(287, 39);
            this.lblReceiptTitle.TabIndex = 0;
            this.lblReceiptTitle.Text = "CAMPUS BREW";
            // 
            // lblReceiptSbutitle
            // 
            this.lblReceiptSbutitle.AutoSize = true;
            this.lblReceiptSbutitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReceiptSbutitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(85)))), ((int)(((byte)(72)))));
            this.lblReceiptSbutitle.Location = new System.Drawing.Point(162, 60);
            this.lblReceiptSbutitle.Name = "lblReceiptSbutitle";
            this.lblReceiptSbutitle.Size = new System.Drawing.Size(159, 20);
            this.lblReceiptSbutitle.TabIndex = 1;
            this.lblReceiptSbutitle.Text = "ORDER RECEIPT";
            // 
            // lblCustomerHeading
            // 
            this.lblCustomerHeading.AutoSize = true;
            this.lblCustomerHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerHeading.Location = new System.Drawing.Point(12, 132);
            this.lblCustomerHeading.Name = "lblCustomerHeading";
            this.lblCustomerHeading.Size = new System.Drawing.Size(103, 25);
            this.lblCustomerHeading.TabIndex = 2;
            this.lblCustomerHeading.Text = "Customer:";
            // 
            // LblCustomerName
            // 
            this.LblCustomerName.AutoSize = true;
            this.LblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblCustomerName.Location = new System.Drawing.Point(136, 136);
            this.LblCustomerName.Name = "LblCustomerName";
            this.LblCustomerName.Size = new System.Drawing.Size(27, 20);
            this.LblCustomerName.TabIndex = 3;
            this.LblCustomerName.Text = "---";
            // 
            // lblDrinkHeading
            // 
            this.lblDrinkHeading.AutoSize = true;
            this.lblDrinkHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDrinkHeading.Location = new System.Drawing.Point(12, 190);
            this.lblDrinkHeading.Name = "lblDrinkHeading";
            this.lblDrinkHeading.Size = new System.Drawing.Size(63, 25);
            this.lblDrinkHeading.TabIndex = 4;
            this.lblDrinkHeading.Text = "Drink:";
            // 
            // LblDrink
            // 
            this.LblDrink.AutoSize = true;
            this.LblDrink.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblDrink.Location = new System.Drawing.Point(136, 181);
            this.LblDrink.Name = "LblDrink";
            this.LblDrink.Size = new System.Drawing.Size(27, 20);
            this.LblDrink.TabIndex = 5;
            this.LblDrink.Text = "---";
            // 
            // lblQuantityHeading
            // 
            this.lblQuantityHeading.AutoSize = true;
            this.lblQuantityHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantityHeading.Location = new System.Drawing.Point(12, 250);
            this.lblQuantityHeading.Name = "lblQuantityHeading";
            this.lblQuantityHeading.Size = new System.Drawing.Size(91, 25);
            this.lblQuantityHeading.TabIndex = 6;
            this.lblQuantityHeading.Text = "Quantity:";
            // 
            // LblQuantity
            // 
            this.LblQuantity.AutoSize = true;
            this.LblQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblQuantity.Location = new System.Drawing.Point(136, 255);
            this.LblQuantity.Name = "LblQuantity";
            this.LblQuantity.Size = new System.Drawing.Size(27, 20);
            this.LblQuantity.TabIndex = 7;
            this.LblQuantity.Text = "---";
            // 
            // lblPaidHeading
            // 
            this.lblPaidHeading.AutoSize = true;
            this.lblPaidHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaidHeading.Location = new System.Drawing.Point(12, 309);
            this.lblPaidHeading.Name = "lblPaidHeading";
            this.lblPaidHeading.Size = new System.Drawing.Size(118, 25);
            this.lblPaidHeading.TabIndex = 8;
            this.lblPaidHeading.Text = "Paid Status:";
            // 
            // LblPaidStatus
            // 
            this.LblPaidStatus.AutoSize = true;
            this.LblPaidStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblPaidStatus.Location = new System.Drawing.Point(136, 313);
            this.LblPaidStatus.Name = "LblPaidStatus";
            this.LblPaidStatus.Size = new System.Drawing.Size(27, 20);
            this.LblPaidStatus.TabIndex = 9;
            this.LblPaidStatus.Text = "---";
            // 
            // BtnClose
            // 
            this.BtnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(78)))), ((int)(((byte)(55)))));
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClose.ForeColor = System.Drawing.Color.White;
            this.BtnClose.Location = new System.Drawing.Point(176, 385);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(133, 34);
            this.BtnClose.TabIndex = 10;
            this.BtnClose.Text = "CLOSE";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // FrmReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(239)))), ((int)(((byte)(230)))));
            this.ClientSize = new System.Drawing.Size(462, 453);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.LblPaidStatus);
            this.Controls.Add(this.lblPaidHeading);
            this.Controls.Add(this.LblQuantity);
            this.Controls.Add(this.lblQuantityHeading);
            this.Controls.Add(this.LblDrink);
            this.Controls.Add(this.lblDrinkHeading);
            this.Controls.Add(this.LblCustomerName);
            this.Controls.Add(this.lblCustomerHeading);
            this.Controls.Add(this.lblReceiptSbutitle);
            this.Controls.Add(this.lblReceiptTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReceipt";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmReceipt";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblReceiptTitle;
        private System.Windows.Forms.Label lblReceiptSbutitle;
        private System.Windows.Forms.Label lblCustomerHeading;
        private System.Windows.Forms.Label lblDrinkHeading;
        private System.Windows.Forms.Label lblQuantityHeading;
        private System.Windows.Forms.Label lblPaidHeading;
        private System.Windows.Forms.Button BtnClose;
        public System.Windows.Forms.Label LblCustomerName;
        public System.Windows.Forms.Label LblDrink;
        public System.Windows.Forms.Label LblQuantity;
        public System.Windows.Forms.Label LblPaidStatus;
    }
}