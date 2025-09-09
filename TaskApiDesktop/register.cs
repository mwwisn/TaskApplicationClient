using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace TaskApiDesktop
{
    public partial class register: Form
    {
        private TaskApi _parentForm;
        public register(TaskApi parentform)
        {
            InitializeComponent();
            _parentForm = parentform;
        }


        private async void button1_Click(object sender, EventArgs e)
        {
            var httpClient = new HttpClient();
            var request = new
            {
                Username = textBox1.Text,
                Password = textBox2.Text
            };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json,Encoding.UTF8, "application/json");
            try
            {
                var response = await httpClient.PostAsync("https://localhost:7056/api/Login/CreateUser", content);
                if (response.IsSuccessStatusCode)
                {
                    textBox1.Text = "";
                    textBox2.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"blad {ex.Message}");
;            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
