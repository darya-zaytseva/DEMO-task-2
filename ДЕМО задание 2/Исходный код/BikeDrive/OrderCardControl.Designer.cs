namespace BikeDrive
{
    partial class OrderCardControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.articleLabel = new System.Windows.Forms.Label();
            this.statusLabel = new System.Windows.Forms.Label();
            this.addressLabel = new System.Windows.Forms.Label();
            this.dateLabel = new System.Windows.Forms.Label();
            this.deliveryPanel = new System.Windows.Forms.Panel();
            this.deliveryLabel = new System.Windows.Forms.Label();
            this.deliveryPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // articleLabel
            // 
            this.articleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.articleLabel.AutoEllipsis = true;
            this.articleLabel.Location = new System.Drawing.Point(15, 10);
            this.articleLabel.Name = "articleLabel";
            this.articleLabel.Size = new System.Drawing.Size(760, 26);
            this.articleLabel.TabIndex = 0;
            this.articleLabel.Text = "label1";
            // 
            // statusLabel
            // 
            this.statusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusLabel.AutoEllipsis = true;
            this.statusLabel.Location = new System.Drawing.Point(15, 40);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(760, 24);
            this.statusLabel.TabIndex = 1;
            this.statusLabel.Text = "label1";
            // 
            // addressLabel
            // 
            this.addressLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.addressLabel.AutoEllipsis = true;
            this.addressLabel.Location = new System.Drawing.Point(15, 64);
            this.addressLabel.Name = "addressLabel";
            this.addressLabel.Size = new System.Drawing.Size(760, 24);
            this.addressLabel.TabIndex = 2;
            this.addressLabel.Text = "label1";
            // 
            // dateLabel
            // 
            this.dateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dateLabel.AutoEllipsis = true;
            this.dateLabel.Location = new System.Drawing.Point(15, 88);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(760, 24);
            this.dateLabel.TabIndex = 3;
            this.dateLabel.Text = "label1";
            // 
            // deliveryPanel
            // 
            this.deliveryPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.deliveryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.deliveryPanel.Controls.Add(this.deliveryLabel);
            this.deliveryPanel.Location = new System.Drawing.Point(800, 10);
            this.deliveryPanel.Name = "deliveryPanel";
            this.deliveryPanel.Size = new System.Drawing.Size(180, 100);
            this.deliveryPanel.TabIndex = 4;
            // 
            // deliveryLabel
            // 
            this.deliveryLabel.AutoSize = true;
            this.deliveryLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deliveryLabel.Location = new System.Drawing.Point(0, 0);
            this.deliveryLabel.Name = "deliveryLabel";
            this.deliveryLabel.Size = new System.Drawing.Size(35, 13);
            this.deliveryLabel.TabIndex = 0;
            this.deliveryLabel.Text = "label1";
            this.deliveryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // OrderCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.deliveryPanel);
            this.Controls.Add(this.dateLabel);
            this.Controls.Add(this.addressLabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.articleLabel);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.Name = "OrderCardControl";
            this.Size = new System.Drawing.Size(998, 123);
            this.deliveryPanel.ResumeLayout(false);
            this.deliveryPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label articleLabel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label addressLabel;
        private System.Windows.Forms.Label dateLabel;
        private System.Windows.Forms.Panel deliveryPanel;
        private System.Windows.Forms.Label deliveryLabel;
    }
}
