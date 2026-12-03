using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace BikeDrive
{
    public static class AppStyle
    {
        public static readonly Color MainBackground = Color.White;
        public static readonly Color SecondaryBackground = ColorTranslator.FromHtml("#6A5ACD");
        public static readonly Color Accent = ColorTranslator.FromHtml("#4B0082");
        public static readonly Color DiscountBackground = ColorTranslator.FromHtml("#483D8B");
        public static readonly Color OutOfStockBackground = Color.LightGray;
        public static readonly Font MainFont = new Font("Arial", 11F);
        public static readonly Font BoldFont = new Font("Arial", 11F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Arial", 16F, FontStyle.Bold);
        public static readonly Font CardTitleFont = new Font("Arial", 12F, FontStyle.Bold);
        public static readonly Font StrikeoutFont = new Font("Arial", 11F, FontStyle.Strikeout);
        public static readonly Font PercentFont = new Font("Arial", 20F, FontStyle.Bold);
        public static void ApplyToForm(Form form)
        {
            form.Font = MainFont;
            form.BackColor = MainBackground;
            form.Icon = Properties.Resources.AppIcon;
        }
        public static void StyleAccentButton(Button button)
        {
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }
        public static void StyleSecondaryButton(Button button)
        {
            button.BackColor = SecondaryBackground;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }
    }
}
