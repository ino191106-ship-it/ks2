namespace DoanQuanlyks2
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mn1System = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Intro = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Info = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Save = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Restore = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.mn1ManageCategory = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2User = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Customer = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2room = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2service = new System.Windows.Forms.ToolStripMenuItem();
            this.mm2Invoice = new System.Windows.Forms.ToolStripMenuItem();
            this.mn1ManageRental = new System.Windows.Forms.ToolStripMenuItem();
            this.mm2Booking = new System.Windows.Forms.ToolStripMenuItem();
            this.mm2checkout = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Report = new System.Windows.Forms.ToolStripMenuItem();
            this.mn2Statistic = new System.Windows.Forms.ToolStripMenuItem();
            this.mn1Help = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mn1System,
            this.mn1ManageCategory,
            this.mn1ManageRental,
            this.mn1Help});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(854, 33);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mn1System
            // 
            this.mn1System.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mn2Intro,
            this.mn2Info,
            this.mn2Save,
            this.mn2Restore,
            this.mn2Exit});
            this.mn1System.Image = ((System.Drawing.Image)(resources.GetObject("mn1System.Image")));
            this.mn1System.Name = "mn1System";
            this.mn1System.Size = new System.Drawing.Size(130, 29);
            this.mn1System.Text = "Hệ Thống";
            // 
            // mn2Intro
            // 
            this.mn2Intro.Name = "mn2Intro";
            this.mn2Intro.Size = new System.Drawing.Size(272, 34);
            this.mn2Intro.Text = " Giới Thiệu";
            this.mn2Intro.Click += new System.EventHandler(this.giớiToolStripMenuItem_Click);
            // 
            // mn2Info
            // 
            this.mn2Info.Name = "mn2Info";
            this.mn2Info.Size = new System.Drawing.Size(272, 34);
            this.mn2Info.Text = " Thông tin hệ thống";
            // 
            // mn2Save
            // 
            this.mn2Save.Image = ((System.Drawing.Image)(resources.GetObject("mn2Save.Image")));
            this.mn2Save.Name = "mn2Save";
            this.mn2Save.Size = new System.Drawing.Size(272, 34);
            this.mn2Save.Text = "  Sao lưu dữ liệu";
            // 
            // mn2Restore
            // 
            this.mn2Restore.Image = ((System.Drawing.Image)(resources.GetObject("mn2Restore.Image")));
            this.mn2Restore.Name = "mn2Restore";
            this.mn2Restore.Size = new System.Drawing.Size(272, 34);
            this.mn2Restore.Text = " Phục hồi dữ liệu";
            // 
            // mn2Exit
            // 
            this.mn2Exit.Image = ((System.Drawing.Image)(resources.GetObject("mn2Exit.Image")));
            this.mn2Exit.Name = "mn2Exit";
            this.mn2Exit.Size = new System.Drawing.Size(272, 34);
            this.mn2Exit.Text = "   Thoát ";
            // 
            // mn1ManageCategory
            // 
            this.mn1ManageCategory.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mn2User,
            this.mn2Customer,
            this.mn2room,
            this.mn2service,
            this.mm2Invoice});
            this.mn1ManageCategory.Image = ((System.Drawing.Image)(resources.GetObject("mn1ManageCategory.Image")));
            this.mn1ManageCategory.Name = "mn1ManageCategory";
            this.mn1ManageCategory.Size = new System.Drawing.Size(197, 29);
            this.mn1ManageCategory.Text = "Quản lý danh mục";
            // 
            // mn2User
            // 
            this.mn2User.Image = ((System.Drawing.Image)(resources.GetObject("mn2User.Image")));
            this.mn2User.Name = "mn2User";
            this.mn2User.Size = new System.Drawing.Size(298, 34);
            this.mn2User.Text = "Nhân viên";
            // 
            // mn2Customer
            // 
            this.mn2Customer.Image = ((System.Drawing.Image)(resources.GetObject("mn2Customer.Image")));
            this.mn2Customer.Name = "mn2Customer";
            this.mn2Customer.Size = new System.Drawing.Size(298, 34);
            this.mn2Customer.Text = "Khách hàng";
            // 
            // mn2room
            // 
            this.mn2room.Name = "mn2room";
            this.mn2room.Size = new System.Drawing.Size(298, 34);
            this.mn2room.Text = "Loại Phòng";
            // 
            // mn2service
            // 
            this.mn2service.Name = "mn2service";
            this.mn2service.Size = new System.Drawing.Size(298, 34);
            this.mn2service.Text = "Dịch vụ";
            // 
            // mm2Invoice
            // 
            this.mm2Invoice.Name = "mm2Invoice";
            this.mm2Invoice.Size = new System.Drawing.Size(298, 34);
            this.mm2Invoice.Text = "Hóa đơn và thanh toán";
            // 
            // mn1ManageRental
            // 
            this.mn1ManageRental.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mm2Booking,
            this.mm2checkout,
            this.mn2Report,
            this.mn2Statistic});
            this.mn1ManageRental.Image = ((System.Drawing.Image)(resources.GetObject("mn1ManageRental.Image")));
            this.mn1ManageRental.Name = "mn1ManageRental";
            this.mn1ManageRental.Size = new System.Drawing.Size(187, 29);
            this.mn1ManageRental.Text = "Quản lý cho thuê";
            // 
            // mm2Booking
            // 
            this.mm2Booking.Name = "mm2Booking";
            this.mm2Booking.Size = new System.Drawing.Size(270, 34);
            this.mm2Booking.Text = "Đặt phòng ";
            // 
            // mm2checkout
            // 
            this.mm2checkout.Name = "mm2checkout";
            this.mm2checkout.Size = new System.Drawing.Size(270, 34);
            this.mm2checkout.Text = "Trả Phòng";
            // 
            // mn2Report
            // 
            this.mn2Report.Name = "mn2Report";
            this.mn2Report.Size = new System.Drawing.Size(270, 34);
            this.mn2Report.Text = "In báo cáo";
            // 
            // mn2Statistic
            // 
            this.mn2Statistic.Name = "mn2Statistic";
            this.mn2Statistic.Size = new System.Drawing.Size(270, 34);
            this.mn2Statistic.Text = "Thống Kê";
            // 
            // mn1Help
            // 
            this.mn1Help.Image = ((System.Drawing.Image)(resources.GetObject("mn1Help.Image")));
            this.mn1Help.Name = "mn1Help";
            this.mn1Help.Size = new System.Drawing.Size(118, 29);
            this.mn1Help.Text = "Trợ Giúp";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(854, 485);
            this.Controls.Add(this.menuStrip1);
            this.ImeMode = System.Windows.Forms.ImeMode.On;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.Text = "Phần mềm quản lý khách sạn";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mn1System;
        private System.Windows.Forms.ToolStripMenuItem mn2Intro;
        private System.Windows.Forms.ToolStripMenuItem mn2Info;
        private System.Windows.Forms.ToolStripMenuItem mn2Save;
        private System.Windows.Forms.ToolStripMenuItem mn2Restore;
        private System.Windows.Forms.ToolStripMenuItem mn2Exit;
        private System.Windows.Forms.ToolStripMenuItem mn1ManageCategory;
        private System.Windows.Forms.ToolStripMenuItem mn2User;
        private System.Windows.Forms.ToolStripMenuItem mn2Customer;
        private System.Windows.Forms.ToolStripMenuItem mn2room;
        private System.Windows.Forms.ToolStripMenuItem mn2service;
        private System.Windows.Forms.ToolStripMenuItem mm2Invoice;
        private System.Windows.Forms.ToolStripMenuItem mn1ManageRental;
        private System.Windows.Forms.ToolStripMenuItem mm2Booking;
        private System.Windows.Forms.ToolStripMenuItem mm2checkout;
        private System.Windows.Forms.ToolStripMenuItem mn2Report;
        private System.Windows.Forms.ToolStripMenuItem mn2Statistic;
        private System.Windows.Forms.ToolStripMenuItem mn1Help;
    }
}

