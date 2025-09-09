using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskApiDesktop
{
    public partial class TaskApi: Form
    {
        public TaskApi()
        {
            InitializeComponent();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var RegisterForm = new register(this);
            RegisterForm.Show();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            var login = textBox1.Text;
            var password = textBox2.Text;
            bool succes = await Logowanie.Login(login, password);
            if(succes)
            {
                var TaskForm = new Tasks();
                TaskForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Złe dane");
            }
        }
    }
}
