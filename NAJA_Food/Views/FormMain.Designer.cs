namespace NAJA_Food.Views
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnCategory = new System.Windows.Forms.Button();
            this.btnUser = new System.Windows.Forms.Button();
            this.btnProduct = new System.Windows.Forms.Button();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnDashbord = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.Dashboard = new System.Windows.Forms.TabPage();
            this.Orders = new System.Windows.Forms.TabPage();
            this.Products = new System.Windows.Forms.TabPage();
            this.Users = new System.Windows.Forms.TabPage();
            this.Categories = new System.Windows.Forms.TabPage();
            this.pageDashboard1 = new NAJA_Food.Pages.PageDashboard();
            this.pageShoping1 = new NAJA_Food.Pages.PageShoping();
            this.pageProducts1 = new NAJA_Food.Pages.PageProducts();
            this.panel1.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnCategory);
            this.panel1.Controls.Add(this.btnUser);
            this.panel1.Controls.Add(this.btnProduct);
            this.panel1.Controls.Add(this.btnOrder);
            this.panel1.Controls.Add(this.btnDashbord);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(156, 681);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(12, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "NAJA";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.Location = new System.Drawing.Point(23, 576);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(77, 44);
            this.btnLogout.TabIndex = 42;
            this.btnLogout.Tag = "";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click_1);
            // 
            // btnCategory
            // 
            this.btnCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnCategory.FlatAppearance.BorderSize = 0;
            this.btnCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnCategory.ForeColor = System.Drawing.Color.White;
            this.btnCategory.Image = ((System.Drawing.Image)(resources.GetObject("btnCategory.Image")));
            this.btnCategory.Location = new System.Drawing.Point(23, 359);
            this.btnCategory.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnCategory.Name = "btnCategory";
            this.btnCategory.Size = new System.Drawing.Size(77, 44);
            this.btnCategory.TabIndex = 41;
            this.btnCategory.Tag = "Categories";
            this.btnCategory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCategory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCategory.UseVisualStyleBackColor = false;
            this.btnCategory.Click += new System.EventHandler(this.btnCategory_Click);
            // 
            // btnUser
            // 
            this.btnUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnUser.FlatAppearance.BorderSize = 0;
            this.btnUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUser.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnUser.ForeColor = System.Drawing.Color.White;
            this.btnUser.Image = ((System.Drawing.Image)(resources.GetObject("btnUser.Image")));
            this.btnUser.Location = new System.Drawing.Point(23, 290);
            this.btnUser.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUser.Name = "btnUser";
            this.btnUser.Size = new System.Drawing.Size(77, 44);
            this.btnUser.TabIndex = 41;
            this.btnUser.Tag = "Users";
            this.btnUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnUser.UseVisualStyleBackColor = false;
            this.btnUser.Click += new System.EventHandler(this.btnUser_Click);
            // 
            // btnProduct
            // 
            this.btnProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnProduct.FlatAppearance.BorderSize = 0;
            this.btnProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProduct.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnProduct.ForeColor = System.Drawing.Color.White;
            this.btnProduct.Image = ((System.Drawing.Image)(resources.GetObject("btnProduct.Image")));
            this.btnProduct.Location = new System.Drawing.Point(23, 231);
            this.btnProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnProduct.Name = "btnProduct";
            this.btnProduct.Size = new System.Drawing.Size(77, 44);
            this.btnProduct.TabIndex = 40;
            this.btnProduct.Tag = "Products";
            this.btnProduct.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProduct.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnProduct.UseVisualStyleBackColor = false;
            this.btnProduct.Click += new System.EventHandler(this.btnProduct_Click);
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnOrder.FlatAppearance.BorderSize = 0;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrder.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnOrder.ForeColor = System.Drawing.Color.White;
            this.btnOrder.Image = ((System.Drawing.Image)(resources.GetObject("btnOrder.Image")));
            this.btnOrder.Location = new System.Drawing.Point(23, 170);
            this.btnOrder.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(77, 44);
            this.btnOrder.TabIndex = 39;
            this.btnOrder.Tag = "Orders";
            this.btnOrder.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOrder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnDashbord
            // 
            this.btnDashbord.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnDashbord.FlatAppearance.BorderSize = 0;
            this.btnDashbord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashbord.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnDashbord.ForeColor = System.Drawing.Color.White;
            this.btnDashbord.Image = ((System.Drawing.Image)(resources.GetObject("btnDashbord.Image")));
            this.btnDashbord.Location = new System.Drawing.Point(23, 105);
            this.btnDashbord.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDashbord.Name = "btnDashbord";
            this.btnDashbord.Size = new System.Drawing.Size(77, 44);
            this.btnDashbord.TabIndex = 37;
            this.btnDashbord.Tag = "Dashboard";
            this.btnDashbord.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDashbord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashbord.UseVisualStyleBackColor = false;
            this.btnDashbord.Click += new System.EventHandler(this.btnDashbord_Click);
            // 
            // tabControl
            // 
            this.tabControl.Alignment = System.Windows.Forms.TabAlignment.Right;
            this.tabControl.Controls.Add(this.Dashboard);
            this.tabControl.Controls.Add(this.Orders);
            this.tabControl.Controls.Add(this.Products);
            this.tabControl.Controls.Add(this.Users);
            this.tabControl.Controls.Add(this.Categories);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(156, 0);
            this.tabControl.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tabControl.Multiline = true;
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1395, 681);
            this.tabControl.TabIndex = 1;
            this.tabControl.Tag = "Categories";
            // 
            // Dashboard
            // 
            this.Dashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.Dashboard.Location = new System.Drawing.Point(4, 4);
            this.Dashboard.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Dashboard.Name = "Dashboard";
            this.Dashboard.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.Dashboard.Size = new System.Drawing.Size(1366, 673);
            this.Dashboard.TabIndex = 0;
            this.Dashboard.Text = "Dashboard";
            // 
            // Orders
            // 
            this.Orders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.Orders.Location = new System.Drawing.Point(4, 4);
            this.Orders.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Orders.Name = "Orders";
            this.Orders.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.Orders.Size = new System.Drawing.Size(1366, 673);
            this.Orders.TabIndex = 1;
            this.Orders.Tag = "Orders";
            this.Orders.Text = "Orders";
            // 
            // Products
            // 
            this.Products.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.Products.Location = new System.Drawing.Point(4, 4);
            this.Products.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Products.Name = "Products";
            this.Products.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Products.Size = new System.Drawing.Size(1366, 673);
            this.Products.TabIndex = 2;
            this.Products.Tag = "Products";
            this.Products.Text = "Products";
            // 
            // Users
            // 
            this.Users.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.Users.Location = new System.Drawing.Point(4, 4);
            this.Users.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Users.Name = "Users";
            this.Users.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.Users.Size = new System.Drawing.Size(1366, 673);
            this.Users.TabIndex = 4;
            this.Users.Tag = "Users";
            this.Users.Text = "Users";
            // 
            // Categories
            // 
            this.Categories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.Categories.Location = new System.Drawing.Point(4, 4);
            this.Categories.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Categories.Name = "Categories";
            this.Categories.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Categories.Size = new System.Drawing.Size(1366, 673);
            this.Categories.TabIndex = 5;
            this.Categories.Text = "Categories";
            // 
            // pageDashboard1
            // 
            this.pageDashboard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.pageDashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageDashboard1.Location = new System.Drawing.Point(11, 10);
            this.pageDashboard1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pageDashboard1.Name = "pageDashboard1";
            this.pageDashboard1.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.pageDashboard1.Size = new System.Drawing.Size(1340, 648);
            this.pageDashboard1.TabIndex = 0;
            // 
            // pageShoping1
            // 
            this.pageShoping1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.pageShoping1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageShoping1.Location = new System.Drawing.Point(11, 10);
            this.pageShoping1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pageShoping1.Name = "pageShoping1";
            this.pageShoping1.Size = new System.Drawing.Size(1340, 648);
            this.pageShoping1.TabIndex = 0;
            // 
            // pageProducts1
            // 
            this.pageProducts1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.pageProducts1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageProducts1.Location = new System.Drawing.Point(3, 2);
            this.pageProducts1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pageProducts1.Name = "pageProducts1";
            this.pageProducts1.Padding = new System.Windows.Forms.Padding(11, 10, 11, 10);
            this.pageProducts1.Size = new System.Drawing.Size(1356, 664);
            this.pageProducts1.TabIndex = 0;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(10)))), ((int)(((byte)(26)))));
            this.ClientSize = new System.Drawing.Size(1551, 681);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormMain";
            this.Text = "Main";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDashbord;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnUser;
        private System.Windows.Forms.Button btnProduct;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage Dashboard;
        private System.Windows.Forms.TabPage Orders;
        private System.Windows.Forms.TabPage Products;
        private System.Windows.Forms.TabPage Users;
        private Pages.PageProducts pageProducts1;
        private Pages.PageDashboard pageDashboard1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCategory;
        private System.Windows.Forms.TabPage Categories;
        private Pages.PageCategories pageCategories1;
        private Pages.PageShoping pageShoping1;
        private Pages.PageUser pageUser1;
        private Pages.PageCategories pageCategories2;
    }
}