using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab3_SceneAnimation
{
    public partial class Form1 : Form
    {
        private readonly Timer _timer = new Timer();
        private float _carX = 20f;
        private float _carSpeed = 4f;

        public Form1()
        {
            InitializeComponent();

            Text = "Lab 3 - Graphics Drawing";
            ClientSize = new Size(760, 440);
            DoubleBuffered = true;

            _timer.Interval = 20;
            _timer.Tick += (s, e) =>
            {
                _carX += _carSpeed;
                if (_carX < 0 || _carX + 120 > ClientSize.Width)
                    _carSpeed = -_carSpeed;

                Invalidate();
            };
            _timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Gökyüzü ve güneş
            g.Clear(Color.SkyBlue);
            g.FillEllipse(Brushes.Gold, 620, 35, 80, 80);

            // Yol ve çimen
            g.FillRectangle(Brushes.ForestGreen, 0, 260, ClientSize.Width, 180);
            g.FillRectangle(Brushes.DimGray, 0, 315, ClientSize.Width, 85);

            using (Pen lanePen = new Pen(Color.White, 4) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            {
                g.DrawLine(lanePen, 0, 357, ClientSize.Width, 357);
            }

            // Ağaç
            g.FillRectangle(Brushes.SaddleBrown, 560, 210, 24, 70);
            g.FillEllipse(Brushes.DarkGreen, 522, 145, 100, 85);

            // Ev
            g.FillRectangle(Brushes.Beige, 110, 175, 150, 105);
            Point[] roof = { new Point(95, 175), new Point(185, 105), new Point(275, 175) };
            g.FillPolygon(Brushes.Firebrick, roof);
            g.FillRectangle(Brushes.SaddleBrown, 168, 225, 34, 55);
            g.FillRectangle(Brushes.LightCyan, 128, 200, 30, 30);

            // Hareketli araba
            float carY = 302;
            g.FillRectangle(Brushes.Crimson, _carX, carY + 18, 120, 32);
            g.FillRectangle(Brushes.IndianRed, _carX + 24, carY, 68, 22);
            g.FillEllipse(Brushes.Black, _carX + 14, carY + 42, 26, 26);
            g.FillEllipse(Brushes.Black, _carX + 80, carY + 42, 26, 26);
        }
    }
}