using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using WindowsFormsApp2;
using WindowsFormsApp2.ModelEF;
using System.Runtime;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private string Pic_Name;
        private List<Table_Motorbike> vstable_Motorbike = Form1.DB.Table_Motorbike.ToList();
        private void Form2_Load(object sender, EventArgs e)
        {
            List<string> dictBrand=new List<string>();
            foreach (Table_Motorbike TB in vstable_Motorbike)
                dictBrand.Add(TB.Brand);
            dictBrand=dictBrand.Distinct().ToList();
            comboBoxBrand.DataSource=dictBrand;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(comboBoxBrand.Text) || String.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Заполние все поля Модель и Марка!");
                return;
            }
            try
            {
                Convert.ToInt32(textBox3.Text);
                Convert.ToInt32(textBox2.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В полях Л/С и Пробег, могут быть только целочисленные данные");
                return;
            }
            try
            {
                Convert.ToSingle(textBox4.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле Цена, могут быть только числа с плавающей точкой");
                return;
            }
            if (!File.Exists(Pic_Name))
            {
                MessageBox.Show("Невозможно найти файл!");
                return;
            }
            File.Copy(Pic_Name,$@"Pictures\{FLplus1()}{Path.GetExtension(Pic_Name)}");

            Table_Motorbike NMotorbike = new Table_Motorbike();

            NMotorbike.ID = FLplus1();
            NMotorbike.Brand=comboBoxBrand.Text;
            NMotorbike.Model = textBox1.Text;
            NMotorbike.Price =Convert.ToSingle( textBox4.Text);
            NMotorbike.Horsepower =Convert.ToInt32( textBox2.Text);
            NMotorbike.Mileage =Convert.ToInt32( textBox3.Text);
            NMotorbike.Picture =$@"{FLplus1()}{Path.GetExtension(Pic_Name)}";

            try
            {
                Form1.DB.Table_Motorbike.Add(NMotorbike);
                Form1.DB.SaveChanges();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            MessageBox.Show("Данные успешно добавленны!");
            Form1 form = new Form1();
            form.Visible = true;
            this.Close();
            foreach (TextBox textBox in this.Controls.OfType<TextBox>())
                textBox.Text = null;
            comboBoxBrand.SelectedIndex = 0;
            pictureBox1.Image = null;
            Pic_Name = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Visible = true;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображений (*.bmp, *.jpg, *.png)|*.bmp, *.jpg, *.png";
            DialogResult result = openFileDialog.ShowDialog();
            if (DialogResult.OK == result)
            {
                Pic_Name = openFileDialog.FileName;
                pictureBox1.Image=Image.FromFile(openFileDialog.FileName);
            }
        }
        private int FLplus1()
        {
            int max = 0;
            foreach(Table_Motorbike TB in vstable_Motorbike)
                if (max<TB.ID) max= TB.ID;
            return ++max;
        }
        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar)&& e.KeyChar !=8 && e.KeyChar !=',')
                e.Handled = true;
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != 46)
                e.Handled = true;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
