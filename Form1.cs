using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HelperDemo.Helpers;

namespace HelperDemo
{
    public partial class Form1 : Form
    {
        private MathHelper math;
        private FileHelper file;
        private StringHelper str;
        public Form1()
        {
            InitializeComponent();
            math = new MathHelper();
            file = new FileHelper();
            str = new StringHelper();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int result = math.Add(10, 20);
            MessageBox.Show("加總結果：" + result);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = "Hello World!";
            string upper = str.ToUpperCase(text);
            MessageBox.Show("大寫字串：" + upper);
        }

        private void Form1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string path = "test.txt";
            file.SaveText(path, "這是寫入的文字！");
            string content = file.ReadText(path);
            MessageBox.Show("檔案內容：" + content);
        }
    }
}
