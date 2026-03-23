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
    internal class ButtonCustom : Control
    {
        private bool isHovering = false;
        private bool isPressed = false;

        public string Testo { get; set; }
        public Color ColoreSfondo { get; set; } = Color.FromArgb(0, 122, 255);
        public Color ColoreTesto { get; set; } = Color.White;

        public Image Immagine { get; set; }

        public ButtonCustom()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Segoe UI", 18, FontStyle.Bold);
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Colore in base allo stato
            Color backgroundColor = ColoreSfondo;

            if (isPressed)
                backgroundColor = DarkenColor(ColoreSfondo, 0.96f);
            else if (isHovering)
                backgroundColor = LightenColor(ColoreSfondo, 1f);

            Rectangle buttonRect = new Rectangle(0, 0, this.Width - 8, this.Height - 8);

            // Ombra
            using (GraphicsPath shadowPath = RoundedRect(new Rectangle(4, 4, this.Width - 8, this.Height - 8), 20))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            // Sfondo + bordo
            using (GraphicsPath path = RoundedRect(buttonRect, 18))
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

            // IMMAGINE centrata con dimensioni originali
            if (Immagine != null)
            {
                Rectangle contentRect = new Rectangle(0, 0, this.Width - 8, this.Height - 8);

                int x = contentRect.X + (contentRect.Width - Immagine.Width) / 2;
                int y = contentRect.Y + (contentRect.Height - Immagine.Height) / 2;

                g.DrawImage(Immagine, x, y, Immagine.Width, Immagine.Height);
            }

            // TESTO centrato (verrà sovrapposto se presente anche l'immagine)
            if (!string.IsNullOrEmpty(Testo))
            {
                Rectangle textRect = new Rectangle(0, 0, this.Width, this.Height - 8);

                TextFormatFlags flags =
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine;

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

            // Top left arc
            path.AddArc(arc, 180, 90);

            // Top right arc
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Bottom right arc
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Bottom left arc
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        private Color LightenColor(Color color, float factor)
        {
            int r = Math.Min(255, (int)(color.R * factor));
            int g = Math.Min(255, (int)(color.G * factor));
            int b = Math.Min(255, (int)(color.B * factor));
            return Color.FromArgb(color.A, r, g, b);
        }

        private Color DarkenColor(Color color, float factor)
        {
            int r = (int)(color.R * factor);
            int g = (int)(color.G * factor);
            int b = (int)(color.B * factor);
            return Color.FromArgb(color.A, r, g, b);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovering = true;
            this.Invalidate(); // Forza il ridisegno del controllo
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



    internal class IconButton : Control
    {
        private bool isHovering = false;
        private bool isPressed = false;

        public string Testo { get; set; }
        public Image ImmagineIcona { get; set; }
        public Color ColoreSfondo { get; set; } = Color.FromArgb(0, 122, 255);
        public Color ColoreTesto { get; set; } = Color.White;
        public int DimensioneIcona { get; set; } = 60;   // <-- NUOVA
        public float DimensioneTesto { get; set; } = 14f; // <-- NUOVA

        public IconButton()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Segoe UI", 18, FontStyle.Regular);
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
            isPressed = false;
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

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color backgroundColor = ColoreSfondo;

            if (isPressed)
                backgroundColor = DarkenColor(ColoreSfondo, 0.85f);
            else if (isHovering)
                backgroundColor = LightenColor(ColoreSfondo, 1.1f);

            // Disegna l'ombra
            using (GraphicsPath shadowPath = RoundedRect(new Rectangle(4, 4, this.Width - 8, this.Height - 8), 20))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            // Disegna il bottone con gradiente
            using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, this.Width - 8, this.Height - 8), 18))
            {
                using (LinearGradientBrush gradientBrush = new LinearGradientBrush(
                    this.ClientRectangle,
                    backgroundColor,
                    DarkenColor(backgroundColor, 0.92f),
                    LinearGradientMode.Vertical))
                {
                    g.FillPath(gradientBrush, path);
                }

                using (Pen borderPen = new Pen(DarkenColor(backgroundColor, 0.85f), 2))
                {
                    g.DrawPath(borderPen, path);
                }
            }

            int iconSize = DimensioneIcona; // <-- usa la proprietà
            int iconX = 45;
            int iconY = (this.Height - iconSize) / 2;

            if (ImmagineIcona != null)
                g.DrawImage(ImmagineIcona, new Rectangle(iconX, iconY, iconSize, iconSize));

            Font textFont = new Font("Segoe UI Semibold", DimensioneTesto, FontStyle.Bold); // <-- usa la proprietà
            StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center
            };

            RectangleF textRect = new RectangleF(
                iconX + iconSize + 30,
                0,
                this.Width - iconX - iconSize - 45,
                this.Height
            );

            using (SolidBrush textBrush = new SolidBrush(ColoreTesto))
            {
                g.DrawString(Testo, textFont, textBrush, textRect, sf);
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
            int r = Math.Min(255, (int)(color.R * factor));
            int g = Math.Min(255, (int)(color.G * factor));
            int b = Math.Min(255, (int)(color.B * factor));
            return Color.FromArgb(color.A, r, g, b);
        }

        private Color DarkenColor(Color color, float factor)
        {
            int r = (int)(color.R * factor);
            int g = (int)(color.G * factor);
            int b = (int)(color.B * factor);
            return Color.FromArgb(color.A, r, g, b);
        }
    }


}
