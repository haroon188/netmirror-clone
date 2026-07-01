namespace NetMirrorWinForms.Views
{
    partial class MainForm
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
        /// Required method for designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._headerPanel = new System.Windows.Forms.Panel();
            this._searchBox = new System.Windows.Forms.TextBox();
            this._contentPanel = new System.Windows.Forms.Panel();
            this._heroPanel = new System.Windows.Forms.Panel();
            this._heroPictureBox = new System.Windows.Forms.PictureBox();
            this._heroTitle = new System.Windows.Forms.Label();
            this._heroDesc = new System.Windows.Forms.Label();
            this._sectionsPanel = new System.Windows.Forms.Panel();
            this._headerPanel.SuspendLayout();
            this._contentPanel.SuspendLayout();
            this._heroPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._heroPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // _headerPanel
            // 
            this._headerPanel.BackColor = System.Drawing.Color.FromArgb(14, 18, 24);
            this._headerPanel.Controls.Add(this._searchBox);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Location = new System.Drawing.Point(0, 0);
            this._headerPanel.Name = "_headerPanel";
            this._headerPanel.Size = new System.Drawing.Size(1440, 72);
            this._headerPanel.TabIndex = 0;
            // 
            // _searchBox
            // 
            this._searchBox.BackColor = System.Drawing.Color.FromArgb(26, 31, 40);
            this._searchBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._searchBox.ForeColor = System.Drawing.Color.White;
            this._searchBox.Location = new System.Drawing.Point(1150, 25);
            this._searchBox.Name = "_searchBox";
            this._searchBox.Size = new System.Drawing.Size(200, 25);
            this._searchBox.TabIndex = 0;
            this._searchBox.TextChanged += new System.EventHandler(this.SearchChanged);
            // 
            // _contentPanel
            // 
            this._contentPanel.AutoScroll = true;
            this._contentPanel.Controls.Add(this._sectionsPanel);
            this._contentPanel.Controls.Add(this._heroPanel);
            this._contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._contentPanel.Location = new System.Drawing.Point(0, 72);
            this._contentPanel.Name = "_contentPanel";
            this._contentPanel.Size = new System.Drawing.Size(1440, 828);
            this._contentPanel.TabIndex = 1;
            // 
            // _heroPanel
            // 
            this._heroPanel.BackColor = System.Drawing.Color.FromArgb(20, 20, 25);
            this._heroPanel.Controls.Add(this._heroPictureBox);
            this._heroPanel.Location = new System.Drawing.Point(50, 20);
            this._heroPanel.Name = "_heroPanel";
            this._heroPanel.Size = new System.Drawing.Size(1340, 500);
            this._heroPanel.TabIndex = 0;
            // 
            // _heroPictureBox
            // 
            this._heroPictureBox.Controls.Add(this._heroTitle);
            this._heroPictureBox.Controls.Add(this._heroDesc);
            this._heroPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._heroPictureBox.Location = new System.Drawing.Point(0, 0);
            this._heroPictureBox.Name = "_heroPictureBox";
            this._heroPictureBox.Size = new System.Drawing.Size(1340, 500);
            this._heroPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._heroPictureBox.TabIndex = 0;
            this._heroPictureBox.TabStop = false;
            // 
            // _heroTitle
            // 
            this._heroTitle.AutoSize = true;
            this._heroTitle.BackColor = System.Drawing.Color.Transparent;
            this._heroTitle.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this._heroTitle.ForeColor = System.Drawing.Color.White;
            this._heroTitle.Location = new System.Drawing.Point(50, 280);
            this._heroTitle.Name = "_heroTitle";
            this._heroTitle.Size = new System.Drawing.Size(0, 65);
            this._heroTitle.TabIndex = 0;
            // 
            // _heroDesc
            // 
            this._heroDesc.BackColor = System.Drawing.Color.Transparent;
            this._heroDesc.Font = new System.Drawing.Font("Segoe UI", 12F);
            this._heroDesc.ForeColor = System.Drawing.Color.LightGray;
            this._heroDesc.Location = new System.Drawing.Point(50, 360);
            this._heroDesc.Name = "_heroDesc";
            this._heroDesc.Size = new System.Drawing.Size(600, 80);
            this._heroDesc.TabIndex = 1;
            // 
            // _sectionsPanel
            // 
            this._sectionsPanel.AutoSize = true;
            this._sectionsPanel.Location = new System.Drawing.Point(50, 560);
            this._sectionsPanel.Name = "_sectionsPanel";
            this._sectionsPanel.Size = new System.Drawing.Size(1340, 200);
            this._sectionsPanel.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(11, 14, 19);
            this.ClientSize = new System.Drawing.Size(1440, 900);
            this.Controls.Add(this._contentPanel);
            this.Controls.Add(this._headerPanel);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NetMirror - Watch TV Shows Online";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._contentPanel.ResumeLayout(false);
            this._contentPanel.PerformLayout();
            this._heroPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._heroPictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.TextBox _searchBox;
        private System.Windows.Forms.Panel _contentPanel;
        private System.Windows.Forms.Panel _heroPanel;
        private System.Windows.Forms.PictureBox _heroPictureBox;
        private System.Windows.Forms.Label _heroTitle;
        private System.Windows.Forms.Label _heroDesc;
        private System.Windows.Forms.Panel _sectionsPanel;
    }
}
