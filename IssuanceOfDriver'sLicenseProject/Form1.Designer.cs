namespace OrgenalProject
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.applicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.newDrivingLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalLicToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reNewDrivingLicensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.rePlacementForLosterDemagedLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.reLeaseDatainedDrivingLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reTakeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.manageApplivationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.manageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageApplicationTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manangeTestTupesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.peopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acountSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.singUpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button1 = new System.Windows.Forms.Button();
            this.localLicenseDrivingApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.internationalLicenseDrivingApplicationsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.applicationToolStripMenuItem,
            this.peopleToolStripMenuItem,
            this.userToolStripMenuItem,
            this.acountSettingsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip1.Size = new System.Drawing.Size(1680, 46);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.UseWaitCursor = true;
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            this.menuStrip1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.menuStrip1_MouseMove);
            // 
            // applicationToolStripMenuItem
            // 
            this.applicationToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.applicationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.toolStripSeparator3,
            this.manageApplivationsToolStripMenuItem,
            this.toolStripSeparator4,
            this.manageToolStripMenuItem,
            this.manageApplicationTypesToolStripMenuItem,
            this.manangeTestTupesToolStripMenuItem});
            this.applicationToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.cms;
            this.applicationToolStripMenuItem.Name = "applicationToolStripMenuItem";
            this.applicationToolStripMenuItem.Size = new System.Drawing.Size(212, 42);
            this.applicationToolStripMenuItem.Text = "Application";
            this.applicationToolStripMenuItem.Click += new System.EventHandler(this.applicationToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newDrivingLicensesToolStripMenuItem,
            this.reNewDrivingLicensesToolStripMenuItem,
            this.toolStripSeparator1,
            this.rePlacementForLosterDemagedLicenseToolStripMenuItem,
            this.toolStripSeparator2,
            this.reLeaseDatainedDrivingLicenseToolStripMenuItem,
            this.reTakeTestToolStripMenuItem});
            this.toolStripMenuItem2.Image = global::OrgenalProject.Properties.Resources.new_arrivals;
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(477, 46);
            this.toolStripMenuItem2.Text = "Driving Licens ";
            // 
            // newDrivingLicensesToolStripMenuItem
            // 
            this.newDrivingLicensesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localLicenseToolStripMenuItem,
            this.internationalLicToolStripMenuItem});
            this.newDrivingLicensesToolStripMenuItem.Name = "newDrivingLicensesToolStripMenuItem";
            this.newDrivingLicensesToolStripMenuItem.Size = new System.Drawing.Size(694, 46);
            this.newDrivingLicensesToolStripMenuItem.Text = "New Driving Licenses";
            // 
            // localLicenseToolStripMenuItem
            // 
            this.localLicenseToolStripMenuItem.Name = "localLicenseToolStripMenuItem";
            this.localLicenseToolStripMenuItem.Size = new System.Drawing.Size(403, 46);
            this.localLicenseToolStripMenuItem.Text = "Local License";
            this.localLicenseToolStripMenuItem.Click += new System.EventHandler(this.localLicenseToolStripMenuItem_Click);
            // 
            // internationalLicToolStripMenuItem
            // 
            this.internationalLicToolStripMenuItem.Name = "internationalLicToolStripMenuItem";
            this.internationalLicToolStripMenuItem.Size = new System.Drawing.Size(403, 46);
            this.internationalLicToolStripMenuItem.Text = "International License";
            this.internationalLicToolStripMenuItem.Click += new System.EventHandler(this.internationalLicToolStripMenuItem_Click);
            // 
            // reNewDrivingLicensesToolStripMenuItem
            // 
            this.reNewDrivingLicensesToolStripMenuItem.Name = "reNewDrivingLicensesToolStripMenuItem";
            this.reNewDrivingLicensesToolStripMenuItem.Size = new System.Drawing.Size(694, 46);
            this.reNewDrivingLicensesToolStripMenuItem.Text = "Re_New Driving Licenses";
            this.reNewDrivingLicensesToolStripMenuItem.Click += new System.EventHandler(this.reNewDrivingLicensesToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(691, 6);
            // 
            // rePlacementForLosterDemagedLicenseToolStripMenuItem
            // 
            this.rePlacementForLosterDemagedLicenseToolStripMenuItem.Name = "rePlacementForLosterDemagedLicenseToolStripMenuItem";
            this.rePlacementForLosterDemagedLicenseToolStripMenuItem.Size = new System.Drawing.Size(694, 46);
            this.rePlacementForLosterDemagedLicenseToolStripMenuItem.Text = "Re_Placement For Loster Demaged License ";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(691, 6);
            // 
            // reLeaseDatainedDrivingLicenseToolStripMenuItem
            // 
            this.reLeaseDatainedDrivingLicenseToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.location;
            this.reLeaseDatainedDrivingLicenseToolStripMenuItem.Name = "reLeaseDatainedDrivingLicenseToolStripMenuItem";
            this.reLeaseDatainedDrivingLicenseToolStripMenuItem.Size = new System.Drawing.Size(694, 46);
            this.reLeaseDatainedDrivingLicenseToolStripMenuItem.Text = "Re_Lease Datained Driving License";
            // 
            // reTakeTestToolStripMenuItem
            // 
            this.reTakeTestToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.world_asia;
            this.reTakeTestToolStripMenuItem.Name = "reTakeTestToolStripMenuItem";
            this.reTakeTestToolStripMenuItem.Size = new System.Drawing.Size(694, 46);
            this.reTakeTestToolStripMenuItem.Text = "Re_Take Test ";
            this.reTakeTestToolStripMenuItem.Click += new System.EventHandler(this.reTakeTestToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(474, 6);
            // 
            // manageApplivationsToolStripMenuItem
            // 
            this.manageApplivationsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localLicenseDrivingApplicationsToolStripMenuItem,
            this.internationalLicenseDrivingApplicationsToolStripMenuItem});
            this.manageApplivationsToolStripMenuItem.Name = "manageApplivationsToolStripMenuItem";
            this.manageApplivationsToolStripMenuItem.Size = new System.Drawing.Size(477, 46);
            this.manageApplivationsToolStripMenuItem.Text = "Manage Applications";
            this.manageApplivationsToolStripMenuItem.Click += new System.EventHandler(this.manageApplivationsToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(474, 6);
            // 
            // manageToolStripMenuItem
            // 
            this.manageToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.prototype;
            this.manageToolStripMenuItem.Name = "manageToolStripMenuItem";
            this.manageToolStripMenuItem.Size = new System.Drawing.Size(477, 46);
            this.manageToolStripMenuItem.Text = "Driving Livrnses Services ";
            this.manageToolStripMenuItem.Click += new System.EventHandler(this.manageToolStripMenuItem_Click);
            // 
            // manageApplicationTypesToolStripMenuItem
            // 
            this.manageApplicationTypesToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.copy2;
            this.manageApplicationTypesToolStripMenuItem.Name = "manageApplicationTypesToolStripMenuItem";
            this.manageApplicationTypesToolStripMenuItem.Size = new System.Drawing.Size(477, 46);
            this.manageApplicationTypesToolStripMenuItem.Text = "Manage Application Types";
            this.manageApplicationTypesToolStripMenuItem.Click += new System.EventHandler(this.manageApplicationTypesToolStripMenuItem_Click);
            // 
            // manangeTestTupesToolStripMenuItem
            // 
            this.manangeTestTupesToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.test;
            this.manangeTestTupesToolStripMenuItem.Name = "manangeTestTupesToolStripMenuItem";
            this.manangeTestTupesToolStripMenuItem.Size = new System.Drawing.Size(477, 46);
            this.manangeTestTupesToolStripMenuItem.Text = "Manange Test Types";
            this.manangeTestTupesToolStripMenuItem.Click += new System.EventHandler(this.manangeTestTupesToolStripMenuItem_Click);
            // 
            // peopleToolStripMenuItem
            // 
            this.peopleToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.patient1;
            this.peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            this.peopleToolStripMenuItem.Size = new System.Drawing.Size(147, 44);
            this.peopleToolStripMenuItem.Text = "People";
            this.peopleToolStripMenuItem.Click += new System.EventHandler(this.peopleToolStripMenuItem_Click);
            // 
            // userToolStripMenuItem
            // 
            this.userToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.users;
            this.userToolStripMenuItem.Name = "userToolStripMenuItem";
            this.userToolStripMenuItem.Size = new System.Drawing.Size(123, 44);
            this.userToolStripMenuItem.Text = "User ";
            this.userToolStripMenuItem.Click += new System.EventHandler(this.userToolStripMenuItem_Click);
            // 
            // acountSettingsToolStripMenuItem
            // 
            this.acountSettingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.singUpToolStripMenuItem});
            this.acountSettingsToolStripMenuItem.Image = global::OrgenalProject.Properties.Resources.settings;
            this.acountSettingsToolStripMenuItem.Name = "acountSettingsToolStripMenuItem";
            this.acountSettingsToolStripMenuItem.Size = new System.Drawing.Size(266, 44);
            this.acountSettingsToolStripMenuItem.Text = "Acount Settings";
            // 
            // singUpToolStripMenuItem
            // 
            this.singUpToolStripMenuItem.Name = "singUpToolStripMenuItem";
            this.singUpToolStripMenuItem.Size = new System.Drawing.Size(216, 46);
            this.singUpToolStripMenuItem.Text = "singUp";
            this.singUpToolStripMenuItem.Click += new System.EventHandler(this.singUpToolStripMenuItem_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.BackgroundImage = global::OrgenalProject.Properties.Resources.close;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.Location = new System.Drawing.Point(1573, 111);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(116, 69);
            this.button1.TabIndex = 1;
            this.button1.Text = " ";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.UseWaitCursor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // localLicenseDrivingApplicationsToolStripMenuItem
            // 
            this.localLicenseDrivingApplicationsToolStripMenuItem.Name = "localLicenseDrivingApplicationsToolStripMenuItem";
            this.localLicenseDrivingApplicationsToolStripMenuItem.Size = new System.Drawing.Size(685, 46);
            this.localLicenseDrivingApplicationsToolStripMenuItem.Text = "Local License Driving Applications";
            this.localLicenseDrivingApplicationsToolStripMenuItem.Click += new System.EventHandler(this.localLicenseDrivingApplicationsToolStripMenuItem_Click);
            // 
            // internationalLicenseDrivingApplicationsToolStripMenuItem
            // 
            this.internationalLicenseDrivingApplicationsToolStripMenuItem.Name = "internationalLicenseDrivingApplicationsToolStripMenuItem";
            this.internationalLicenseDrivingApplicationsToolStripMenuItem.Size = new System.Drawing.Size(685, 46);
            this.internationalLicenseDrivingApplicationsToolStripMenuItem.Text = "International License Driving Applications";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1680, 935);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip1);
            this.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Maen Screen";
            this.UseWaitCursor = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem peopleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acountSettingsToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ToolStripMenuItem singUpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem applicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem manageApplicationTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manangeTestTupesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDrivingLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalLicToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reNewDrivingLicensesToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem rePlacementForLosterDemagedLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem reLeaseDatainedDrivingLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reTakeTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageApplivationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem localLicenseDrivingApplicationsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem internationalLicenseDrivingApplicationsToolStripMenuItem;
    }
}

