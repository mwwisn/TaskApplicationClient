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
using static TaskApiDesktop.TaskApi;
using TaskApiDesktop.Models;
namespace TaskApiDesktop
{
    public partial class Tasks : Form
    {
        public Tasks()
        {
            InitializeComponent();
            SetupListView();
            this.Load += async (s, e) => await Tasks_Load();

        }
        private void SetupListView()
        {
            listViewTasks.View = View.Details;
            listViewTasks.FullRowSelect = true;
            listViewTasks.GridLines = true;
            listViewTasks.Columns.Clear();

            listViewTasks.Columns.Add("ID", 50);
            listViewTasks.Columns.Add("Title", 100); // tymczasowe, zmieniane potem
            listViewTasks.Columns.Add("Description", 100); // tymczasowe
            listViewTasks.Columns.Add("Completed", 70);
        }
        public async Task Tasks_Load()
        {
            listViewTasks.Items.Clear();
            label1.Text = "Witaj " + Session.Username;
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Session.Token);

            var response = await client.GetAsync("https://localhost:7056/api/tasks");

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var tasks = JsonConvert.DeserializeObject<List<ToDoItem>>(responseBody);
                foreach (var task in tasks)
                {
                    var item = new ListViewItem(task.Id.ToString());
                    item.SubItems.Add(task.Title);
                    item.SubItems.Add(task.Description);
                    item.SubItems.Add(task.IsCompleted ? "Yes" : "No");
                    item.Tag = task;

                    listViewTasks.Items.Add(item);
                }
            }
        }

        private ToDoItem GetSelectedTask()
        {
            if (listViewTasks.SelectedItems.Count == 0) return null;
            return (ToDoItem)listViewTasks.SelectedItems[0].Tag;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var NewTaskAddForm = new TaskAdd(this);
            NewTaskAddForm.Show();

        }
        private async void button2_Click(object sender, EventArgs e)
        {
            var task = GetSelectedTask();
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Session.Token);
            var response = await client.DeleteAsync($"https://localhost:7056/api/Tasks/{task.Id}");
            if(response.IsSuccessStatusCode)
            {
                await Tasks_Load();
            }
            else
            {
                MessageBox.Show("Nie udalo sie usunac");
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            var task = GetSelectedTask();
            var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", Session.Token);
            var request = new
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = !task.IsCompleted,
                User = task.User,

            };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync($"https://localhost:7056/api/Tasks/{task.Id}", content);
            if (response.IsSuccessStatusCode)
            {
                await Tasks_Load();
            }
            else
            {
                MessageBox.Show("Nie udalo sie zmienic statusu");
            }
        }

        private void Tasks_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();            
        }
    }
}
