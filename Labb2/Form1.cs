namespace Labb2
{
    public partial class Form1 : Form
    {
        Bankomat atm = new Bankomat();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInit_Click(object sender, EventArgs e)
        {
            try
            {
                atm.Init(
                    int.Parse(txtID.Text),
                    int.Parse(txtMin.Text),
                    int.Parse(txtMax.Text)
                );

                MessageBox.Show("Банкомат ініціалізовано");
            }
            catch
            {
                MessageBox.Show("Помилка введення");
            }
        }

        
        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                atm.LoadMoney(
                    int.Parse(txt10.Text),
                    int.Parse(txt20.Text),
                    int.Parse(txt50.Text),
                    int.Parse(txt100.Text),
                    int.Parse(txt200.Text),
                    int.Parse(txt500.Text),
                    int.Parse(txt1000.Text)
                );

                MessageBox.Show("Купюри завантажено");
            }
            catch
            {
                MessageBox.Show("Помилка введення");
            }
            MessageBox.Show(atm.ToString());
        }


        
        private void btnShow_Click(object sender, EventArgs e)
        {
            txtInfo.Text = atm.ToString();
        }
        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void tabPage1_Click(object sender, EventArgs e) { }

        private void tabPage2_Click(object sender, EventArgs e) { }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void btnWithdraw_Click_1(object sender, EventArgs e)
        {
            int sum;

            if (!int.TryParse(txtWithdraw.Text.Trim(), out sum))
            {
                MessageBox.Show("Введи правильне число");
                return;
            }

            if (atm.Withdraw(sum))
                MessageBox.Show("Гроші видано");
            else
                MessageBox.Show("Неможливо видати гроші");
        }
    }
}
