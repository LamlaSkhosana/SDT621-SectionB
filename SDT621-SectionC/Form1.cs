namespace SDT621_SectionC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string code = "722623527";

            txtCode.Text = code;

            string make = "MakeInput";

            txtMake.Text = make;
            
        }
    }
}
