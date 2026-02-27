using System;
using System.Drawing;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;
namespace greedy_snake
{
    public partial class Form1 : Form
    {
        public Point[] snkList = new Point[600];
        public int snkLen = 5;
        public int foodQuantity = 2;
        public int foodQuantityNow = 0;
        public byte snkDirection = 1;  //1:往右 2:往下 3:往左 4:往上
        public int score = 0;
        public int speed = 300;
        public int time = 60;
        public bool pause = false;  //true:暫停 false:不暫停
        public bool canReceiveInput = true; //接收輸入
                                            //為了不讓還在繪製圖形的時候就改變輸入，進而導致預期外的錯誤
        public byte diff = 1;   //0:簡單 1:普通 2:困難
        public int creatWall = 0;   //時間到就建牆
        List<Bitmap> foodList = new List<Bitmap>();
        public Point[] foodLct = new Point[3];
        Random rnd = new Random();
        List<Bitmap> wallList = new List<Bitmap>();
        public Point[] wallLct = new Point[3];

        public Form1()
        {
            InitializeComponent();
            // 初始化Bitmap，添加3個空白的Bitmap
            for (int i = 0; i < 3; i++)
            {
                foodList.Add(new Bitmap(15, 15));
            }
            for (int i = 0; i < 3; i++)
            {
                wallList.Add(new Bitmap(15, 15));
            }

            // 獲取當前工作目錄
            string currentDirectory = Directory.GetCurrentDirectory();
            //在index 0 放置原始的 Bitmap
            foodList[0] = new Bitmap(Path.Combine(currentDirectory, "..\\resorce\\apple-removebg-20x20.jpg"));
            //在index 0 放置原始的 Bitmap
            wallList[0] = new Bitmap(Path.Combine(currentDirectory, "..\\resorce\\walls.jpg"));

            //將原始的 Bitmap 復制到index 1~3
            foodList[1] = foodList[0].Clone() as Bitmap;
            foodList[2] = foodList[0].Clone() as Bitmap;

            // 將原始的 Bitmap 復制到index 1~3
            wallList[1] = wallList[0].Clone() as Bitmap;
            wallList[2] = wallList[0].Clone() as Bitmap;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //確保功能正常
            btn_start.Visible = true;
            btn_start.Enabled = true;

            lbl_time.Visible = true;    //時間顯示
            lbl_point.Visible = false;  //分數不顯示
            lbl_diffSelection.Visible = true;
            lbl_speedSelection.Visible = true;
            lbl_timeSelection.Visible = true;

            comboBox_diff.Visible = true;
            comboBox_speed.Visible = true;
            comboBox_time.Visible = true;
            comboBox_diff.Enabled = true;
            comboBox_speed.Enabled = true;
            comboBox_time.Enabled = true;

            //時間先不啟動
            timer1.Enabled = false;
            timer_gametime.Enabled = false;
            timer_creatwall.Enabled = false;

            comboBox_time.SelectedIndex = 1;
            comboBox_diff.SelectedIndex = 1;
            comboBox_speed.SelectedIndex = 1;
        }

        private void btn_start_Click(object sender, EventArgs e)
        {
            //確保按鈕不干擾運行、遊戲介面改變
            btn_start.Visible = false;
            btn_start.Enabled = false;

            comboBox_diff.Visible = false;
            comboBox_speed.Visible = false;
            comboBox_time.Visible = false;
            comboBox_diff.Enabled = false;
            comboBox_speed.Enabled = false;
            comboBox_time.Enabled = false;

            lbl_diffSelection.Visible = false;
            lbl_speedSelection.Visible = false;
            lbl_timeSelection.Visible = false;
            lbl_point.Visible = true;   //分數顯示

            //遊戲建構
            Init();
            for (int i = 1; i <= snkLen; i++)
            {
                firstSnk(snkList[i].X, snkList[i].Y);
            }

            //計時器的設定
            timer1.Enabled = true;
            timer_gametime.Enabled = true;
            if (diff == 2)
            {
                timer_creatwall.Enabled = true;
            }
        }

        //遊戲邏輯-第一隻蛇建構
        void Init()
        {
            int startLct = 0;   //startlocation
            snkLen = 5;
            for (int i = 5; i >= 1; i--)
            {
                snkList[i].X = startLct;
                snkList[i].Y = 60;
                startLct += 20;
            }
        }

        //圖形渲染-繪製第一隻蛇及邊界
        void firstSnk(int x, int y)
        {
            using (Graphics g = this.CreateGraphics())
            {
                Pen pen1 = new Pen(Color.Blue, 1);
                SolidBrush brush1 = new SolidBrush(Color.Red);

                g.DrawRectangle(pen1, x, y, 15, 15);
                g.FillRectangle(brush1, x, y, 15, 15);

                //邊界線
                g.DrawLine(new Pen(Color.Black), 0, 45, 600, 45);
            }
        }

        //遊戲邏輯-已移動過的蛇
        void snkMove(int snkDirection)
        {
            //移動軌跡的座標變化
            for (int i = snkLen; i > 1; i--)    //給身體直接賦予值(2~snkLen)
            {
                snkList[i].X = snkList[i - 1].X;
                snkList[i].Y = snkList[i - 1].Y;
            }
            if (snkDirection == 1)  //再根據方向(snkDirection)來改變蛇頭座標
            { snkList[1].X += 20; }
            else if (snkDirection == 2)
            { snkList[1].Y += 20; }
            else if (snkDirection == 3)
            { snkList[1].X -= 20; }
            else if (snkDirection == 4)
            { snkList[1].Y -= 20; }
            Drawing();
        }

        //遊戲邏輯-食物數量控管
        void foodobj()
        {
            for (int i = 0; i < foodQuantity; i++)
            {
                while (foodLct[i].X == 0 && foodLct[i].Y == 0)
                {
                    // 生成食物的隨機坐標
                    int foodX = rnd.Next(0, 28) * 20; // 調整寬度範圍以確保不會出界
                    int foodY = rnd.Next(3, 30) * 20; // 調整高度範圍以確保不會出界
                    foodLct[i].X = foodX;
                    foodLct[i].Y = foodY;

                    //食物不會出生在蛇的位子
                    for (int j = 1; j <= snkLen; j++)
                    {
                        if (foodLct[i].X == snkList[j].X && foodLct[i].Y == snkList[j].Y)
                        {
                            foodLct[i].X = 0;
                            foodLct[i].Y = 0;
                            break;
                        }
                    }
                    //食物不會出生在牆壁的位子
                    for (int j = 0; j < 3; j++)
                    {
                        if (foodLct[i].X == wallLct[j].X && foodLct[i].Y == wallLct[j].Y)
                        {
                            foodLct[i].X = 0;
                            foodLct[i].Y = 0;
                            break;
                        }
                    }
                    foodQuantityNow++;
                }
            }
        }
        //遊戲邏輯-牆壁座標控管
        void creatwallobj()
        {
            for (int i = 0; i < 3; i++)
            {
                while (wallLct[i].X == 0 && wallLct[i].Y == 0)
                {
                    //生成牆壁的隨機坐標
                    int wallX = rnd.Next(0, 28) * 20; //調整寬度範圍以確保不會出界
                    int wallY = rnd.Next(3, 30) * 20; //調整高度範圍以確保不會出界
                    wallLct[i].X = wallX;
                    wallLct[i].Y = wallY;

                    //牆壁不會出生在蛇的位子
                    for (int j = 1; j <= snkLen; j++)
                    {
                        if (wallLct[i].X == snkList[j].X && wallLct[i].Y == snkList[j].Y)
                        {
                            wallLct[i].X = 0;
                            wallLct[i].Y = 0;
                            break;
                        }
                    }

                    //牆壁不會出生在食物的位子
                    for (int j = 0; j <= foodQuantity; j++)
                    {
                        if (wallLct[i].X == foodLct[j].X && wallLct[i].Y == foodLct[j].Y)
                        {
                            wallLct[i].X = 0;
                            wallLct[i].Y = 0;
                            break;
                        }
                    }
                }
            }
        }

        //重製牆壁座標
        void resetWall()
        {
            for(int i = 0; i < 3; i++)
            {
                wallLct[i].X = 0;
                wallLct[i].Y = 0;
            }
        }

        //圖形渲染-繪製已移動過的蛇及既有物件
        void Drawing()
        {
            using (Graphics g = this.CreateGraphics())
            {
                Pen pen1 = new Pen(Color.Blue, 1);
                SolidBrush brush1 = new SolidBrush(Color.Red);
                SolidBrush brush2 = new SolidBrush(Color.Yellow);

                //先清除
                g.Clear(Color.White);

                //再畫新蛇
                g.DrawRectangle(pen1, snkList[1].X, snkList[1].Y, 15, 15);  //蛇頭
                g.FillRectangle(brush2, snkList[1].X, snkList[1].Y, 15, 15);    //蛇頭

                for (int i = 2; i <= snkLen; i++)   //蛇本體
                {
                    g.DrawRectangle(pen1, snkList[i].X, snkList[i].Y, 15, 15);
                    g.FillRectangle(brush1, snkList[i].X, snkList[i].Y, 15, 15);
                }

                //邊界線
                g.DrawLine(new Pen(Color.Black), 0, 45, 600, 45);

                //繪製食物
                for (int i = 0; i < foodLct.Length; i++)
                {
                    if (foodLct[i].X != 0 && foodLct[i].Y != 0)
                    {
                        // 取得對應的 Bitmap
                        Bitmap currentFoodBitmap = foodList[i % foodList.Count];

                        // 繪製 Bitmap 到座標上
                        g.DrawImage(currentFoodBitmap, foodLct[i].X, foodLct[i].Y);
                    }
                }

                //如果是困難模式，就繪製牆壁
                if (diff == 2)
                {
                    for (int i = 0; i < wallLct.Length; i++)
                    {
                        if (wallLct[i].X != 0 && wallLct[i].Y != 0)
                        {
                            // 取得對應的 Bitmap
                            Bitmap currentWallBitmap = wallList[i % foodList.Count];

                            // 繪製 Bitmap 到座標上
                            g.DrawImage(currentWallBitmap, wallLct[i].X, wallLct[i].Y);
                        }
                    }
                }
            }

        }

        //遊戲控制-移動方向
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //往左的時候不可往右 往上的時候不能往下 避免180度轉彎撞到自己
            if (canReceiveInput)
            {
                if (e.KeyCode == Keys.Right && snkDirection != 3)
                    snkDirection = 1;
                else if (e.KeyCode == Keys.Down && snkDirection != 4)
                    snkDirection = 2;
                else if (e.KeyCode == Keys.Left && snkDirection != 1)
                    snkDirection = 3;
                else if (e.KeyCode == Keys.Up && snkDirection != 2)
                    snkDirection = 4;

                if(speed > 50)     //非高速會有輸入延遲
                {
                    canReceiveInput = false;
                }
            }

        }

        //遊戲控制-推進遊戲進度
        private void timer1_Tick(object sender, EventArgs e)
        {
            update();
            canReceiveInput = true;
        }

        //遊戲控制-呼叫遊戲邏輯
        void update()
        {
            snkMove(snkDirection);
            isDead();
            foodobj();
            isEat();
            myPoint();
        }

        //遊戲邏輯-是否符合結束條件
        void isDead()
        {
            if (isTouchself())
            {
                timer1.Enabled = false;
                timer_gametime.Enabled = false;
                lbl_time.Text = "時間:0秒";
                MessageBox.Show("撞到自己啦!!!" + "得分" + score);
            }
            else if (isOut())
            {
                timer1.Enabled = false;
                timer_gametime.Enabled = false;
                lbl_time.Text = "時間:0秒";
                MessageBox.Show("出界啦!!!" + "得分:" + score);
            }
            else if (isTimeUp())
            {
                timer1.Enabled = false;
                timer_gametime.Enabled = false;
                lbl_time.Text = "時間:0秒";
                MessageBox.Show("時間到!!!" + "得分:" + score);
            }
            else if (isTouchWall())
            {
                timer1.Enabled = false;
                timer_gametime.Enabled = false;
                lbl_time.Text = "時間:0秒";
                MessageBox.Show("撞牆啦!!!" + "得分:" + score);
            }
        }

        //遊戲邏輯-是否吃到食物
        void isEat()
        {
            for (int i = 0; i < foodQuantity; i++)
            {
                if (snkList[1].X == foodLct[i].X && snkList[1].Y == foodLct[i].Y)
                {
                    foodLct[i].X = 0;
                    foodLct[i].Y = 0;
                    score += 10;
                    snkLen += 1;
                    foodQuantityNow--;
                }
            }
        }
        //遊戲邏輯-是否撞牆
        bool isTouchWall()
        {
            for (int i = 0; i < 3; i++)
            {
                if (snkList[1].X == wallLct[i].X && snkList[1].Y == wallLct[i].Y)
                {
                    return true;
                }
            }
            return false;
        }

        //遊戲控制-顯示分數
        void myPoint()
        {
            lbl_point.Text = "得分:" + score;
        }
        //遊戲控制-時間變化
        private void timer_gametime_Tick(object sender, EventArgs e)
        {
            if (time < 999 && time > 0)
            {
                time--;
                lbl_time.Text = "時間" + time + "秒";
            }
        }

        //遊戲邏輯-是否符合結束條件1-碰到自己
        bool isTouchself()
        {
            for (int i = 2; i <= snkLen; i++)
            {
                if (snkList[1].X == snkList[i].X && snkList[1].Y == snkList[i].Y)
                {
                    return true;
                }
            }
            return false;
        }

        //遊戲邏輯-是否符合結束條件2-出界
        bool isOut()
        {
            if (snkList[1].X > 560 || snkList[1].Y > 580 || snkList[1].X < 0 || snkList[1].Y < 60)
            {
                return true;
            }
            return false;
        }

        //遊戲邏輯-是否符合結束條件3-時間到
        bool isTimeUp()
        {
            if (time == 0)
            {
                return true;
            }
            return false;
        }

        //客戶端的輸入變數1-難度
        private void comboBox_diff_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedText = comboBox_diff.SelectedItem.ToString();
            if (selectedText == "簡單")
            {
                diff = 0;
                foodQuantity = 3;
            }
            else if (selectedText == "普通")
            {
                diff = 1;
                foodQuantity = 2;
            }
            else if (selectedText == "困難")
            {
                diff = 2;
                foodQuantity = 1;
            }
        }

        //客戶端的輸入變數2-時間
        private void comboBox_time_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedText = comboBox_time.SelectedItem.ToString();
            if (selectedText == "30秒")
            {
                time = 30;
                lbl_time.Text = "時間:" + time + "秒";
            }
            else if (selectedText == "60秒")
            {
                time = 60;
                lbl_time.Text = "時間:" + time + "秒";
            }
            else if (selectedText == "90秒")
            {
                time = 90;
                lbl_time.Text = "時間:" + time + "秒";
            }
            else if (selectedText == "無限")
            {
                time = 1000;
                lbl_time.Text = "時間:" + "無限";
            }
        }

        //客戶端的輸入變數3-速度
        private void comboBox_speed_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedText = comboBox_speed.SelectedItem.ToString();
            if (selectedText == "慢")
            {   
                timer1.Interval = 500;
            }
            else if (selectedText == "正常")
            {
                timer1.Interval = 300;
            }
            else if (selectedText == "微快")
            {
                timer1.Interval = 150;
            }
            else if (selectedText == "快")
            {
                timer1.Interval = 50;
            }
            else if (selectedText == "那是非常快")
            {
                timer1.Interval = 25;
            }
        }

        //遊戲控制-牆壁生成時間
        private void timer_creatwall_Tick(object sender, EventArgs e)
        {
            if(creatWall % 10 == 0)
            {
                resetWall();
                creatwallobj();
                creatWall = 0;
            }
            creatWall += 1;
        }
    }
}
