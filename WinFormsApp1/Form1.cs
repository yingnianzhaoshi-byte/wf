namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            // using 类似 Java 的 try-with-resources，用完弹窗立刻释放底层资源
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "请选择工业图片";
                ofd.Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp";

                // 判断用户是否点了“打开”（而不是点取消）
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 关键防御：先销毁上一张图片占用的内存（?. 表示“如果不为空才执行”）
                        picMain.Image?.Dispose();
                        // 从选中的路径加载新图片
                        picMain.Image = Image.FromFile(ofd.FileName);
                    }
                    catch (Exception ex)
                    {
                        // 兜底捕获异常，防止软件直接闪退
                        MessageBox.Show($"图片加载失败：{ex.Message}", "错误");
                    }
                }
            }
        }

        private void picMain_Click(object sender, EventArgs e)
        {

        }
    }
}
