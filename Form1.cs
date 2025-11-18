using System.Data;

namespace SharpCalculator
{
    public partial class Form1 : Form
    {

        string currentCalculation = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button_click(object sender, EventArgs e)
        {
            currentCalculation += (sender as Button).Text;
            textBox.Text = currentCalculation;
        }

        private void button_Equals_click(object sender, EventArgs e)
        {
            try
            {
                // compure rend le résultat avec une virgule mais utilise que des points dans le calcul. Pour les prochains calculs, on remplace les virgules par des points
                currentCalculation = currentCalculation.Replace(',', '.');
                textBox.Text = new DataTable().Compute(currentCalculation, null).ToString();
                currentCalculation = textBox.Text;
            }
            catch
            {
                textBox.Text = "ERROR";
                currentCalculation = "";

            }
        }

        private void button_Clear_button(object sender, EventArgs e)
        {
            textBox.Text = "0";
            currentCalculation = "";
        }

        private void button_ClearEntry_button(object sender, EventArgs e)
        {
            if (currentCalculation.Length > 0)
            {
                currentCalculation = currentCalculation.Remove(currentCalculation.Length - 1);
                textBox.Text = currentCalculation;
            }
        }






    }
}

