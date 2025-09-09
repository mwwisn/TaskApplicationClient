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
using TaskApiDesktop.Models;
namespace TaskApiDesktop
{
    public partial class TaskAdd: Form
    {
        private Tasks _parentForm;
        public TaskAdd(Tasks parentform)
        {
            InitializeComponent();
            _parentForm = parentform;
        }

        private async void button1_Click(object sender, EventArgs e)
        { 
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Session.Token);
            var request = new
            {
                Title = textBox1.Text,
                Description = textBox2.Text
            };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                var response = await client.PostAsync("https://localhost:7056/api/Tasks", content);
                if (response.IsSuccessStatusCode)
                {
                    var ResponseBody = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ToDoItem>(ResponseBody);
                    textBox1.Text = "";
                    textBox2.Text = "";
                    _parentForm.Tasks_Load();                    
                }
                else
                {
                    MessageBox.Show("Blad przeslania");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"BLAD {ex.Message}");
            }
        }
    }
}
