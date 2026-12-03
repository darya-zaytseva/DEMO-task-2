namespace BikeDrive
{
    partial class ProductCardControl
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
            this.photoBox = new System.Windows.Forms.PictureBox();
            this.titleLabel = new System.Windows.Forms.Label();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.manufacturerLabel = new System.Windows.Forms.Label();
            this.supplierLabel = new System.Windows.Forms.Label();
            this.pricePanel = new System.Windows.Forms.FlowLayoutPanel();
            this.priceCaptionLabel = new System.Windows.Forms.Label();
            this.oldPriceLabel = new System.Windows.Forms.Label();
            this.finalPriceLabel = new System.Windows.Forms.Label();
            this.unitLabel = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.discountPanel = new System.Windows.Forms.Panel();
            this.percentLabel = new System.Windows.Forms.Label();
            this.captionLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.photoBox)).BeginInit();
            this.pricePanel.SuspendLayout();
            this.discountPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // photoBox
            // 
            this.photoBox.BackColor = System.Drawing.Color.White;
            this.photoBox.Location = new System.Drawing.Point(12, 25);
            this.photoBox.Name = "photoBox";
            this.photoBox.Size = new System.Drawing.Size(210, 140);
            this.photoBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.photoBox.TabIndex = 0;
            this.photoBox.TabStop = false;
            // 
            // titleLabel
            // 
            this.titleLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.titleLabel.AutoEllipsis = true;
            this.titleLabel.Location = new System.Drawing.Point(235, 8);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(580, 24);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "label1";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.descriptionLabel.AutoEllipsis = true;
            this.descriptionLabel.Location = new System.Drawing.Point(235, 32);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(580, 24);
            this.descriptionLabel.TabIndex = 2;
            this.descriptionLabel.Text = "label1";
            this.descriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // manufacturerLabel
            // 
            this.manufacturerLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.manufacturerLabel.AutoEllipsis = true;
            this.manufacturerLabel.Location = new System.Drawing.Point(235, 56);
            this.manufacturerLabel.Name = "manufacturerLabel";
            this.manufacturerLabel.Size = new System.Drawing.Size(580, 24);
            this.manufacturerLabel.TabIndex = 3;
            this.manufacturerLabel.Text = "label1";
            this.manufacturerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // supplierLabel
            // 
            this.supplierLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.supplierLabel.AutoEllipsis = true;
            this.supplierLabel.Location = new System.Drawing.Point(235, 80);
            this.supplierLabel.Name = "supplierLabel";
            this.supplierLabel.Size = new System.Drawing.Size(580, 24);
            this.supplierLabel.TabIndex = 4;
            this.supplierLabel.Text = "label1";
            this.supplierLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pricePanel
            // 
            this.pricePanel.AutoSize = true;
            this.pricePanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pricePanel.Controls.Add(this.priceCaptionLabel);
            this.pricePanel.Controls.Add(this.oldPriceLabel);
            this.pricePanel.Controls.Add(this.finalPriceLabel);
            this.pricePanel.Location = new System.Drawing.Point(235, 104);
            this.pricePanel.Name = "pricePanel";
            this.pricePanel.Padding = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.pricePanel.Size = new System.Drawing.Size(111, 15);
            this.pricePanel.TabIndex = 5;
            this.pricePanel.WrapContents = false;
            // 
            // priceCaptionLabel
            // 
            this.priceCaptionLabel.AutoSize = true;
            this.priceCaptionLabel.Location = new System.Drawing.Point(3, 1);
            this.priceCaptionLabel.Margin = new System.Windows.Forms.Padding(0);
            this.priceCaptionLabel.Name = "priceCaptionLabel";
            this.priceCaptionLabel.Size = new System.Drawing.Size(35, 13);
            this.priceCaptionLabel.TabIndex = 0;
            this.priceCaptionLabel.Text = "label1";
            // 
            // oldPriceLabel
            // 
            this.oldPriceLabel.AutoSize = true;
            this.oldPriceLabel.Location = new System.Drawing.Point(38, 1);
            this.oldPriceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.oldPriceLabel.Name = "oldPriceLabel";
            this.oldPriceLabel.Size = new System.Drawing.Size(35, 13);
            this.oldPriceLabel.TabIndex = 1;
            this.oldPriceLabel.Text = "label1";
            // 
            // finalPriceLabel
            // 
            this.finalPriceLabel.AutoSize = true;
            this.finalPriceLabel.Location = new System.Drawing.Point(73, 1);
            this.finalPriceLabel.Margin = new System.Windows.Forms.Padding(0);
            this.finalPriceLabel.Name = "finalPriceLabel";
            this.finalPriceLabel.Size = new System.Drawing.Size(35, 13);
            this.finalPriceLabel.TabIndex = 2;
            this.finalPriceLabel.Text = "label1";
            // 
            // unitLabel
            // 
            this.unitLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.unitLabel.AutoEllipsis = true;
            this.unitLabel.Location = new System.Drawing.Point(235, 128);
            this.unitLabel.Name = "unitLabel";
            this.unitLabel.Size = new System.Drawing.Size(580, 24);
            this.unitLabel.TabIndex = 6;
            this.unitLabel.Text = "label1";
            this.unitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stockLabel
            // 
            this.stockLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.stockLabel.AutoEllipsis = true;
            this.stockLabel.Location = new System.Drawing.Point(235, 152);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(580, 24);
            this.stockLabel.TabIndex = 7;
            this.stockLabel.Text = "label1";
            this.stockLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // discountPanel
            // 
            this.discountPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.discountPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.discountPanel.Controls.Add(this.percentLabel);
            this.discountPanel.Controls.Add(this.captionLabel);
            this.discountPanel.Location = new System.Drawing.Point(825, 25);
            this.discountPanel.Name = "discountPanel";
            this.discountPanel.Size = new System.Drawing.Size(160, 140);
            this.discountPanel.TabIndex = 8;
            // 
            // percentLabel
            // 
            this.percentLabel.Location = new System.Drawing.Point(0, 65);
            this.percentLabel.Name = "percentLabel";
            this.percentLabel.Size = new System.Drawing.Size(158, 50);
            this.percentLabel.TabIndex = 1;
            this.percentLabel.Text = "label1";
            this.percentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // captionLabel
            // 
            this.captionLabel.Location = new System.Drawing.Point(0, 15);
            this.captionLabel.Name = "captionLabel";
            this.captionLabel.Size = new System.Drawing.Size(158, 50);
            this.captionLabel.TabIndex = 0;
            this.captionLabel.Text = "Действующая скидка";
            this.captionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProductCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.discountPanel);
            this.Controls.Add(this.stockLabel);
            this.Controls.Add(this.unitLabel);
            this.Controls.Add(this.pricePanel);
            this.Controls.Add(this.supplierLabel);
            this.Controls.Add(this.manufacturerLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.photoBox);
            this.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.Name = "ProductCardControl";
            this.Size = new System.Drawing.Size(1000, 190);
            ((System.ComponentModel.ISupportInitialize)(this.photoBox)).EndInit();
            this.pricePanel.ResumeLayout(false);
            this.pricePanel.PerformLayout();
            this.discountPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox photoBox;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label manufacturerLabel;
        private System.Windows.Forms.Label supplierLabel;
        private System.Windows.Forms.FlowLayoutPanel pricePanel;
        private System.Windows.Forms.Label unitLabel;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.Label priceCaptionLabel;
        private System.Windows.Forms.Label oldPriceLabel;
        private System.Windows.Forms.Label finalPriceLabel;
        private System.Windows.Forms.Panel discountPanel;
        private System.Windows.Forms.Label captionLabel;
        private System.Windows.Forms.Label percentLabel;
    }
}
