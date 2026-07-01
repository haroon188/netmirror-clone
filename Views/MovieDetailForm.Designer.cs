namespace NetMirrorWinForms.Views
{
    partial class MovieDetailForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.contentPanel = new System.Windows.Forms.Panel();
            this._posterBox = new System.Windows.Forms.PictureBox();
            this.statsLabel = new System.Windows.Forms.Label();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.metaLabel = new System.Windows.Forms.Label();
            this.descLabel = new System.Windows.Forms.Label();
            this.watchBtn = new System.Windows.Forms.Button();
            this.trailerBtn = new System.Windows.Forms.Button();
            this._myListBtn = new System.Windows.Forms.Button();
            this._downloadBtn = new System.Windows.Forms.Button();
            this.castLabel = new System.Windows.Forms.Label();
            this.genresLabel = new System.Windows.Forms.Label();
            this.contentPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._posterBox)).BeginInit();
            this.SuspendLayout();
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(16, 21, 28);
            this.contentPanel.Controls.Add(this._posterBox);
            this.contentPanel.Controls.Add(this.statsLabel);
            this.contentPanel.Controls.Add(this.rightPanel);
            this.contentPanel.Location = new System.Drawing.Point(4, 4);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1016, 633);
            this.contentPanel.TabIndex = 0;
            // 
            // _posterBox
            // 
            this._posterBox.BackColor = System.Drawing.Color.FromArgb(25, 30, 40);
            this._posterBox.Location = new System.Drawing.Point(0, 0);
            this._posterBox.Name = "_posterBox";
            this._posterBox.Size = new System.Drawing.Size(360, 540);
            this._posterBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._posterBox.TabIndex = 0;
            this._posterBox.TabStop = false;
            // 
            // statsLabel
            // 
            this.statsLabel.AutoSize = true;
            this.statsLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.statsLabel.ForeColor = System.Drawing.Color.Gray;
            this.statsLabel.Location = new System.Drawing.Point(20, 560);
            this.statsLabel.Name = "statsLabel";
            this.statsLabel.Size = new System.Drawing.Size(250, 21);
            this.statsLabel.TabIndex = 1;
            this.statsLabel.Text = "Release:  |  Rating:  |  Full HD";
            // 
            // rightPanel
            // 
            this.rightPanel.AutoScroll = true;
            this.rightPanel.Controls.Add(this.titleLabel);
            this.rightPanel.Controls.Add(this.metaLabel);
            this.rightPanel.Controls.Add(this.descLabel);
            this.rightPanel.Controls.Add(this.watchBtn);
            this.rightPanel.Controls.Add(this.trailerBtn);
            this.rightPanel.Controls.Add(this._myListBtn);
            this.rightPanel.Controls.Add(this._downloadBtn);
            this.rightPanel.Controls.Add(this.castLabel);
            this.rightPanel.Controls.Add(this.genresLabel);
            this.rightPanel.Location = new System.Drawing.Point(360, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Padding = new System.Windows.Forms.Padding(40);
            this.rightPanel.Size = new System.Drawing.Size(656, 633);
            this.rightPanel.TabIndex = 2;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(40, 40);
            this.titleLabel.MaximumSize = new System.Drawing.Size(550, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(220, 59);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Movie Title";
            // 
            // metaLabel
            // 
            this.metaLabel.AutoSize = true;
            this.metaLabel.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.metaLabel.ForeColor = System.Drawing.Color.Gray;
            this.metaLabel.Location = new System.Drawing.Point(40, 110);
            this.metaLabel.Name = "metaLabel";
            this.metaLabel.Size = new System.Drawing.Size(180, 25);
            this.metaLabel.TabIndex = 1;
            this.metaLabel.Text = "2024 • 120min • ⭐ 8.5";
            // 
            // descLabel
            // 
            this.descLabel.AutoSize = true;
            this.descLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.descLabel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.descLabel.Location = new System.Drawing.Point(40, 160);
            this.descLabel.MaximumSize = new System.Drawing.Size(550, 0);
            this.descLabel.Name = "descLabel";
            this.descLabel.Size = new System.Drawing.Size(150, 21);
            this.descLabel.TabIndex = 2;
            this.descLabel.Text = "Movie description...";
            // 
            // watchBtn
            // 
            this.watchBtn.BackColor = System.Drawing.Color.FromArgb(229, 9, 20);
            this.watchBtn.FlatAppearance.BorderSize = 0;
            this.watchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.watchBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.watchBtn.ForeColor = System.Drawing.Color.White;
            this.watchBtn.Location = new System.Drawing.Point(40, 230);
            this.watchBtn.Name = "watchBtn";
            this.watchBtn.Size = new System.Drawing.Size(140, 45);
            this.watchBtn.TabIndex = 3;
            this.watchBtn.Text = "▶ Watch Now";
            this.watchBtn.UseVisualStyleBackColor = false;
            this.watchBtn.Click += new System.EventHandler(this.WatchClick);
            // 
            // trailerBtn
            // 
            this.trailerBtn.BackColor = System.Drawing.Color.FromArgb(31, 37, 47);
            this.trailerBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.trailerBtn.ForeColor = System.Drawing.Color.White;
            this.trailerBtn.Location = new System.Drawing.Point(190, 230);
            this.trailerBtn.Name = "trailerBtn";
            this.trailerBtn.Size = new System.Drawing.Size(100, 45);
            this.trailerBtn.TabIndex = 4;
            this.trailerBtn.Text = "Trailer";
            this.trailerBtn.UseVisualStyleBackColor = false;
            this.trailerBtn.Click += new System.EventHandler(this.TrailerClick);
            // 
            // _myListBtn
            // 
            this._myListBtn.BackColor = System.Drawing.Color.FromArgb(31, 37, 47);
            this._myListBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._myListBtn.ForeColor = System.Drawing.Color.White;
            this._myListBtn.Location = new System.Drawing.Point(300, 230);
            this._myListBtn.Name = "_myListBtn";
            this._myListBtn.Size = new System.Drawing.Size(120, 45);
            this._myListBtn.TabIndex = 5;
            this._myListBtn.Text = "+ My List";
            this._myListBtn.UseVisualStyleBackColor = false;
            // 
            // _downloadBtn
            // 
            this._downloadBtn.BackColor = System.Drawing.Color.FromArgb(31, 37, 47);
            this._downloadBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._downloadBtn.ForeColor = System.Drawing.Color.White;
            this._downloadBtn.Location = new System.Drawing.Point(430, 230);
            this._downloadBtn.Name = "_downloadBtn";
            this._downloadBtn.Size = new System.Drawing.Size(120, 45);
            this._downloadBtn.TabIndex = 6;
            this._downloadBtn.Text = "⬇️ Download";
            this._downloadBtn.UseVisualStyleBackColor = false;
            this._downloadBtn.Click += new System.EventHandler(this.DownloadClick);
            // 
            // castLabel
            // 
            this.castLabel.AutoSize = true;
            this.castLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.castLabel.ForeColor = System.Drawing.Color.Gray;
            this.castLabel.Location = new System.Drawing.Point(40, 300);
            this.castLabel.MaximumSize = new System.Drawing.Size(550, 0);
            this.castLabel.Name = "castLabel";
            this.castLabel.Size = new System.Drawing.Size(50, 20);
            this.castLabel.TabIndex = 7;
            this.castLabel.Text = "Cast:";
            // 
            // genresLabel
            // 
            this.genresLabel.AutoSize = true;
            this.genresLabel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.genresLabel.ForeColor = System.Drawing.Color.Gray;
            this.genresLabel.Location = new System.Drawing.Point(40, 330);
            this.genresLabel.MaximumSize = new System.Drawing.Size(550, 0);
            this.genresLabel.Name = "genresLabel";
            this.genresLabel.Size = new System.Drawing.Size(62, 20);
            this.genresLabel.TabIndex = 8;
            this.genresLabel.Text = "Genres:";
            // 
            // MovieDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 641);
            this.Controls.Add(this.contentPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MovieDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Movie Detail";
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.rightPanel.ResumeLayout(false);
            this.rightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._posterBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.PictureBox _posterBox;
        private System.Windows.Forms.Label statsLabel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label metaLabel;
        private System.Windows.Forms.Label descLabel;
        private System.Windows.Forms.Button watchBtn;
        private System.Windows.Forms.Button trailerBtn;
        private System.Windows.Forms.Button _myListBtn;
        private System.Windows.Forms.Button _downloadBtn;
        private System.Windows.Forms.Label castLabel;
        private System.Windows.Forms.Label genresLabel;
    }
}
