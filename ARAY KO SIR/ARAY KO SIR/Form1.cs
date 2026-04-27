namespace ARAY_KO_SIR
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Booking Bookinginfo = new Booking();
            Bookinginfo.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Room RoomInfo = new Room();
            RoomInfo.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Guest Guest = new Guest();
            Guest.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Employee Employee = new Employee();
            Employee.Show();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Bill Bill = new Bill();
            Bill.Show();    
        }
    }
}
