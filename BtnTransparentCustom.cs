using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_DieAttach
{
    internal class BtnTransparentCustom : Control
    {
        private bool isHovering = false;
        private bool isPressed = false;

        public string Testo { get; set; }
        public Color ColoreSfondo { get; set; } = Color.FromArgb(0, 122, 255);
        public Color ColoreTesto { get; set; } = Color.White;
        public Image Immagine { get; set; }

        // ✅ NUOVA PROPRIETÀ: Abilita/disabilita il word wrap
        public bool TestoMultiRiga { get; set; } = true;  // true = permette a capo, false = single line

        public BtnTransparentCustom()
        {
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.SupportsTransparentBackColor,
                true);

            this.Cursor = Cursors.Hand;
            this.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color backgroundColor = ColoreSfondo;
            bool isTransparent = (backgroundColor.A < 255);

            if (!isTransparent)
            {
                if (isPressed)
                    backgroundColor = DarkenColor(ColoreSfondo, 0.96f);
                else if (isHovering)
                    backgroundColor = LightenColor(ColoreSfondo, 1f);
            }

            Rectangle buttonRect = new Rectangle(0, 0, this.Width - 8, this.Height - 8);

            if (!isTransparent)
            {
                using (GraphicsPath shadowPath = RoundedRect(new Rectangle(4, 4, this.Width - 8, this.Height - 8), 20))
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }
            }

            using (GraphicsPath path = RoundedRect(buttonRect, 18))
            {
                if (!isTransparent)
                {
                    using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                        this.ClientRectangle,
                        backgroundColor,
                        DarkenColor(backgroundColor, 0.92f),
                        LinearGradientMode.Vertical))
                    using (Pen borderPen = new Pen(DarkenColor(backgroundColor, 0.85f), 2))
                    {
                        g.FillPath(gradientBrush, path);
                        g.DrawPath(borderPen, path);
                    }
                }
                else
                {
                    using (Pen borderPen = new Pen(ColoreTesto, 2))
                    {
                        g.DrawPath(borderPen, path);
                    }

                    if (isHovering || isPressed)
                    {
                        int alpha = isPressed ? 50 : 30;
                        Color hoverColor = Color.FromArgb(alpha, ColoreTesto);
                        using (SolidBrush hoverBrush = new SolidBrush(hoverColor))
                        {
                            g.FillPath(hoverBrush, path);
                        }
                    }
                }
            }

            // IMMAGINE centrata con dimensioni originali
            if (Immagine != null)
            {
                Rectangle contentRect = new Rectangle(0, 0, this.Width - 8, this.Height - 8);

                int x = contentRect.X + (contentRect.Width - Immagine.Width) / 2;
                int y = contentRect.Y + (contentRect.Height - Immagine.Height) / 2;

                g.DrawImage(Immagine, x, y, Immagine.Width, Immagine.Height);
            }

            // ✅ MODIFICATO: TESTO con supporto multi-riga
            if (!string.IsNullOrEmpty(Testo))
            {
                // Aggiungi padding per evitare che il testo tocchi i bordi
                Rectangle textRect = new Rectangle(
                    10,                    // Padding sinistro
                    8,                     // Padding superiore
                    this.Width - 20,       // Larghezza - padding orizzontale
                    this.Height - 16       // Altezza - padding verticale
                );

                TextFormatFlags flags =
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter;

                // ✅ NUOVO: Aggiungi WordBreak solo se TestoMultiRiga è true
                if (TestoMultiRiga)
                {
                    flags |= TextFormatFlags.WordBreak;  // Permette il word wrap
                }
                else
                {
                    flags |= TextFormatFlags.SingleLine;  // Forza single line
                    flags |= TextFormatFlags.EndEllipsis; // Aggiunge "..." se troppo lungo
                }

                TextRenderer.DrawText(g, Testo, this.Font, textRect, ColoreTesto, flags);
            }
        }


        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        private Color LightenColor(Color color, float factor)
        {
            if (color.A == 0) return color;

            int r = Math.Min(255, (int)(color.R * factor));
            int g = Math.Min(255, (int)(color.G * factor));
            int b = Math.Min(255, (int)(color.B * factor));
            return Color.FromArgb(color.A, r, g, b);
        }

        private Color DarkenColor(Color color, float factor)
        {
            if (color.A == 0) return color;

            int r = (int)(color.R * factor);
            int g = (int)(color.G * factor);
            int b = (int)(color.B * factor);
            return Color.FromArgb(color.A, r, g, b);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovering = true;
            this.Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovering = false;
            this.Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            isPressed = true;
            this.Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            isPressed = false;
            this.Invalidate();
        }
    }
}