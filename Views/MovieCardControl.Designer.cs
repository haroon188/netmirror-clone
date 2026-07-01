namespace NetMirrorWinForms.Views
{
    partial class MovieCardControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this._posterBox = new System.Windows.Forms.PictureBox();
            this._overlayPanel = new System.Windows.Forms.Panel();
            this.playBtn = new System.Windows.Forms.Button();
            this._titleLabel = new System.Windows.Forms.Label();
            this._metaLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._posterBox)).BeginInit();
            this._overlayPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _posterBox
            // 
            this._posterBox.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this._posterBox.Location = new System.Drawing.Point(0, 0);
            this._posterBox.Name = "_posterBox";
            this._posterBox.Size = new System.Drawing.Size(180, 260);
            this._posterBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._posterBox.TabIndex = 0;
            this._posterBox.TabStop = false;
            // 
            // _overlayPanel
            // 
            this._overlayPanel.BackColor = System.Drawing.Color.FromArgb(180, 0, 0, 0);
            this._overlayPanel.Controls.Add(this.playBtn);
            this._overlayPanel.Location = new System.Drawing.Point(0, 0);
            this._overlayPanel.Name = "_overlayPanel";
            this._overlayPanel.Size = new System.Drawing.Size(180, 260);
            this._overlayPanel.TabIndex = 1;
            this._overlayPanel.Visible = false;
            // 
            // playBtn
            // 
            this.playBtn.BackColor = System.Drawing.Color.FromArgb(229, 9, 20);
            this.playBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playBtn.FlatAppearance.BorderSize = 0;
            this.playBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.playBtn.ForeColor = System.Drawing.Color.White;
            this.playBtn.Location = new System.Drawing.Point(70, 110);
            this.playBtn.Name = "playBtn";
            this.playBtn.Size = new System.Drawing.Size(40, 40);
            this.playBtn.TabIndex = 0;
            this.playBtn.Text = "▶";
            this.playBtn.UseVisualStyleBackColor = false;
            // 
            // _titleLabel
            // 
            this._titleLabel.AutoEllipsis = true;
            this._titleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._titleLabel.ForeColor = System.Drawing.Color.White;
            this._titleLabel.Location = new System.Drawing.Point(0, 265);
            this._titleLabel.Name = "_titleLabel";
            this._titleLabel.Size = new System.Drawing.Size(180, 20);
            this._titleLabel.TabIndex = 2;
            this._titleLabel.Text = "Movie Title";
            // 
            // _metaLabel
            // 
            this._metaLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._metaLabel.ForeColor = System.Drawing.Color.Gray;
            this._metaLabel.Location = new System.Drawing.Point(0, 285);
            this._metaLabel.Name = "_metaLabel";
            this._metaLabel.Size = new System.Drawing.Size(180, 20);
            this._metaLabel.TabIndex = 3;
            this._metaLabel.Text = "2024 • ⭐ 8.5";
            // 
            // MovieCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.Controls.Add(this._overlayPanel);
            this.Controls.Add(this._posterBox);
            this.Controls.Add(this._titleLabel);
            this.Controls.Add(this._metaLabel);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.Name = "MovieCardControl";
            this.Size = new System.Drawing.Size(180, 310);
            ((System.ComponentModel.ISupportInitialize)(this._posterBox)).EndInit();
            this._overlayPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox _posterBox;
        private System.Windows.Forms.Panel _overlayPanel;
        private System.Windows.Forms.Button playBtn;
        private System.Windows.Forms.Label _titleLabel;
        private System.Windows.Forms.Label _metaLabel;
    }
}
