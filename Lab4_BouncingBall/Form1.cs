using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4_BouncingBall
{
    public partial class Form1 : Form
    {
        private readonly Timer _timer = new Timer();
        private readonly Button _btnStart = new Button();
        private readonly Button _btnStop = new Button();
        private readonly TrackBar _trkSpeed = new TrackBar();
        private readonly Label _lblSpeed = new Label();

        private float _ballX = 80f;
        private float _ballY = 120f;
        private float _vx = 5f;
        private float _vy = 4f;
        private const float Radius = 22f;
        private const int TopHudHeight = 56;

        public Form1()
        {
            InitializeComponent();

            DoubleBuffered = true;

            _btnStart.Text = "Start";
            _btnStart.Location = new Point(16, 14);
            _btnStart.Size = new Size(80, 30);
            _btnStart.Click += (s, e) => _timer.Start();

            _btnStop.Text = "Stop";
            _btnStop.Location = new Point(104, 14);
            _btnStop.Size = new Size(80, 30);
            _btnStop.Click += (s, e) => _timer.Stop();

            _lblSpeed.Text = "Speed: 5";
            _lblSpeed.Location = new Point(205, 20);
            _lblSpeed.AutoSize = true;

            _trkSpeed.Minimum = 1;
            _trkSpeed.Maximum = 15;
            _trkSpeed.Value = 5;
            _trkSpeed.TickStyle = TickStyle.None;
            _trkSpeed.Location = new Point(275, 14);
            _trkSpeed.Size = new Size(160, 32);
            _trkSpeed.Scroll += (s, e) =>
            {
                _lblSpeed.Text = $"Speed: {_trkSpeed.Value}";
                ApplySpeed(_trkSpeed.Value);
            };

            Controls.AddRange(new Control[] { _btnStart, _btnStop, _lblSpeed, _trkSpeed });

            _timer.Interval = 16;
            _timer.Tick += (s, e) => UpdateBall();
        }

        private void ApplySpeed(int speed)
        {
            float dirX = _vx >= 0 ? 1f : -1f;
            float dirY = _vy >= 0 ? 1f : -1f;
            _vx = dirX * speed;
            _vy = dirY * Math.Max(1f, speed * 0.8f);
        }

        private void UpdateBall()
        {
            _ballX += _vx;
            _ballY += _vy;

            if (_ballX < 0)
            {
                _ballX = 0;
                _vx = -_vx;
            }
            else if (_ballX + Radius * 2 > ClientSize.Width)
            {
                _ballX = ClientSize.Width - Radius * 2;
                _vx = -_vx;
            }

            if (_ballY < TopHudHeight)
            {
                _ballY = TopHudHeight;
                _vy = -_vy;
            }
            else if (_ballY + Radius * 2 > ClientSize.Height)
            {
                _ballY = ClientSize.Height - Radius * 2;
                _vy = -_vy;
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            g.FillRectangle(Brushes.WhiteSmoke, 0, 0, ClientSize.Width, TopHudHeight);
            g.DrawLine(Pens.LightGray, 0, TopHudHeight, ClientSize.Width, TopHudHeight);

            g.FillEllipse(Brushes.DodgerBlue, _ballX, _ballY, Radius * 2, Radius * 2);
        }
    }
}