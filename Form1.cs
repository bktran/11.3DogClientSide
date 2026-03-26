using System.Net.Http.Json;
using System.Text.Json;

namespace _11._3DogClientSide
{
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            client.BaseAddress = new Uri("http://localhost:5181/api/Dogs");

        }

        private void ClearFields(string fieldType)
        {
            fieldType.ToLower();
            if (fieldType == "add")
            {
                tbAddName.Text = "";
                tbAddBreed.Text = "";
                tbAddAge.Text = "";
                tbAddColor.Text = "";
            }
            else if (fieldType == "update")
            {
                tbUpdateName.Text = "";
                tbUpdateBreed.Text = "";
                tbUpdateAge.Text = "";
                tbUpdateColor.Text = "";
            }
        }

        private void btnCREATE_Click(object sender, EventArgs e)
        {
            if (dgDogs.CurrentRow == null ||
                string.IsNullOrEmpty(tbAddName.Text) ||
                string.IsNullOrEmpty(tbAddAge.Text) ||
                string.IsNullOrEmpty(tbAddBreed.Text) ||
                string.IsNullOrEmpty(tbAddColor.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }
            using StringContent content = new StringContent(JsonSerializer.Serialize(
                new Dog
                {
                    Name = tbAddName.Text,
                    Age = int.Parse(tbAddAge.Text),
                    Breed = tbAddBreed.Text,
                    Color = tbAddColor.Text,
                }
                ), System.Text.Encoding.UTF8, "application/json"
              );

            var response = client.PostAsync(client.BaseAddress, content).Result;
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show($"Added {tbAddName.Text}!");
                btnGET_Click(sender, e);
                ClearFields("add");
            }
            else
            {
                MessageBox.Show($"Error: {response.StatusCode}");
            }
        }

        private async void btnGET_Click(object sender, EventArgs e)
        {
            var dogs = await client.GetAsync(client.BaseAddress);
            if (dogs.IsSuccessStatusCode)
            {
                var dogList = await dogs.Content.ReadFromJsonAsync<List<Dog>>();
                dgDogs.DataSource = dogList;
                dgDogs.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            else
            {
                MessageBox.Show($"Error: {dogs.StatusCode}");
            }
        }

        private async void btnDELETE_Click(object sender, EventArgs e)
        {
            if (dgDogs.CurrentRow == null)
            {
                {
                    MessageBox.Show("Must select a dog to delete.");
                    return;
                }
            }
            var selectedDog = dgDogs.CurrentRow.DataBoundItem as Dog;
            var response = await client.DeleteAsync($"{client.BaseAddress}/{selectedDog?.Id}");

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show($"Deleted {selectedDog?.Name}!");
                btnGET_Click(sender, e); //refresh 
            }
            else
            {
                MessageBox.Show($"Error: {response.StatusCode}");
            }
        }

        private void btnPupulate_Click(object sender, EventArgs e)
        {
            if (dgDogs.CurrentRow == null)
            {
                MessageBox.Show("Select a dog");
                return;
            }

            var selectedDog = dgDogs.CurrentRow.DataBoundItem as Dog;
            tbUpdateName.Text = selectedDog.Name;
            tbUpdateBreed.Text = selectedDog.Breed;
            tbUpdateAge.Text = selectedDog.Age.ToString();
            tbUpdateColor.Text = selectedDog.Color;
        }

        private async void btnUPDATE_Click(object sender, EventArgs e)
        {
            if (dgDogs.CurrentRow == null ||
                string.IsNullOrEmpty(tbUpdateName.Text) ||
                string.IsNullOrEmpty(tbUpdateAge.Text) ||
                string.IsNullOrEmpty(tbUpdateBreed.Text) ||
                string.IsNullOrEmpty(tbUpdateColor.Text))
            {
                MessageBox.Show("Please select a dog and fill all fields.");
                return;
            }

            var selectedDog = dgDogs.CurrentRow.DataBoundItem as Dog;

            using StringContent content = new StringContent(JsonSerializer.Serialize(
                new Dog
                {
                    Id = selectedDog.Id,
                    Name = tbUpdateName.Text,
                    Age = int.Parse(tbUpdateAge.Text),
                    Breed = tbUpdateBreed.Text,
                    Color = tbUpdateColor.Text,
                }
            ), System.Text.Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"{client.BaseAddress}/{selectedDog.Id}", content);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show($"Selection updated!");
                btnGET_Click(sender, e);
            }
            else
            {
                MessageBox.Show($"Error: {response.StatusCode}");
            }
            ClearFields("update");
        }
    }
}
