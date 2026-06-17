using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ProjectKirill
{
    public partial class Form1 : Form
    {
        private TabControl mainTabControl;
        private DataGridView dgvClients, dgvMenu, dgvOrders;
        private string connString = @"Server=(localdb)\mssqllocaldb;Database=CafeDB;Trusted_Connection=True;Encrypt=False";

        // Поля ввода для Клиентов
        private TextBox txtClientLastName, txtClientFirstName, txtClientPhone;
        // Поля ввода для Меню
        private TextBox txtDishName, txtDishPrice;

        // Поля ввода для Заказов (Новое)
        private ComboBox cbOrderClient, cbOrderDish;
        private NumericUpDown numOrderQuantity;

        public Form1()
        {
            InitializeComponent();
            SetupCustomInterface();
        }

        private void SetupCustomInterface()
        {
            this.Text = "Система заказов кафе (База подключена)";
            this.Width = 950;
            this.Height = 650;

            mainTabControl = new TabControl { Dock = DockStyle.Fill };

            // ---------------- ВКЛАДКА КЛИЕНТЫ ----------------
            TabPage tpClients = new TabPage("Клиенты");
            dgvClients = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = System.Drawing.Color.White, ReadOnly = true };
            dgvClients.DataError += (s, e) => { e.ThrowException = false; };

            Panel pnlClients = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = System.Drawing.Color.LightGray };
            txtClientLastName = new TextBox { Left = 10, Top = 20, Width = 150, PlaceholderText = "Фамилия" };
            txtClientFirstName = new TextBox { Left = 170, Top = 20, Width = 150, PlaceholderText = "Имя" };
            txtClientPhone = new TextBox { Left = 330, Top = 20, Width = 150, PlaceholderText = "Телефон" };
            Button btnAddClient = new Button { Left = 500, Top = 18, Width = 130, Height = 25, Text = "Добавить клиента" };
            btnAddClient.Click += BtnAddClient_Click;

            pnlClients.Controls.AddRange(new Control[] { txtClientLastName, txtClientFirstName, txtClientPhone, btnAddClient });
            tpClients.Controls.Add(dgvClients);
            tpClients.Controls.Add(pnlClients);

            // ---------------- ВКЛАДКА МЕНЮ ----------------
            TabPage tpMenu = new TabPage("Меню");
            dgvMenu = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = System.Drawing.Color.White, ReadOnly = true };
            dgvMenu.DataError += (s, e) => { e.ThrowException = false; };

            Panel pnlMenu = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = System.Drawing.Color.LightGray };
            txtDishName = new TextBox { Left = 10, Top = 20, Width = 200, PlaceholderText = "Название блюда" };
            txtDishPrice = new TextBox { Left = 220, Top = 20, Width = 100, PlaceholderText = "Цена (0.00)" };
            Button btnAddDish = new Button { Left = 340, Top = 18, Width = 130, Height = 25, Text = "Добавить блюдо" };
            btnAddDish.Click += BtnAddDish_Click;

            pnlMenu.Controls.AddRange(new Control[] { txtDishName, txtDishPrice, btnAddDish });
            tpMenu.Controls.Add(dgvMenu);
            tpMenu.Controls.Add(pnlMenu);

            // ---------------- ВКЛАДКА ЗАКАЗЫ (ОБНОВЛЕНО) ----------------
            TabPage tpOrders = new TabPage("Заказы");
            dgvOrders = new DataGridView { Dock = DockStyle.Fill, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = System.Drawing.Color.White, ReadOnly = true };
            dgvOrders.DataError += (s, e) => { e.ThrowException = false; };

            // Нижняя панель для оформления заказов
            Panel pnlOrders = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = System.Drawing.Color.LightGray };

            cbOrderClient = new ComboBox { Left = 10, Top = 20, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cbOrderDish = new ComboBox { Left = 200, Top = 20, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            numOrderQuantity = new NumericUpDown { Left = 390, Top = 20, Width = 70, Minimum = 1, Maximum = 100, Value = 1 };

            Button btnAddOrder = new Button { Left = 480, Top = 18, Width = 130, Height = 25, Text = "Оформить заказ" };
            btnAddOrder.Click += BtnAddOrder_Click;

            pnlOrders.Controls.AddRange(new Control[] { cbOrderClient, cbOrderDish, numOrderQuantity, btnAddOrder });
            tpOrders.Controls.Add(dgvOrders);
            tpOrders.Controls.Add(pnlOrders);

            // Сборка интерфейса
            mainTabControl.TabPages.AddRange(new TabPage[] { tpClients, tpMenu, tpOrders });
            this.Controls.Add(mainTabControl);

            // Обновляем списки в выпадающих окнах при переключении на вкладку Заказы
            mainTabControl.SelectedIndexChanged += (s, e) => {
                if (mainTabControl.SelectedTab == tpOrders) UpdateOrderDropdowns();
            };
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                DatabaseHelper.InitializeDatabase();
                LoadAllData();
                UpdateOrderDropdowns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при старте: " + ex.Message);
            }
        }

        private void LoadAllData()
        {
            FillGrid("Clients", dgvClients);
            FillGrid("Dish", dgvMenu);
            FillGrid("Orders", dgvOrders);
        }

        private void FillGrid(string tableName, DataGridView dgv)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM {tableName}", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch { }
        }

        // Заполнение выпадающих списков актуальными данными из базы
        private void UpdateOrderDropdowns()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // Загрузка клиентов (Выводим Фамилию, в значении храним ID)
                    SqlDataAdapter daClients = new SqlDataAdapter("SELECT ID_Client, LastName + ' ' + FirstName AS ClientName FROM Clients", conn);
                    DataTable dtClients = new DataTable();
                    daClients.Fill(dtClients);
                    cbOrderClient.DataSource = dtClients;
                    cbOrderClient.DisplayMember = "ClientName";
                    cbOrderClient.ValueMember = "ID_Client";

                    // Загрузка блюд (Выводим Название, в значении храним ID)
                    SqlDataAdapter daMenu = new SqlDataAdapter("SELECT ID_Dish, Name FROM Dish", conn);
                    DataTable dtMenu = new DataTable();
                    daMenu.Fill(dtMenu);
                    cbOrderDish.DataSource = dtMenu;
                    cbOrderDish.DisplayMember = "Name";
                    cbOrderDish.ValueMember = "ID_Dish";
                }
            }
            catch { }
        }

        private void BtnAddClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientFirstName.Text) || string.IsNullOrWhiteSpace(txtClientLastName.Text) || string.IsNullOrWhiteSpace(txtClientPhone.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Фамилия, Имя и Телефон!");
                return;
            }

            string query = "INSERT INTO Clients (LastName, FirstName, Phone) VALUES (@LastName, @FirstName, @Phone)";
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@LastName", txtClientLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@FirstName", txtClientFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtClientPhone.Text.Trim());
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Клиент успешно добавлен!");
                        txtClientLastName.Clear(); txtClientFirstName.Clear(); txtClientPhone.Clear();
                        FillGrid("Clients", dgvClients);
                    }
                    catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); }
                }
            }
        }

        private void BtnAddDish_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDishName.Text) || !decimal.TryParse(txtDishPrice.Text.Replace(".", ","), out decimal price))
            {
                MessageBox.Show("Введите корректное название и цену блюда!");
                return;
            }

            string query = "INSERT INTO Dish (Name, Price, StockQuantity) VALUES (@Name, @Price, 100)";
            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtDishName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", price);
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Блюдо добавлено в меню!");
                        txtDishName.Clear(); txtDishPrice.Clear();
                        FillGrid("Dish", dgvMenu);
                    }
                    catch (Exception ex) { MessageBox.Show("Ошибка сохранения: " + ex.Message); }
                }
            }
        }

        // Логика оформления заказа (Новое)
        private void BtnAddOrder_Click(object sender, EventArgs e)
        {
            if (cbOrderClient.SelectedValue == null || cbOrderDish.SelectedValue == null)
            {
                MessageBox.Show("Сначала добавьте клиентов и блюда в меню!");
                return;
            }

            // Прямой SQL запрос согласно схеме (ID_Dish, ID_Client, Quantity)
            string query = "INSERT INTO Orders (ID_Dish, ID_Client, Quantity, OrderDate) VALUES (@ID_Dish, @ID_Client, @Quantity, GETDATE())";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ID_Dish", cbOrderDish.SelectedValue);
                    cmd.Parameters.AddWithValue("@ID_Client", cbOrderClient.SelectedValue);
                    cmd.Parameters.AddWithValue("@Quantity", (int)numOrderQuantity.Value);

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Заказ успешно оформлен!");

                        // Сбрасываем количество на 1
                        numOrderQuantity.Value = 1;

                        // Обновляем таблицу заказов
                        FillGrid("Orders", dgvOrders);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при оформлении заказа: " + ex.Message);
                    }
                }
            }
        }
    }
}
