namespace TranslationApp
{
    partial class MainForm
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
            this.txtSourceText = new System.Windows.Forms.TextBox();
            this.txtTranslatedText = new System.Windows.Forms.TextBox();
            this.cmbSourceLanguage = new System.Windows.Forms.ComboBox();
            this.cmbTargetLanguage = new System.Windows.Forms.ComboBox();
            this.btnTranslate = new System.Windows.Forms.Button();
            this.btnSwapLanguages = new System.Windows.Forms.Button();
            this.lblSource = new System.Windows.Forms.Label();
            this.lblTarget = new System.Windows.Forms.Label();
            this.SuspendLayout();
            
            // txtSourceText
            this.txtSourceText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.txtSourceText.Location = new System.Drawing.Point(12, 41);
            this.txtSourceText.Multiline = true;
            this.txtSourceText.Name = "txtSourceText";
            this.txtSourceText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSourceText.Size = new System.Drawing.Size(350, 200);
            this.txtSourceText.TabIndex = 0;
            
            // txtTranslatedText
            this.txtTranslatedText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTranslatedText.Location = new System.Drawing.Point(438, 41);
            this.txtTranslatedText.Multiline = true;
            this.txtTranslatedText.Name = "txtTranslatedText";
            this.txtTranslatedText.ReadOnly = true;
            this.txtTranslatedText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTranslatedText.Size = new System.Drawing.Size(350, 200);
            this.txtTranslatedText.TabIndex = 1;
            
            // cmbSourceLanguage
            this.cmbSourceLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSourceLanguage.FormattingEnabled = true;
            this.cmbSourceLanguage.Location = new System.Drawing.Point(12, 12);
            this.cmbSourceLanguage.Name = "cmbSourceLanguage";
            this.cmbSourceLanguage.Size = new System.Drawing.Size(150, 23);
            this.cmbSourceLanguage.TabIndex = 2;
            
            // cmbTargetLanguage
            this.cmbTargetLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTargetLanguage.FormattingEnabled = true;
            this.cmbTargetLanguage.Location = new System.Drawing.Point(438, 12);
            this.cmbTargetLanguage.Name = "cmbTargetLanguage";
            this.cmbTargetLanguage.Size = new System.Drawing.Size(150, 23);
            this.cmbTargetLanguage.TabIndex = 3;
            
            // btnTranslate
            this.btnTranslate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnTranslate.Location = new System.Drawing.Point(368, 120);
            this.btnTranslate.Name = "btnTranslate";
            this.btnTranslate.Size = new System.Drawing.Size(64, 40);
            this.btnTranslate.TabIndex = 4;
            this.btnTranslate.Text = "Çevir";
            this.btnTranslate.UseVisualStyleBackColor = true;
            
            // btnSwapLanguages
            this.btnSwapLanguages.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSwapLanguages.Location = new System.Drawing.Point(368, 40);
            this.btnSwapLanguages.Name = "btnSwapLanguages";
            this.btnSwapLanguages.Size = new System.Drawing.Size(64, 23);
            this.btnSwapLanguages.TabIndex = 5;
            this.btnSwapLanguages.Text = "⇄";
            this.btnSwapLanguages.UseVisualStyleBackColor = true;
            
            // lblSource
            this.lblSource.AutoSize = true;
            this.lblSource.Location = new System.Drawing.Point(12, 23);
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(0, 15);
            this.lblSource.TabIndex = 6;
            
            // lblTarget
            this.lblTarget.AutoSize = true;
            this.lblTarget.Location = new System.Drawing.Point(438, 23);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(0, 15);
            this.lblTarget.TabIndex = 7;
            
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 253);
            this.Controls.Add(this.lblTarget);
            this.Controls.Add(this.lblSource);
            this.Controls.Add(this.btnSwapLanguages);
            this.Controls.Add(this.btnTranslate);
            this.Controls.Add(this.cmbTargetLanguage);
            this.Controls.Add(this.cmbSourceLanguage);
            this.Controls.Add(this.txtTranslatedText);
            this.Controls.Add(this.txtSourceText);
            this.MinimumSize = new System.Drawing.Size(600, 292);
            this.Name = "MainForm";
            this.Text = "Çeviri Uygulaması";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtSourceText;
        private System.Windows.Forms.TextBox txtTranslatedText;
        private System.Windows.Forms.ComboBox cmbSourceLanguage;
        private System.Windows.Forms.ComboBox cmbTargetLanguage;
        private System.Windows.Forms.Button btnTranslate;
        private System.Windows.Forms.Button btnSwapLanguages;
        private System.Windows.Forms.Label lblSource;
        private System.Windows.Forms.Label lblTarget;
    }
}
