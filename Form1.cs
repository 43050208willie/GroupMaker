namespace GroupMaker
{
    public partial class Form1 : Form
    {

        int[]? seats;                  // 宣告整數陣列 seats，用來存放全班座號
        Random rnd = new Random();    // 宣告並建立 Random 亂數物件 rnd，供洗牌使用


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

           
            int n;                                                  // 先宣告整數變數 n
            if (!int.TryParse(textBox1.Text, out n))                // 試著轉換；如果失敗（不是數字或數字太大）
            {
                listBox1.Items.Clear();                             // 清空列表
                listBox1.Items.Add("請輸入合理的整數（不要太大）！"); // 提示使用者
                return;                                             // 直接結束，不往下執行
            }

            if (n <= 0 || n > 1000)                                 // 順便限制一下人數範圍（1～1000 人）
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("全班人數請輸入 1 到 1000 之間！");
                return;
            }

            seats = new int[n];                                     // 建立長度為 n 的整數陣列

            for (int i = 0; i < n; i++)                             // 用 for 迴圈跑索引 0 到 n-1
            {
                seats[i] = i + 1;                                   // 第 i 格放入座號 1 到 n
            }

            listBox1.Items.Clear();                                 // 先清空 listBox1 裡原本的項目

            for (int i = 0; i < seats.Length; i++)                  // 用 for 迴圈走訪陣列裡的每一個座號
            {
                listBox1.Items.Add(seats[i] + " 號");               // 把座號加上「 號」加入 listBox1
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            if (seats == null)                              // 如果還沒按過「產生座號」，陣列是空的
            {
                listBox1.Items.Clear();                    // 清空列表
                listBox1.Items.Add("請先產生座號");        // 提示使用者
                return;                                     // 結束事件
            }

            int total = seats.Length;                       // 全班總人數
            int groupSize = int.Parse(textBox2.Text);       // 從 textBox2 取得每組人數 n

            if (groupSize <= 0)                             // 簡單防呆：每組人數不能小於等於 0
            {
                listBox1.Items.Clear();
                listBox1.Items.Add("每組人數請輸入大於 0 的數字");

                return;
            }
            if (groupSize > total)                          // 如果每組人數大於全班總人數
            {
                listBox1.Items.Clear();                    // 清空列表
                listBox1.Items.Add("每組人數不能大於全班人數！"); // 提示使用者
                return;                                     // 結束事件，不往下執行
            }
            // 1. 先用 for 迴圈與 Random 洗牌（打亂 seats 陣列）
            for (int i = total - 1; i > 0; i--)             // 從最後一格往前跑
            {
                int j = rnd.Next(0, i + 1);                 // 隨機抽 0 到 i 之間的索引 j
                int temp = seats[i];                        // 用 temp 暫存 seats[i]
                seats[i] = seats[j];                        // 把 seats[j] 換到 i 的位置
                seats[j] = temp;                            // 把暫存的值放回 j 的位置
            }

            // 2. 計算總共要分幾組，以及多出來幾個人
            int groupCount = total / groupSize;             // 完整滿人的組數
            int remainder = total % groupSize;              // 多出來的人數（餘數）

            bool extraAsNewGroup = false;                   // 記錄多出來的人是否「獨立成一組」
            if (remainder == groupSize - 1 && remainder > 0) // 如果多出來的剛好是 n-1 人（且大於 0）
            {
                groupCount++;                               // 總組數多加 1 組給他們
                extraAsNewGroup = true;                     // 標記為獨立成組
            }

            // 3. 用一個陣列來記錄「每一組分別要有幾個人」
            int[] sizes = new int[groupCount];              // sizes[g] 代表第 g 組的人數

            if (extraAsNewGroup)                            // 情況 A：多出來的人獨立一組
            {
                for (int g = 0; g < groupCount - 1; g++)    // 前面的完整組別
                {
                    sizes[g] = groupSize;                   // 每組都是 groupSize 人
                }
                sizes[groupCount - 1] = remainder;          // 最後一組放多出來的 n-1 人
            }
            else                                            // 情況 B：多出來的人小於 n-1，平均分給其他組
            {
                for (int g = 0; g < groupCount; g++)        // 先讓每一組都是基本人數
                {
                    sizes[g] = groupSize;
                }
                for (int r = 0; r < remainder; r++)         // 把多出來的 r 個人依序分給前幾組（每組 +1 人）
                {
                    sizes[r % groupCount]++;                // 用 % 確保萬一餘數大於組數時能輪流發
                }
            }

            // 4. 照著 sizes 陣列的人數，先把每一組內由小到大排序，再印到 lstResult
            listBox1.Items.Clear();                        // 先清空列表
            int index = 0;                                  // 記錄目前發到 seats 陣列的第幾個人

            for (int g = 0; g < groupCount; g++)            // 外層迴圈：跑每一組
            {
                int start = index;                          // 記住這一組在 seats 陣列的起始位置
                int end = index + sizes[g];                 // 記住這一組的結束位置（不包含 end）

                // 用兩層 for 迴圈把這一組的座號由小到大排序（小排前面，大排後面）
                for (int a = start; a < end - 1; a++)       // 前面比較的座號位置
                {
                    for (int b = a + 1; b < end; b++)       // 後面比較的座號位置
                    {
                        if (seats[a] > seats[b])            // 如果前面的座號比後面大，就交換
                        {
                            int temp = seats[a];            // 暫存大的座號
                            seats[a] = seats[b];            // 小的移到前面
                            seats[b] = temp;                // 大的移到後面
                        }
                    }
                }

               listBox1.Items.Add("第 " + (g + 1) + " 組（" + sizes[g] + " 人）："); // 印出組別與人數

                for (int k = 0; k < sizes[g]; k++)          // 依照這一組該有幾個人，印出排好序的座號
                {
                    if (k == 0)                             // 如果是這一組的第 1 個人（索引為 0）
                    {
                        listBox1.Items.Add("  " + seats[index] + " 號（組長）"); // 後面加上「（組長）」
                    }
                    else                                    // 其他組員
                    {
                        listBox1.Items.Add("  " + seats[index] + " 號");         // 正常顯示座號
                    }
                    index++;                                // 換下一個座號
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            textBox1.Text = "";        // 清空全班人數輸入框
            textBox2.Text = "";        // 清空每組人數輸入框
            listBox1.Items.Clear();   // 清空顯示結果的 ListBox
            seats = null;              // 把存放座號的陣列也歸零（設回空的狀態）
            textBox1.Focus();          // 把游標自動移回全班人數輸入框，方便直接重打
        }
    }
    }

        
    


