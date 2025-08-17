namespace NAJA_Food.Components
{
    partial class cardProduct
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cardProduct));
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.txtname = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.Label();
            this.OnAction = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox
            // 
            this.pictureBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox.Image")));
            this.pictureBox.Location = new System.Drawing.Point(0, 0);
            this.pictureBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.pictureBox.Size = new System.Drawing.Size(196, 149);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            this.pictureBox.BackgroundImageChanged += new System.EventHandler(this.pictureBox_BackgroundImageChanged);
            // 
            // txtname
            // 
            this.txtname.AutoSize = true;
            this.txtname.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtname.ForeColor = System.Drawing.Color.White;
            this.txtname.Location = new System.Drawing.Point(13, 163);
            this.txtname.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(143, 21);
            this.txtname.TabIndex = 1;
            this.txtname.Text = "Cappochino Frade";
            // 
            // txtPrice
            // 
            this.txtPrice.AutoSize = true;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrice.ForeColor = System.Drawing.Color.LightGray;
            this.txtPrice.Location = new System.Drawing.Point(12, 191);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(69, 25);
            this.txtPrice.TabIndex = 2;
            this.txtPrice.Text = "$15.00";
            // 
            // OnAction
            // 
            this.OnAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.OnAction.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.OnAction.FlatAppearance.BorderSize = 0;
            this.OnAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.OnAction.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OnAction.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.OnAction.Location = new System.Drawing.Point(0, 236);
            this.OnAction.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.OnAction.Name = "OnAction";
            this.OnAction.Size = new System.Drawing.Size(196, 36);
            this.OnAction.TabIndex = 3;
            this.OnAction.Text = "Order Now";
            this.OnAction.UseVisualStyleBackColor = false;
            this.OnAction.Click += new System.EventHandler(this.OnAction_Click);
            // 
            // cardProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.OnAction);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.pictureBox);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "cardProduct";
            this.Size = new System.Drawing.Size(196, 272);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Label txtname;
        private System.Windows.Forms.Label txtPrice;
        private System.Windows.Forms.Button OnAction;
    }
}
