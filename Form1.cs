using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Tic_Tac_Toe_Game_Project.Properties;

namespace Tic_Tac_Toe_Game_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.Paint += Form1_Paint;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int W = ClientSize.Width;
            int H = ClientSize.Height;

            int size = (int)(Math.Min(W, H) * 0.75);
            int offsetX = (int)(W * 0.04);
            int left = (W - size) / 2 + offsetX;
            int top = (H - size) / 2;
            int cell = size / 3;
            int ext = 25;

            for (int i = 1; i <= 2; i++)
            {
                float x = left + cell * i;
                DrawWebLine(g, new PointF(x, top - ext), new PointF(x, top + size + ext));

                float y = top + cell * i;
                DrawWebLine(g, new PointF(left - ext, y), new PointF(left + size + ext, y));
            }
        }
        private void DrawWebLine(Graphics g, PointF a, PointF b)
        {
            float dx = b.X - a.X, dy = b.Y - a.Y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            float nx = -dy / len, ny = dx / len;

            float sag = 5f;
            PointF mid = new PointF((a.X + b.X) / 2 + nx * sag, (a.Y + b.Y) / 2 + ny * sag);
            PointF[] pts = { a, mid, b };

            using (Pen shadow = new Pen(Color.FromArgb(120, 20, 0, 40), 7f))
            {
                shadow.StartCap = shadow.EndCap = LineCap.Round;
                g.DrawCurve(shadow, pts, 0.5f);
            }

            using (Pen glow = new Pen(Color.FromArgb(70, 255, 255, 255), 5f))
            {
                glow.StartCap = glow.EndCap = LineCap.Round;
                g.DrawCurve(glow, pts, 0.5f);
            }

            using (Pen core = new Pen(Color.White, 2.5f))
            {
                core.StartCap = core.EndCap = LineCap.Round;
                g.DrawCurve(core, pts, 0.5f);
            }

            DrawAnchor(g, a, b);
            DrawAnchor(g, b, a);
        }
        private void DrawAnchor(Graphics g, PointF end, PointF other)
        {
            float dx = end.X - other.X, dy = end.Y - other.Y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            dx /= len; dy /= len;

            using (Pen shadow = new Pen(Color.FromArgb(90, 20, 0, 40), 3f))
            using (Pen thread = new Pen(Color.FromArgb(220, 255, 255, 255), 1.4f))
            {
                foreach (double deg in new[] { -50, -25, 0, 25, 50 })
                {
                    double r = deg * Math.PI / 180;
                    float rx = (float)(dx * Math.Cos(r) - dy * Math.Sin(r));
                    float ry = (float)(dx * Math.Sin(r) + dy * Math.Cos(r));
                    PointF tip = new PointF(end.X + rx * 22, end.Y + ry * 22);
                    g.DrawLine(shadow, end, tip);
                    g.DrawLine(thread, end, tip);
                }
            }
        }


        private enum enPlayer { Player1, Player2 }
        private enum enWinner { Player1, Player2, Draw, GameInProgress }
        private struct stGameStatus
        {
            public enWinner Winner;
            public bool GameOver;
            public int playCount;
        }

        private enPlayer _playerTurn = enPlayer.Player1;
        private stGameStatus _GameStatus;

        private void _ChangeButtonsEnability(bool value)
        {
            btnRow1Column1.Enabled = value;
            btnRow1Column2.Enabled = value;
            btnRow1Column3.Enabled = value;
            
            btnRow2Column1.Enabled = value;
            btnRow2Column2.Enabled = value;
            btnRow2Column3.Enabled = value;
            
            btnRow3Column1.Enabled = value;
            btnRow3Column2.Enabled = value;
            btnRow3Column3.Enabled = value;
        }
        private void _EndGame()
        {
            lblPlayerTurn.Text = "GAME OVER";

            switch(_GameStatus.Winner)
            {
                case enWinner.Player1:
                    lblWinner.Text = "Player 1";
                    break;
                case enWinner.Player2:
                    lblWinner.Text = "Player 2";
                    break;
                default:
                    lblWinner.Text = "Draw";
                    break;
            }

            _ChangeButtonsEnability(false);

            MessageBox.Show("GAME OVER", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private bool _CheckValues(Button btn1, Button btn2, Button btn3)
        {
            if (btn1.Tag.ToString() != "?" && btn1.Tag.ToString() == btn2.Tag.ToString() && btn1.Tag.ToString() == btn3.Tag.ToString())
            {
                btn1.BackColor = Color.GreenYellow;
                btn2.BackColor = Color.GreenYellow;
                btn3.BackColor = Color.GreenYellow;

                if (btn1.Tag.ToString() == "X")
                {
                    _GameStatus.Winner = enWinner.Player1;
                    _GameStatus.GameOver = true;
                    _EndGame();
                    return true;
                }
                else
                {
                    _GameStatus.Winner = enWinner.Player2;
                    _GameStatus.GameOver = true;
                    _EndGame();
                    return true;
                }
            }
                return false;
        }
        private void _CheckWinner()
        {
            if (_CheckValues(btnRow1Column1, btnRow1Column2, btnRow1Column3))
                return;
            if (_CheckValues(btnRow2Column1, btnRow2Column2, btnRow2Column3))
                return;
            if (_CheckValues(btnRow3Column1, btnRow3Column2, btnRow3Column3))
                return;


            if (_CheckValues(btnRow1Column1, btnRow2Column1, btnRow3Column1))
                return;
            if (_CheckValues(btnRow1Column2, btnRow2Column2, btnRow3Column2))
                return;
            if (_CheckValues(btnRow1Column3, btnRow2Column3, btnRow3Column3))
                return;


            if (_CheckValues(btnRow1Column1, btnRow2Column2, btnRow3Column3))
                return;
            if (_CheckValues(btnRow1Column3, btnRow2Column2, btnRow3Column1))
                return;
        }
        private void _ChangeImage(Button btn)
        {
            if (btn.Tag.ToString() == "?")
            {
                switch (_playerTurn)
                {
                    case enPlayer.Player1:
                        btn.BackgroundImage = Resources.X;
                        _playerTurn = enPlayer.Player2;
                        lblPlayerTurn.Text = "Player 2";
                        _GameStatus.playCount++;
                        btn.Tag = "X";
                        _CheckWinner();
                        break;
                    case enPlayer.Player2:
                        btn.BackgroundImage = Resources.O;
                        _playerTurn = enPlayer.Player1;
                        lblPlayerTurn.Text = "Player 1";
                        _GameStatus.playCount++;
                        btn.Tag = "O";
                        _CheckWinner();
                        break;
                }
            }
            else
            {
                MessageBox.Show("Wrong Choice", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if(!_GameStatus.GameOver && _GameStatus.playCount == 9)
            {
                _GameStatus.GameOver = true;
                _GameStatus.Winner = enWinner.Draw;
                _EndGame();
            }

        }

        private void btn_Click(object sender, EventArgs e)
        {
            _ChangeImage((Button)sender);
        }

        private void _ResetButton(Button btn)
        {
            btn.BackgroundImage = Resources.none;
            btn.Tag = "?";
            btn.BackColor = Color.Transparent;
        }
        private void _ResetGame()
        {
            _ResetButton(btnRow1Column1);
            _ResetButton(btnRow1Column2);
            _ResetButton(btnRow1Column3);
            
            _ResetButton(btnRow2Column1);
            _ResetButton(btnRow2Column2);
            _ResetButton(btnRow2Column3);
            
            _ResetButton(btnRow3Column1);
            _ResetButton(btnRow3Column2);
            _ResetButton(btnRow3Column3);
            
            _ChangeButtonsEnability(true);

            _playerTurn = enPlayer.Player1;
            lblPlayerTurn.Text = "Player 1";
            _GameStatus.playCount = 0;
            _GameStatus.GameOver = false;
            _GameStatus.Winner = enWinner.GameInProgress;
            lblWinner.Text = "In Progress";
        }

        private void btnResetGame_Click(object sender, EventArgs e)
        {
            _ResetGame();
        }
    }
}