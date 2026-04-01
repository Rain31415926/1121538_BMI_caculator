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

            cmbHeightUnit.Items.AddRange(new string[] { "cm", "m", "in" });
            cmbHeightUnit.SelectedIndex = 0;

            cmbWeightUnit.Items.AddRange(new string[] { "kg", "lb" });
            cmbWeightUnit.SelectedIndex = 0;

            // 讓使用者可以使用鍵盤操作
            this.AcceptButton = btnCalculate; // 綁定 Enter 鍵為計算
            this.ActiveControl = txtHeight;    // 預設游標停留在身高輸入框

            // 初始隱藏結果標籤
            lblResult.Visible = false;
            lblStatus.Visible = false;
            lblAdvice.Visible = false;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtHeight.Text, out double height) && double.TryParse(txtWeight.Text, out double weight))
            {
                if (height > 0 && weight > 0)
                {
                    double heightInMeters = height;
                    if (cmbHeightUnit.SelectedItem.ToString() == "cm")
                    {
                        heightInMeters = height / 100.0;
                    }
                    else if (cmbHeightUnit.SelectedItem.ToString() == "in")
                    {
                        heightInMeters = height * 0.0254;
                    }

                    double weightInKg = weight;
                    if (cmbWeightUnit.SelectedItem.ToString() == "lb")
                    {
                        weightInKg = weight * 0.453592;
                    }

                    double bmi = weightInKg / (heightInMeters * heightInMeters);

                    // 顯示結果標籤
                    lblResult.Visible = true;
                    lblStatus.Visible = true;
                    lblAdvice.Visible = true;

                    lblResult.Text = $"您的 BMI: {Math.Round(bmi, 2)}";

                    if (bmi < 18.5)
                    {
                        lblStatus.Text = "狀態: 體重過輕";
                        lblStatus.ForeColor = Color.Blue;
                        lblAdvice.Text = "健康建議: 您需要多吃點有營養的食物，並適度運動增肌。";
                        lblAdvice.ForeColor = Color.Blue;
                    }
                    else if (bmi < 24)
                    {
                        lblStatus.Text = "狀態: 正常範圍";
                        lblStatus.ForeColor = Color.Green;
                        lblAdvice.Text = "健康建議: 太棒了！請繼續保持均衡飲食與規律運動。";
                        lblAdvice.ForeColor = Color.Green;
                    }
                    else if (bmi < 27)
                    {
                        lblStatus.Text = "狀態: 過重";
                        lblStatus.ForeColor = Color.Orange;
                        lblAdvice.Text = "健康建議: 注意飲食控制，建議開始增加運動量以維持健康。";
                        lblAdvice.ForeColor = Color.Orange;
                    }
                    else if (bmi < 30)
                    {
                        lblStatus.Text = "狀態: 輕度肥胖";
                        lblStatus.ForeColor = Color.DarkOrange;
                        lblAdvice.Text = "健康建議: 應尋求專業評估，進行飲食調整與規律運動計畫。";
                        lblAdvice.ForeColor = Color.DarkOrange;
                    }
                    else if (bmi < 35)
                    {
                        lblStatus.Text = "狀態: 中度肥胖";
                        lblStatus.ForeColor = Color.Red;
                        lblAdvice.Text = "健康建議: 對健康有顯著影響，建議立即就醫進行減重指導。";
                        lblAdvice.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblStatus.Text = "狀態: 重度肥胖";
                        lblStatus.ForeColor = Color.DarkRed;
                        lblAdvice.Text = "健康建議: 您的健康風險很高，請務必尋求醫療專業協助。";
                        lblAdvice.ForeColor = Color.DarkRed;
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHeight.Clear();
            txtWeight.Clear();

            cmbHeightUnit.SelectedIndex = 0;
            cmbWeightUnit.SelectedIndex = 0;

            lblResult.Visible = false;
            lblStatus.Visible = false;
            lblAdvice.Visible = false;

            txtHeight.Focus();
        }
    }
}
