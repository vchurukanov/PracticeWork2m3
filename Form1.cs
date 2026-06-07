using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PracticeWork2
{
    public partial class Form1 : Form
    {
        private TabControl tabControl;

        private NumericUpDown nudHamburger;
        private NumericUpDown nudCheeseburger;
        private NumericUpDown nudChickenBurger;

        private NumericUpDown nudTea;
        private NumericUpDown nudCoffee;
        private NumericUpDown nudFanta;

        private TextBox txtHamburgerPrice;
        private TextBox txtCheeseburgerPrice;
        private TextBox txtChickenBurgerPrice;

        private TextBox txtTeaPrice;
        private TextBox txtCoffeePrice;
        private TextBox txtFantaPrice;

        private TextBox txtResult;

        private Button btnOrder;
        private Button btnCancel;
        private Button btnExit;

        private const decimal HamburgerPrice = 70;
        private const decimal CheeseburgerPrice = 85;
        private const decimal ChickenBurgerPrice = 95;

        private const decimal TeaPrice = 30;
        private const decimal CoffeePrice = 45;
        private const decimal FantaPrice = 40;

        public Form1()
        {
            InitializeComponent();
            BuildInterface();
        }

        private void BuildInterface()
        {
            this.Text = "PracticeWork2 — Замовлення в McDonald’s";
            this.Size = new Size(720, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Controls.Clear();

            Label lblTitle = new Label
            {
                Text = "Практичне заняття №2. Використання контейнерів",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(lblTitle);

            CreateTabs();
            CreateButtonsPanel();
            CreateResultBlock();
        }

        private void CreateTabs()
        {
            tabControl = new TabControl
            {
                Location = new Point(20, 60),
                Size = new Size(660, 300)
            };

            TabPage tabFood = new TabPage("Бутерброди");
            TabPage tabDrinks = new TabPage("Напої");

            tabControl.TabPages.Add(tabFood);
            tabControl.TabPages.Add(tabDrinks);

            Controls.Add(tabControl);

            CreateFoodTab(tabFood);
            CreateDrinksTab(tabDrinks);
        }

        private void CreateFoodTab(TabPage tabFood)
        {
            Label lblNameHeader = new Label
            {
                Text = "Тип бутерброда",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 25),
                AutoSize = true
            };
            tabFood.Controls.Add(lblNameHeader);

            Label lblCountHeader = new Label
            {
                Text = "Кількість",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(230, 25),
                AutoSize = true
            };
            tabFood.Controls.Add(lblCountHeader);

            Label lblPriceHeader = new Label
            {
                Text = "Вартість одного",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(360, 25),
                AutoSize = true
            };
            tabFood.Controls.Add(lblPriceHeader);

            CreateProductRow(tabFood, "Гамбургер", 65, HamburgerPrice, out nudHamburger, out txtHamburgerPrice);
            CreateProductRow(tabFood, "Чизбургер", 105, CheeseburgerPrice, out nudCheeseburger, out txtCheeseburgerPrice);
            CreateProductRow(tabFood, "Чікенбургер", 145, ChickenBurgerPrice, out nudChickenBurger, out txtChickenBurgerPrice);

            PictureBox pictureBox = new PictureBox
            {
                Location = new Point(500, 55),
                Size = new Size(130, 130),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = LoadBurgerImage()
            };
            tabFood.Controls.Add(pictureBox);

        }

        private void CreateDrinksTab(TabPage tabDrinks)
        {
            Label lblNameHeader = new Label
            {
                Text = "Напій",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 25),
                AutoSize = true
            };
            tabDrinks.Controls.Add(lblNameHeader);

            Label lblCountHeader = new Label
            {
                Text = "Кількість",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(230, 25),
                AutoSize = true
            };
            tabDrinks.Controls.Add(lblCountHeader);

            Label lblPriceHeader = new Label
            {
                Text = "Вартість одного",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(360, 25),
                AutoSize = true
            };
            tabDrinks.Controls.Add(lblPriceHeader);

            CreateProductRow(tabDrinks, "Чай", 65, TeaPrice, out nudTea, out txtTeaPrice);
            CreateProductRow(tabDrinks, "Кава", 105, CoffeePrice, out nudCoffee, out txtCoffeePrice);
            CreateProductRow(tabDrinks, "Фанта", 145, FantaPrice, out nudFanta, out txtFantaPrice);

            PictureBox pictureBoxDrink = new PictureBox
            {
                Location = new Point(500, 55),
                Size = new Size(130, 130),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Image = LoadDrinkImage()
            };

            tabDrinks.Controls.Add(pictureBoxDrink);
        }

        private void CreateProductRow(
            Control parent,
            string productName,
            int y,
            decimal price,
            out NumericUpDown numericUpDown,
            out TextBox priceTextBox)
        {
            Label label = new Label
            {
                Text = productName,
                Location = new Point(20, y + 3),
                AutoSize = true
            };
            parent.Controls.Add(label);

            numericUpDown = new NumericUpDown
            {
                Location = new Point(230, y),
                Width = 80,
                Minimum = 0,
                Maximum = 100,
                Value = 0
            };
            parent.Controls.Add(numericUpDown);

            priceTextBox = new TextBox
            {
                Location = new Point(360, y),
                Width = 100,
                Text = price.ToString("0.00"),
                ReadOnly = true
            };
            parent.Controls.Add(priceTextBox);

            Label lblCurrency = new Label
            {
                Text = "грн",
                Location = new Point(470, y + 3),
                AutoSize = true
            };
            parent.Controls.Add(lblCurrency);
        }

        private void CreateButtonsPanel()
        {
            FlowLayoutPanel flowPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 380),
                Size = new Size(660, 55),
                FlowDirection = FlowDirection.LeftToRight,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            btnOrder = new Button
            {
                Text = "Замовити",
                Width = 120,
                Height = 30
            };
            btnOrder.Click += BtnOrder_Click;

            btnCancel = new Button
            {
                Text = "Відмінити",
                Width = 120,
                Height = 30
            };
            btnCancel.Click += BtnCancel_Click;

            btnExit = new Button
            {
                Text = "Вихід",
                Width = 120,
                Height = 30
            };
            btnExit.Click += BtnExit_Click;

            flowPanel.Controls.Add(btnOrder);
            flowPanel.Controls.Add(btnCancel);
            flowPanel.Controls.Add(btnExit);

            Controls.Add(flowPanel);
        }

        private void CreateResultBlock()
        {
            Label lblResult = new Label
            {
                Text = "Результат замовлення:",
                Location = new Point(20, 450),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            Controls.Add(lblResult);

            txtResult = new TextBox
            {
                Location = new Point(20, 475),
                Size = new Size(660, 45),
                ReadOnly = true,
                Multiline = true
            };
            Controls.Add(txtResult);
        }

        private void BtnOrder_Click(object sender, EventArgs e)
        {
            decimal total = 0;

            total += nudHamburger.Value * HamburgerPrice;
            total += nudCheeseburger.Value * CheeseburgerPrice;
            total += nudChickenBurger.Value * ChickenBurgerPrice;

            total += nudTea.Value * TeaPrice;
            total += nudCoffee.Value * CoffeePrice;
            total += nudFanta.Value * FantaPrice;

            if (total == 0)
            {
                MessageBox.Show(
                    "Ви не обрали жодного товару.",
                    "Замовлення",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtResult.Text = "";
                return;
            }

            txtResult.Text = $"Загальна вартість замовлення: {total:0.00} грн.";

            MessageBox.Show(
                $"Ваше замовлення прийнято.\nСума до сплати: {total:0.00} грн.",
                "Замовлення",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            nudHamburger.Value = 0;
            nudCheeseburger.Value = 0;
            nudChickenBurger.Value = 0;

            nudTea.Value = 0;
            nudCoffee.Value = 0;
            nudFanta.Value = 0;

            txtResult.Text = "";

            MessageBox.Show(
                "Замовлення очищено.",
                "Відмінити",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private Image LoadBurgerImage()
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                "Images",
                "burger.png"
            );

            if (File.Exists(imagePath))
            {
                return Image.FromFile(imagePath);
            }

            MessageBox.Show(
                "Файл зображення Images/burger.png не знайдено.\n" +
                "Буде використано стандартне намальоване зображення.",
                "Зображення не знайдено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return CreateDefaultBurgerImage();
        }
        private Image LoadDrinkImage()
        {
            string imagePath = Path.Combine(
                Application.StartupPath,
                "Images",
                "drink.png"
            );

            if (File.Exists(imagePath))
            {
                return Image.FromFile(imagePath);
            }

            MessageBox.Show(
                "Файл зображення Images/drink.png не знайдено.\n" +
                "Буде використано стандартне намальоване зображення.",
                "Зображення не знайдено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return CreateDefaultDrinkImage();
        }
        private Bitmap CreateDefaultDrinkImage()
        {
            Bitmap bitmap = new Bitmap(130, 130);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);

                using (SolidBrush drinkBrush = new SolidBrush(Color.Orange))
                using (SolidBrush iceBrush = new SolidBrush(Color.LightBlue))
                using (SolidBrush strawBrush = new SolidBrush(Color.LightGray))
                using (Pen pen = new Pen(Color.Black, 2))
                {
                    graphics.DrawRectangle(pen, 35, 25, 60, 85);

                    graphics.FillRectangle(drinkBrush, 36, 50, 58, 58);

                    graphics.FillEllipse(iceBrush, 45, 38, 12, 12);
                    graphics.FillEllipse(iceBrush, 60, 34, 12, 12);
                    graphics.FillEllipse(iceBrush, 73, 40, 12, 12);

                    graphics.DrawLine(new Pen(strawBrush, 4), 78, 15, 95, 65);
                    graphics.DrawLine(pen, 78, 15, 95, 65);
                }
            }

            return bitmap;
        }
        private Bitmap CreateDefaultBurgerImage()
        {
            Bitmap bitmap = new Bitmap(130, 130);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);

                using (SolidBrush bunBrush = new SolidBrush(Color.SandyBrown))
                using (SolidBrush meatBrush = new SolidBrush(Color.SaddleBrown))
                using (SolidBrush cheeseBrush = new SolidBrush(Color.Gold))
                using (SolidBrush saladBrush = new SolidBrush(Color.ForestGreen))
                using (SolidBrush tomatoBrush = new SolidBrush(Color.Red))
                using (Pen pen = new Pen(Color.Black, 2))
                {
                    graphics.FillEllipse(bunBrush, 20, 15, 90, 35);
                    graphics.DrawEllipse(pen, 20, 15, 90, 35);

                    graphics.FillRectangle(saladBrush, 22, 50, 86, 10);
                    graphics.DrawRectangle(pen, 22, 50, 86, 10);

                    graphics.FillRectangle(tomatoBrush, 25, 60, 80, 10);
                    graphics.DrawRectangle(pen, 25, 60, 80, 10);

                    graphics.FillRectangle(cheeseBrush, 25, 70, 80, 12);
                    graphics.DrawRectangle(pen, 25, 70, 80, 12);

                    graphics.FillRectangle(meatBrush, 20, 82, 90, 17);
                    graphics.DrawRectangle(pen, 20, 82, 90, 17);

                    graphics.FillEllipse(bunBrush, 20, 95, 90, 25);
                    graphics.DrawEllipse(pen, 20, 95, 90, 25);
                }
            }

            return bitmap;
        }
    }
}