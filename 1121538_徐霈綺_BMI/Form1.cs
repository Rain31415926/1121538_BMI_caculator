using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1121538_徐霈綺_BMI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 讓使用者可以使用鍵盤操作
            this.AcceptButton = btnCalculate; // 綁定 Enter 鍵為計算
            this.ActiveControl = txtHeight;    // 預設游標停留在身高輸入框
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtHeight.Text, out double height) && double.TryParse(txtWeight.Text, out double weight))
            {
                if (height > 0 && weight > 0)
                {
                    double heightInMeters = height / 100.0;
                    double bmi = weight / (heightInMeters * heightInMeters);
                    lblResult.Text = $"您的 BMI: {Math.Round(bmi, 2)}";

                    if (bmi < 18.5)
                    {
                        lblStatus.Text = "狀態: 體重過輕";
                        lblStatus.ForeColor = Color.Blue;
                    }
                    else if (bmi < 24)
                    {
                        lblStatus.Text = "狀態: 正常範圍";
                        lblStatus.ForeColor = Color.Green;
                    }
                    else if (bmi < 27)
                    {
                        lblStatus.Text = "狀態: 過重";
                        lblStatus.ForeColor = Color.Orange;
                    }
                    else if (bmi < 30)
                    {
                        lblStatus.Text = "狀態: 輕度肥胖";
                        lblStatus.ForeColor = Color.DarkOrange;
                    }
                    else if (bmi < 35)
                    {
                        lblStatus.Text = "狀態: 中度肥胖";
                        lblStatus.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblStatus.Text = "狀態: 重度肥胖";
                        lblStatus.ForeColor = Color.DarkRed;
                    }
                }
                else
                {
                    MessageBox.Show("身高與體重必須大於 0", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("請輸入有效的數字", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
