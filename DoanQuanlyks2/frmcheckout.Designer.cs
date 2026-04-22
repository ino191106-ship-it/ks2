namespace DoanQuanlyks2
{
    partial class frmcheckout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmcheckout));
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.room = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RoomInspection = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.service = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtservice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtRoomInspection = new System.Windows.Forms.TextBox();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.tThêmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lưuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.khôngLưuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sửaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xóaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xuấtExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.thoátToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUsers
            // 
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.room,
            this.RoomType,
            this.RoomInspection,
            this.service});
            this.dgvUsers.Location = new System.Drawing.Point(308, 70);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.RowHeadersWidth = 62;
            this.dgvUsers.RowTemplate.Height = 28;
            this.dgvUsers.Size = new System.Drawing.Size(648, 500);
            this.dgvUsers.TabIndex = 121;
            // 
            // room
            // 
            this.room.DataPropertyName = "room";
            this.room.HeaderText = "Số phòng";
            this.room.MinimumWidth = 8;
            this.room.Name = "room";
            this.room.Width = 150;
            // 
            // RoomType
            // 
            this.RoomType.DataPropertyName = "RoomType";
            this.RoomType.HeaderText = "Loại Phòng";
            this.RoomType.MinimumWidth = 8;
            this.RoomType.Name = "RoomType";
            this.RoomType.Width = 150;
            // 
            // RoomInspection
            // 
            this.RoomInspection.DataPropertyName = "RoomInspection";
            this.RoomInspection.HeaderText = "Kiểm tra phòng";
            this.RoomInspection.MinimumWidth = 8;
            this.RoomInspection.Name = "RoomInspection";
            this.RoomInspection.Width = 150;
            // 
            // service
            // 
            this.service.DataPropertyName = "service";
            this.service.HeaderText = "Dịch vụ";
            this.service.MinimumWidth = 8;
            this.service.Name = "service";
            this.service.Width = 150;
            // 
            // txtservice
            // 
            this.txtservice.Location = new System.Drawing.Point(136, 218);
            this.txtservice.Name = "txtservice";
            this.txtservice.Size = new System.Drawing.Size(100, 26);
            this.txtservice.TabIndex = 130;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 221);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 20);
            this.label2.TabIndex = 125;
            this.label2.Text = "Mã dịch vụ";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(136, 124);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(100, 26);
            this.txtPhone.TabIndex = 131;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 127);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 20);
            this.label5.TabIndex = 126;
            this.label5.Text = "Loại phòng";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(136, 83);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(100, 26);
            this.txtFullName.TabIndex = 128;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 20);
            this.label3.TabIndex = 124;
            this.label3.Text = "Số phòng";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 169);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 20);
            this.label1.TabIndex = 125;
            this.label1.Text = "Kiểm tra phòng";
            // 
            // txtRoomInspection
            // 
            this.txtRoomInspection.Location = new System.Drawing.Point(136, 166);
            this.txtRoomInspection.Name = "txtRoomInspection";
            this.txtRoomInspection.Size = new System.Drawing.Size(100, 26);
            this.txtRoomInspection.TabIndex = 130;
            // 
            // menuStrip2
            // 
            this.menuStrip2.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tThêmToolStripMenuItem,
            this.lưuToolStripMenuItem,
            this.khôngLưuToolStripMenuItem,
            this.sửaToolStripMenuItem,
            this.xóaToolStripMenuItem,
            this.xuấtExcelToolStripMenuItem,
            this.thoátToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1034, 36);
            this.menuStrip2.TabIndex = 134;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // tThêmToolStripMenuItem
            // 
            this.tThêmToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("tThêmToolStripMenuItem.Image")));
            this.tThêmToolStripMenuItem.Name = "tThêmToolStripMenuItem";
            this.tThêmToolStripMenuItem.Size = new System.Drawing.Size(96, 32);
            this.tThêmToolStripMenuItem.Text = "Thêm";
            // 
            // lưuToolStripMenuItem
            // 
            this.lưuToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("lưuToolStripMenuItem.Image")));
            this.lưuToolStripMenuItem.Name = "lưuToolStripMenuItem";
            this.lưuToolStripMenuItem.Size = new System.Drawing.Size(81, 32);
            this.lưuToolStripMenuItem.Text = "Lưu";
            // 
            // khôngLưuToolStripMenuItem
            // 
            this.khôngLưuToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("khôngLưuToolStripMenuItem.Image")));
            this.khôngLưuToolStripMenuItem.Name = "khôngLưuToolStripMenuItem";
            this.khôngLưuToolStripMenuItem.Size = new System.Drawing.Size(134, 32);
            this.khôngLưuToolStripMenuItem.Text = "Không lưu";
            // 
            // sửaToolStripMenuItem
            // 
            this.sửaToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("sửaToolStripMenuItem.Image")));
            this.sửaToolStripMenuItem.Name = "sửaToolStripMenuItem";
            this.sửaToolStripMenuItem.Size = new System.Drawing.Size(82, 32);
            this.sửaToolStripMenuItem.Text = "Sửa";
            // 
            // xóaToolStripMenuItem
            // 
            this.xóaToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("xóaToolStripMenuItem.Image")));
            this.xóaToolStripMenuItem.Name = "xóaToolStripMenuItem";
            this.xóaToolStripMenuItem.Size = new System.Drawing.Size(83, 32);
            this.xóaToolStripMenuItem.Text = "Xóa";
            // 
            // xuấtExcelToolStripMenuItem
            // 
            this.xuấtExcelToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("xuấtExcelToolStripMenuItem.Image")));
            this.xuấtExcelToolStripMenuItem.Name = "xuấtExcelToolStripMenuItem";
            this.xuấtExcelToolStripMenuItem.Size = new System.Drawing.Size(131, 32);
            this.xuấtExcelToolStripMenuItem.Text = "Xuất Excel";
            // 
            // thoátToolStripMenuItem
            // 
            this.thoátToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("thoátToolStripMenuItem.Image")));
            this.thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            this.thoátToolStripMenuItem.Size = new System.Drawing.Size(97, 32);
            this.thoátToolStripMenuItem.Text = "Thoát";
            // 
            // frmcheckout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 706);
            this.Controls.Add(this.menuStrip2);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.txtRoomInspection);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtservice);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.label3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "frmcheckout";
            this.Text = "Trả phòng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.TextBox txtservice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRoomInspection;
        private System.Windows.Forms.DataGridViewTextBoxColumn room;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomType;
        private System.Windows.Forms.DataGridViewTextBoxColumn RoomInspection;
        private System.Windows.Forms.DataGridViewTextBoxColumn service;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem tThêmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lưuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem khôngLưuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sửaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xóaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xuấtExcelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem thoátToolStripMenuItem;
    }
}