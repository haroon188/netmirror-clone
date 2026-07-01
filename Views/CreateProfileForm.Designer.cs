namespace NetMirrorWinForms.Views
{
    partial class CreateProfileForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.descLabel = new System.Windows.Forms.Label();
            this._previewBox = new System.Windows.Forms.PictureBox();
            this._nameTextBox = new System.Windows.Forms.TextBox();
            this.colorLabel = new System.Windows.Forms.Label();
            this.saveBtn = new System.Windows.Forms.Button();
            this.cancelBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._previewBox)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Location = new System.Drawing.Point(40, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(193, 45);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Add Profile";
            // 
            // descLabel
            // 
            this.descLabel.AutoSize = true;
            this.descLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.descLabel.ForeColor = System.Drawing.Color.Gray;
            this.descLabel.Location = new System.Drawing.Point(45, 65);
            this.descLabel.Name = "descLabel";
            this.descLabel.Size = new System.Drawing.Size(378, 21);
            this.descLabel.TabIndex = 1;
            this.descLabel.Text = "Add a profile for another person watching NetMirror.";
            // 
            // _previewBox
            // 
            this._previewBox.Location = new System.Drawing.Point(45, 110);
            this._previewBox.Name = "_previewBox";
            this._previewBox.Size = new System.Drawing.Size(100, 100);
            this._previewBox.TabIndex = 2;
            this._previewBox.TabStop = false;
            // 
            // _nameTextBox
            // 
            this._nameTextBox.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this._nameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._nameTextBox.Font = new System.Drawing.Font("Segoe UI", 14F);
            this._nameTextBox.ForeColor = System.Drawing.Color.White;
            this._nameTextBox.Location = new System.Drawing.Point(160, 145);
            this._nameTextBox.Name = "_nameTextBox";
            this._nameTextBox.Size = new System.Drawing.Size(280, 32);
            this._nameTextBox.TabIndex = 3;
            // 
            // colorLabel
            // 
            this.colorLabel.AutoSize = true;
            this.colorLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.colorLabel.ForeColor = System.Drawing.Color.Gray;
            this.colorLabel.Location = new System.Drawing.Point(45, 230);
            this.colorLabel.Name = "colorLabel";
            this.colorLabel.Size = new System.Drawing.Size(145, 21);
            this.colorLabel.TabIndex = 4;
            this.colorLabel.Text = "Choose Icon Color:";
            // 
            // saveBtn
            // 
            this.saveBtn.BackColor = System.Drawing.Color.White;
            this.saveBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.saveBtn.ForeColor = System.Drawing.Color.Black;
            this.saveBtn.Location = new System.Drawing.Point(45, 300);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(100, 40);
            this.saveBtn.TabIndex = 5;
            this.saveBtn.Text = "SAVE";
            this.saveBtn.UseVisualStyleBackColor = false;
            this.saveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            // 
            // cancelBtn
            // 
            this.cancelBtn.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.cancelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.cancelBtn.ForeColor = System.Drawing.Color.Gray;
            this.cancelBtn.Location = new System.Drawing.Point(160, 300);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(100, 40);
            this.cancelBtn.TabIndex = 6;
            this.cancelBtn.Text = "CANCEL";
            this.cancelBtn.UseVisualStyleBackColor = false;
            // 
            // CreateProfileForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Controls.Add(this.cancelBtn);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.colorLabel);
            this.Controls.Add(this._nameTextBox);
            this.Controls.Add(this._previewBox);
            this.Controls.Add(this.descLabel);
            this.Controls.Add(this.titleLabel);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CreateProfileForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Profile";
            ((System.ComponentModel.ISupportInitialize)(this._previewBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descLabel;
        private System.Windows.Forms.Label colorLabel;
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.PictureBox _previewBox;
        private System.Windows.Forms.TextBox _nameTextBox;
    }
}
