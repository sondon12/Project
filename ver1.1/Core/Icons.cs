using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace StudyOrganizer
{
    /// <summary>Векторные иконки в сетке 24×24, чтобы прототип не зависел от внешних файлов.</summary>
    public static class Icons
    {
        public static void Draw(Graphics g, string name, Rectangle bounds, Color color)
        {
            Draw(g, name, bounds, color, 1.8f);
        }

        public static void Draw(Graphics g, string name, Rectangle bounds, Color color, float weight)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            GraphicsState state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TranslateTransform(bounds.X, bounds.Y);
            g.ScaleTransform(bounds.Width / 24f, bounds.Height / 24f);

            using (Pen p = new Pen(color, weight))
            using (SolidBrush b = new SolidBrush(color))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;

                switch (name)
                {
                    case "calendar":
                        g.DrawPath(p, Round(3, 5, 18, 16, 2));
                        g.DrawLine(p, 3, 9.5f, 21, 9.5f);
                        g.DrawLine(p, 8, 2.5f, 8, 6.5f);
                        g.DrawLine(p, 16, 2.5f, 16, 6.5f);
                        g.FillEllipse(b, 7.2f, 12.5f, 2.2f, 2.2f);
                        g.FillEllipse(b, 11.2f, 12.5f, 2.2f, 2.2f);
                        g.FillEllipse(b, 15.2f, 12.5f, 2.2f, 2.2f);
                        g.FillEllipse(b, 7.2f, 16.2f, 2.2f, 2.2f);
                        g.FillEllipse(b, 11.2f, 16.2f, 2.2f, 2.2f);
                        break;

                    case "tasks":
                        g.DrawPath(p, Round(4, 3, 16, 18, 3));
                        g.DrawLines(p, new PointF[] { new PointF(7.2f, 9f), new PointF(8.8f, 10.6f), new PointF(11.4f, 7.6f) });
                        g.DrawLine(p, 13.5f, 9f, 17f, 9f);
                        g.DrawLines(p, new PointF[] { new PointF(7.2f, 15.5f), new PointF(8.8f, 17.1f), new PointF(11.4f, 14.1f) });
                        g.DrawLine(p, 13.5f, 15.5f, 17f, 15.5f);
                        break;

                    case "notes":
                        g.DrawPath(p, Document(6, 2, 12, 20, 4));
                        g.DrawLine(p, 9, 11, 15, 11);
                        g.DrawLine(p, 9, 15, 15, 15);
                        g.DrawLine(p, 9, 19, 12.5f, 19);
                        break;

                    case "stats":
                        g.DrawLine(p, 3.5f, 20.5f, 20.5f, 20.5f);
                        g.DrawPath(p, Round(5, 12, 3.4f, 6, 1.2f));
                        g.DrawPath(p, Round(10.3f, 8, 3.4f, 10, 1.2f));
                        g.DrawPath(p, Round(15.6f, 4.5f, 3.4f, 13.5f, 1.2f));
                        break;

                    case "book":
                        g.DrawPath(p, OpenBook());
                        g.DrawLine(p, 12, 6, 12, 21);
                        break;

                    case "gear":
                        g.DrawEllipse(p, 7.2f, 7.2f, 9.6f, 9.6f);
                        g.DrawEllipse(p, 10.4f, 10.4f, 3.2f, 3.2f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4.0;
                            float x1 = (float)(12 + Math.Cos(a) * 8.2);
                            float y1 = (float)(12 + Math.Sin(a) * 8.2);
                            float x2 = (float)(12 + Math.Cos(a) * 10.4);
                            float y2 = (float)(12 + Math.Sin(a) * 10.4);
                            g.DrawLine(p, x1, y1, x2, y2);
                        }
                        break;

                    case "bell":
                        g.DrawPath(p, Bell());
                        g.DrawLine(p, 4.5f, 18, 19.5f, 18);
                        g.DrawArc(p, 9.5f, 18.5f, 5, 3.5f, 0, 180);
                        break;

                    case "search":
                        g.DrawEllipse(p, 4, 4, 12.5f, 12.5f);
                        g.DrawLine(p, 15.5f, 15.5f, 21, 21);
                        break;

                    case "plus":
                        g.DrawLine(p, 12, 5, 12, 19);
                        g.DrawLine(p, 5, 12, 19, 12);
                        break;

                    case "minus":
                        g.DrawLine(p, 5, 12, 19, 12);
                        break;

                    case "close":
                        g.DrawLine(p, 6.5f, 6.5f, 17.5f, 17.5f);
                        g.DrawLine(p, 17.5f, 6.5f, 6.5f, 17.5f);
                        break;

                    case "chevron-left":
                        g.DrawLines(p, new PointF[] { new PointF(15, 5), new PointF(8, 12), new PointF(15, 19) });
                        break;

                    case "chevron-right":
                        g.DrawLines(p, new PointF[] { new PointF(9, 5), new PointF(16, 12), new PointF(9, 19) });
                        break;

                    case "chevron-down":
                        g.DrawLines(p, new PointF[] { new PointF(5, 9), new PointF(12, 16), new PointF(19, 9) });
                        break;

                    case "chevron-up":
                        g.DrawLines(p, new PointF[] { new PointF(5, 15), new PointF(12, 8), new PointF(19, 15) });
                        break;

                    case "arrow-left":
                        g.DrawLine(p, 19, 12, 5, 12);
                        g.DrawLines(p, new PointF[] { new PointF(10, 6), new PointF(4, 12), new PointF(10, 18) });
                        break;

                    case "arrow-right":
                        g.DrawLine(p, 5, 12, 19, 12);
                        g.DrawLines(p, new PointF[] { new PointF(14, 6), new PointF(20, 12), new PointF(14, 18) });
                        break;

                    case "play":
                        g.FillPolygon(b, new PointF[] { new PointF(8, 5), new PointF(19, 12), new PointF(8, 19) });
                        break;

                    case "pause":
                        g.FillPath(b, Round(7, 5, 3.4f, 14, 1.2f));
                        g.FillPath(b, Round(13.6f, 5, 3.4f, 14, 1.2f));
                        break;

                    case "stop":
                        g.FillPath(b, Round(6, 6, 12, 12, 2));
                        break;

                    case "clock":
                        g.DrawEllipse(p, 3, 3, 18, 18);
                        g.DrawLine(p, 12, 7, 12, 12.3f);
                        g.DrawLine(p, 12, 12.3f, 16, 14.4f);
                        break;

                    case "warning":
                        g.DrawPath(p, Triangle(12, 3, 22, 21, 2, 21));
                        g.DrawLine(p, 12, 9, 12, 14);
                        g.FillEllipse(b, 11.1f, 16.6f, 1.8f, 1.8f);
                        break;

                    case "check":
                        g.DrawLines(p, new PointF[] { new PointF(4.5f, 12.5f), new PointF(9.5f, 17.5f), new PointF(19.5f, 6.5f) });
                        break;

                    case "trash":
                        g.DrawLine(p, 4, 7, 20, 7);
                        g.DrawLines(p, new PointF[] { new PointF(9, 7), new PointF(9, 4), new PointF(15, 4), new PointF(15, 7) });
                        g.DrawPath(p, Round(6, 7, 12, 14, 2));
                        g.DrawLine(p, 10, 11, 10, 17);
                        g.DrawLine(p, 14, 11, 14, 17);
                        break;

                    case "edit":
                        g.DrawPath(p, Pencil());
                        g.DrawLine(p, 14, 6, 18, 10);
                        break;

                    case "attach":
                        g.DrawArc(p, 8.5f, 2.5f, 10, 14, 200, 240);
                        g.DrawArc(p, 5.5f, 7.5f, 9, 13, 200, 240);
                        g.DrawLine(p, 7, 17, 13.5f, 10.5f);
                        break;

                    case "file":
                        g.DrawPath(p, Document(5, 2, 14, 20, 4));
                        g.DrawLine(p, 9, 12, 15, 12);
                        g.DrawLine(p, 9, 16, 15, 16);
                        break;

                    case "open":
                        g.DrawPath(p, Folder());
                        g.DrawLine(p, 9, 13, 16, 13);
                        g.DrawLines(p, new PointF[] { new PointF(12.5f, 9.5f), new PointF(16, 13), new PointF(12.5f, 16.5f) });
                        break;

                    case "cap":
                        g.FillPolygon(b, new PointF[] { new PointF(12, 4), new PointF(22, 9), new PointF(12, 14), new PointF(2, 9) });
                        g.DrawLine(p, 6.2f, 11, 6.2f, 16.5f);
                        g.DrawArc(p, 6.2f, 13.5f, 11.6f, 7, 0, 180);
                        g.DrawLine(p, 18, 10.5f, 18, 17);
                        break;

                    case "info":
                        g.DrawEllipse(p, 3, 3, 18, 18);
                        g.DrawLine(p, 12, 11, 12, 17);
                        g.FillEllipse(b, 11.1f, 6.8f, 1.8f, 1.8f);
                        break;

                    case "refresh":
                        g.DrawArc(p, 4, 4, 16, 16, 40, 280);
                        g.DrawLines(p, new PointF[] { new PointF(19.2f, 4.4f), new PointF(19.6f, 10), new PointF(14.2f, 9.2f) });
                        break;

                    case "filter":
                        g.DrawPath(p, Funnel());
                        break;

                    case "save":
                        g.DrawPath(p, Round(4, 4, 16, 16, 2));
                        g.DrawRectangle(p, 8, 4, 8, 6);
                        g.DrawRectangle(p, 7, 13, 10, 7);
                        break;

                    case "user":
                        g.DrawEllipse(p, 8, 3, 8, 8);
                        g.DrawArc(p, 3.5f, 13, 17, 15, 180, 180);
                        break;

                    case "logout":
                        g.DrawPath(p, Round(4, 3, 10, 18, 2));
                        g.DrawLine(p, 13, 12, 21, 12);
                        g.DrawLines(p, new PointF[] { new PointF(17.5f, 8.5f), new PointF(21, 12), new PointF(17.5f, 15.5f) });
                        break;

                    case "palette":
                        g.DrawEllipse(p, 3, 3, 18, 18);
                        g.FillEllipse(b, 7.5f, 7, 2, 2);
                        g.FillEllipse(b, 14.5f, 7, 2, 2);
                        g.FillEllipse(b, 6.5f, 13, 2, 2);
                        g.FillEllipse(b, 13.5f, 14.5f, 2, 2);
                        g.DrawArc(p, 10, 10, 6, 6, 0, 180);
                        break;

                    case "keyboard":
                        g.DrawPath(p, Round(2, 6, 20, 12, 2));
                        for (int i = 0; i < 4; i++)
                        {
                            g.FillEllipse(b, 5 + i * 3.2f, 9, 1.4f, 1.4f);
                            g.FillEllipse(b, 5 + i * 3.2f, 12, 1.4f, 1.4f);
                            g.FillEllipse(b, 5 + i * 3.2f, 15, 1.4f, 1.4f);
                        }
                        g.FillEllipse(b, 18.3f, 9, 1.4f, 1.4f);
                        g.FillEllipse(b, 18.3f, 12, 1.4f, 1.4f);
                        g.FillEllipse(b, 18.3f, 15, 1.4f, 1.4f);
                        break;

                    case "database":
                        g.DrawEllipse(p, 4, 2.5f, 16, 5);
                        g.DrawLine(p, 4, 5, 4, 19);
                        g.DrawLine(p, 20, 5, 20, 19);
                        g.DrawArc(p, 4, 16.5f, 16, 5, 0, 180);
                        g.DrawArc(p, 4, 10, 16, 5, 0, 180);
                        break;

                    case "dot":
                        g.FillEllipse(b, 8, 8, 8, 8);
                        break;

                    case "eye":
                        g.DrawPath(p, Eye());
                        g.DrawEllipse(p, 9.5f, 9.5f, 5, 5);
                        break;

                    case "lock":
                        g.DrawPath(p, Round(5, 10, 14, 11, 2));
                        g.DrawArc(p, 8, 4, 8, 11, 180, 180);
                        g.FillEllipse(b, 11.2f, 14, 1.6f, 1.6f);
                        break;

                    case "grid":
                        g.DrawPath(p, Round(3, 3, 7.5f, 7.5f, 1.5f));
                        g.DrawPath(p, Round(13.5f, 3, 7.5f, 7.5f, 1.5f));
                        g.DrawPath(p, Round(3, 13.5f, 7.5f, 7.5f, 1.5f));
                        g.DrawPath(p, Round(13.5f, 13.5f, 7.5f, 7.5f, 1.5f));
                        break;

                    case "sparkle":
                        g.FillPolygon(b, new PointF[] { new PointF(12, 2), new PointF(14.2f, 9.8f), new PointF(22, 12), new PointF(14.2f, 14.2f), new PointF(12, 22), new PointF(9.8f, 14.2f), new PointF(2, 12), new PointF(9.8f, 9.8f) });
                        break;

                    case "more":
                        g.FillEllipse(b, 4, 10, 4, 4);
                        g.FillEllipse(b, 10, 10, 4, 4);
                        g.FillEllipse(b, 16, 10, 4, 4);
                        break;

                    case "target":
                        g.DrawEllipse(p, 3, 3, 18, 18);
                        g.DrawEllipse(p, 7.5f, 7.5f, 9, 9);
                        g.FillEllipse(b, 10.8f, 10.8f, 2.4f, 2.4f);
                        break;

                    case "flag":
                        g.DrawLine(p, 6, 3, 6, 21);
                        g.DrawPath(p, Flag());
                        break;

                    default:
                        g.DrawEllipse(p, 5, 5, 14, 14);
                        break;
                }
            }

            g.Restore(state);
        }

        private static GraphicsPath Round(float x, float y, float w, float h, float r)
        {
            return Ui.RoundRect(new RectangleF(x, y, w, h), r);
        }

        private static GraphicsPath Document(float x, float y, float w, float h, float fold)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddLine(x, y, x + w - fold, y);
            p.AddLine(x + w - fold, y, x + w, y + fold);
            p.AddLine(x + w, y + fold, x + w, y + h);
            p.AddLine(x + w, y + h, x, y + h);
            p.CloseFigure();
            p.StartFigure();
            p.AddLine(x + w - fold, y, x + w - fold, y + fold);
            p.AddLine(x + w - fold, y + fold, x + w, y + fold);
            return p;
        }

        private static GraphicsPath OpenBook()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddBezier(3, 5, 6, 3.8f, 9, 4, 12, 6);
            p.AddBezier(12, 6, 15, 4, 18, 3.8f, 21, 5);
            p.AddLine(21, 5, 21, 20);
            p.AddBezier(21, 20, 18, 18.8f, 15, 19, 12, 21);
            p.AddBezier(12, 21, 9, 19, 6, 18.8f, 3, 20);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath Bell()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddLine(6.5f, 17.5f, 7.5f, 16);
            p.AddLine(7.5f, 16, 7.5f, 10.5f);
            p.AddBezier(7.5f, 10.5f, 7.5f, 7, 12, 4.5f, 12, 4.5f);
            p.AddBezier(12, 4.5f, 16.5f, 7, 16.5f, 10.5f, 16.5f, 10.5f);
            p.AddLine(16.5f, 10.5f, 16.5f, 16);
            p.AddLine(16.5f, 16, 17.5f, 17.5f);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath Triangle(float x1, float y1, float x2, float y2, float x3, float y3)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddPolygon(new PointF[] { new PointF(x1, y1), new PointF(x2, y2), new PointF(x3, y3) });
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath Pencil()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddPolygon(new PointF[]
            {
                new PointF(4, 20), new PointF(5, 15), new PointF(16, 4),
                new PointF(20, 8), new PointF(9, 19)
            });
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath Folder()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddLine(3, 6, 9, 6);
            p.AddLine(9, 6, 11, 9);
            p.AddLine(11, 9, 21, 9);
            p.AddLine(21, 9, 21, 19);
            p.AddLine(21, 19, 3, 19);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath Funnel()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddLine(3, 5, 21, 5);
            p.AddLine(21, 5, 14, 13);
            p.AddLine(14, 13, 14, 20);
            p.AddLine(14, 20, 10, 18);
            p.AddLine(10, 18, 10, 13);
            p.AddLine(10, 13, 3, 5);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath Eye()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddBezier(2, 12, 6, 5, 18, 5, 22, 12);
            p.AddBezier(22, 12, 18, 19, 6, 19, 2, 12);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath Flag()
        {
            GraphicsPath p = new GraphicsPath();
            p.AddLine(6, 3, 19, 3);
            p.AddLine(19, 3, 19, 13);
            p.AddLine(19, 13, 6, 13);
            p.CloseFigure();
            return p;
        }
    }
}
