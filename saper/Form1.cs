namespace saper
{
    public partial class Form1 : Form
    {
        private const int
            MR = 10,
            MC = 10,
            NM = 10,
            W = 40,
            H = 40;

        private int[,] Pole = new int[MR + 2, MC + 2];
        private int nMin;
        private int nFlag;
        
        private System.Windows.Forms.Timer gameTimer;
        private int elapsedSeconds;
        private bool isFirstClick;
        private int status;
        private System.Drawing.Graphics g;

        public Form1()
        {
            InitializeComponent();

            for (int row = 0; row <= MR + 1; row++)
            {
                Pole[row, 0] = -3;
                Pole[row, MC + 1] = -3;
            }

            for (int col = 0; col <= MC + 1; col++)
            {
                Pole[0, col] = -3;
                Pole[MR + 1, col] = -3;
            }

            this.ClientSize = new Size(W * MC + 1, H * MR + menuStrip1.Height + 50);
            newGame();

            g = panel1.CreateGraphics();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            elapsedSeconds = 0;
            isFirstClick = false;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;
            // Если есть Label для времени, можно обновлять:
            // lblTime.Text = $"Время: {elapsedSeconds} сек";
        }
        private void newGame()
        {
            // Сброс таймера
            if (gameTimer != null)
            {
                gameTimer.Stop();
            }
            elapsedSeconds = 0;
            isFirstClick = false;
            // Если есть Label для времени:
            // lblTime.Text = "Время: 0 сек";

            int row, col; // индексы клетки
            int n = 0; // количество поставленных мин
            int k; // количество мин в соседних клетках
                   // очистить поле
            for (row = 1; row <= MR; row++)
                for (col = 1; col <= MC; col++)
                    Pole[row, col] = 0;
            // инициализация генератора случайных чисел
            Random rnd = new Random();
            // расставим мины
            do
            {
                row = rnd.Next(MR) + 1;
                col = rnd.Next(MC) + 1;
                if (Pole[row, col] != 9)
                {
                    Pole[row, col] = 9;
                    n++;
                }
            }
            while (n != NM);
            // для каждой клетки вычислим кол-во мин в соседних клетках
            for (row = 1; row <= MR; row++)
                for (col = 1; col <= MC; col++)
                    if (Pole[row, col] != 9)
                    {
                        k = 0;
                        if (Pole[row - 1, col - 1] == 9) k++;
                        if (Pole[row - 1, col] == 9) k++;
                        if (Pole[row - 1, col + 1] == 9) k++;
                        if (Pole[row, col - 1] == 9) k++;
                        if (Pole[row, col + 1] == 9) k++;
                        if (Pole[row + 1, col - 1] == 9) k++;
                        if (Pole[row + 1, col] == 9) k++;
                        if (Pole[row + 1, col + 1] == 9) k++;

                        Pole[row, col] = k;
                    }
            status = 0;
            nMin = 0;
            nFlag = 0;
        }
        private void showPole(Graphics g, int status)
        {
            for (int row = 1; row <= MR; row++)
                for (int col = 1; col <= MC; col++)
                    this.kletka(g, row, col, status);
        }
        private void kletka(Graphics g, int row, int col, int status)
        {
            int x, y; // координаты левого верхнего угла клетки

            x = (col - 1) * W + 1;
            y = (row - 1) * H + 1;
            // не открытые клетки - серые
            if (Pole[row, col] < 100)
                g.FillRectangle(SystemBrushes.ControlLight, x - 1, y - 1, W, H);
            // открытые или помеченные клетки
            if (Pole[row, col] >= 100)
            {
                // открываем клетку, открытые - белые
                if (Pole[row, col] != 109)
                    g.FillRectangle(Brushes.White, x - 1, y - 1, W, H);
                else
                    // на этой мине подорвались!
                    g.FillRectangle(Brushes.Red, x - 1, y - 1, W, H);
                // если в соседних клетках есть мины,
                // указываем их количество
                if ((Pole[row, col] >= 101) && (Pole[row, col] <= 108))
                    g.DrawString((Pole[row, col] - 100).ToString(),
                    new Font("Tahoma", 10, System.Drawing.FontStyle.Regular),
                    Brushes.Blue, x + 3, y + 2);
            }
            // в клетке поставлен флаг
            if (Pole[row, col] >= 200)
                this.flag(g, x, y);
            // рисуем границу клетки
            g.DrawRectangle(Pens.Black, x - 1, y - 1, W, H);
            // если игра завершена (status = 2), показываем мины
            if ((status == 2) && ((Pole[row, col] % 10) == 9))
                this.mina(g, x, y);
        }

        private void open(int row, int col)
        {
            // координаты области вывода
            int x = (col - 1) * W + 1,
            y = (row - 1) * H + 1;

            if (Pole[row, col] == 0)
            {
                Pole[row, col] = 100;
                // отобразить содержимое клетки
                this.kletka(g, row, col, status);
                // открыть примыкающие клетки слева, справа, сверху, снизу
                this.open(row, col - 1);
                this.open(row - 1, col);
                this.open(row, col + 1);
                this.open(row + 1, col);
                // примыкающие диагонально
                this.open(row - 1, col - 1);
                this.open(row - 1, col + 1);
                this.open(row + 1, col - 1);
                this.open(row + 1, col + 1);
            }
            else
            if ((Pole[row, col] < 100) && (Pole[row, col] != -3))
            {
                Pole[row, col] += 100;
                // отобразить содержимое клетки
                this.kletka(g, row, col, status);
            }
        }

        private void mina(Graphics g, int x, int y)
        {
            // корпус
            g.FillRectangle(Brushes.Green, x + 16, y + 26, 8, 4);
            g.FillRectangle(Brushes.Green, x + 8, y + 30, 24, 4);
            g.DrawPie(Pens.Black, x + 6, y + 28, 28, 16, 0, -180);
            g.FillPie(Brushes.Green, x + 6, y + 28, 28, 16, 0, -180);
            // полоса на корпусе
            g.DrawLine(Pens.Black, x + 12, y + 32, x + 28, y + 32);
            // вертикальный "ус"
            g.DrawLine(Pens.Black, x + 20, y + 22, x + 20, y + 26);
            // боковые "усы"
            g.DrawLine(Pens.Black, x + 8, y + 30, x + 6, y + 28);
            g.DrawLine(Pens.Black, x + 32, y + 30, x + 34, y + 28);
        }

        private void flag(Graphics g, int x, int y)
        {
            Point[] p = new Point[3];
            Point[] m = new Point[5];
            // флажок
            p[0].X = x + 4; p[0].Y = y + 4;
            p[1].X = x + 30; p[1].Y = y + 12;
            p[2].X = x + 4; p[2].Y = y + 20;
            g.FillPolygon(Brushes.Red, p);
            // древко
            g.DrawLine(Pens.Black, x + 4, y + 4, x + 4, y + 35);
            // буква "M" на флажке
            m[0].X = x + 8; m[0].Y = y + 14;
            m[1].X = x + 8; m[1].Y = y + 8;
            m[2].X = x + 10; m[2].Y = y + 10;
            m[3].X = x + 12; m[3].Y = y + 8;
            m[4].X = x + 12; m[4].Y = y + 14;
            g.DrawLines(Pens.White, m);
        }



        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About mainForm = new About();
            mainForm.ShowDialog();
        }

        private void правилаИгрыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Rules mainForm = new Rules();
            mainForm.ShowDialog();
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void panel1_MouseClick(object sender, MouseEventArgs e)
        {
            if (status == 2) return;

            // Запускаем таймер при первом клике
            if (!isFirstClick && status == 0 && gameTimer != null)
            {
                isFirstClick = true;
                gameTimer.Start();
            }

            if (status == 0) status = 1;

            // преобразуем координаты мыши в индексы
            // клетки поля, в которой был сделан щелчок;
            // (e.X, e.Y) - координаты точки формы,
            // в которой была нажата кнопка мыши;
            int row = (int)(e.Y / H) + 1,
            col = (int)(e.X / W) + 1;
            // координаты области вывода
            int x = (col - 1) * W + 1,
            y = (row - 1) * H + 1;
            // щелчок левой кнопки мыши
            if (e.Button == MouseButtons.Left)
            {
                // открыта клетка, в которой есть мина
                if (Pole[row, col] == 9)
                {
                    Pole[row, col] += 100;
                    // игра закончена
                    status = 2;
                    if (gameTimer != null)
                    {
                        gameTimer.Stop();
                    }// Останавливаем таймер

                    Messege gof = new Messege();
                    gof.SetMessage($"Вы проиграли! Время: {elapsedSeconds} сек");
                    gof.ShowDialog();

                    // перерисовать форму
                    this.panel1.Invalidate();
                }
                else
                if (Pole[row, col] < 9)
                    this.open(row, col);
            }
            // щелчок правой кнопки мыши
            else if (e.Button == MouseButtons.Right)
            {
                // в клетке не было флага, ставим его
                if (Pole[row, col] <= 9)
                {
                    nFlag += 1;
                    if (Pole[row, col] == 9)
                        nMin += 1;
                    Pole[row, col] += 200;

                    if ((nMin == NM) && (nFlag == NM))
                    {
                        // игра закончена
                        status = 2;
                        if (gameTimer != null)
                        {
                            gameTimer.Stop();
                        } // Останавливаем таймер

                        Messege mes = new Messege();
                        mes.SetMessage($"Поздравляем! Вы выиграли! Время: {elapsedSeconds} сек");
                        mes.ShowDialog();

                        // перерисовываем все игровое поле
                        this.Invalidate();
                    }
                    else
                        // перерисовываем только клетку
                        this.kletka(g, row, col, status);
                }
                else
                // в клетке был поставлен флаг,
                // повторный щелчок правой кнопки мыши
                // убирает его и закрывает клетку
                if (Pole[row, col] >= 200)
                {
                    nFlag -= 1;
                    Pole[row, col] -= 200;
                    // перерисовываем клетку
                    this.kletka(g, row, col, status);
                }
            }
        }

        private void новаяИграToolStripMenuItem_Click(object sender, EventArgs e)
        {
            newGame();
            showPole(g, status);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            showPole(g, status);
        }
    }
}
