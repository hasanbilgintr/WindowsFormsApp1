using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

     
        SqlConnection baglanti = new SqlConnection(Constants.Constants.connection);

        //listele butonu
        private void button1_Click(object sender, EventArgs e)
        {
            listele();

        }

        //ekle butonu
        private void button4_Click(object sender, EventArgs e)
        {
            ekle();
            temizle();
            listele();
        }

        //sil butonu
        private void button2_Click(object sender, EventArgs e)
        {
            sil();
            temizle();
            listele();
        }

        public void listele()
        {
            SqlDataAdapter da = new SqlDataAdapter("Select * from Table2 order by no", baglanti);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];


            baglanti.Open();
            SqlCommand komut1 = new SqlCommand("Select avg(yas) from Table2 ", baglanti);
            SqlDataReader oku = komut1.ExecuteReader();
            //diziyi okutuyoruz
            while (oku.Read())
            {
                yasLabel.Text = oku[0].ToString();
            }
            baglanti.Close();
        }

        public void ekle()
        {
            baglanti.Open();
            SqlCommand kayitEkle = new SqlCommand("insert into Table2  (no,name,surname,yas) values (@p1,@p2,@p3,@p4)", baglanti);
            kayitEkle.Parameters.AddWithValue("@p1", textBox1.Text);
            kayitEkle.Parameters.AddWithValue("@p2", textBox2.Text);
            kayitEkle.Parameters.AddWithValue("@p3", textBox3.Text);
            kayitEkle.Parameters.AddWithValue("@p4", textBox4.Text);
            kayitEkle.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Ekleme Başarılı");
        }

        public void sil()
        {
            baglanti.Open();
            SqlCommand kayitSil = new SqlCommand("Delete From Table2  where no=@no ", baglanti);
            kayitSil.Parameters.AddWithValue("@no", textBox1.Text);
            kayitSil.ExecuteNonQuery();
            baglanti.Close();
            MessageBox.Show("Silme Başarılı");
        }

        //temizle butonu
        private void button5_Click(object sender, EventArgs e)
        {
            temizle();
        }

        public void temizle()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }

        //hücreye tıklandığı an demketir.
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilenHucre = dataGridView1.SelectedCells[0].RowIndex;

            string no = dataGridView1.Rows[secilenHucre].Cells[0].Value.ToString();
            string ad = dataGridView1.Rows[secilenHucre].Cells[1].Value.ToString();
            string soyad = dataGridView1.Rows[secilenHucre].Cells[2].Value.ToString();
            //string yas = dataGridView1.Rows[secilenHucre].Cells[3].Value.ToString();//yada
            string yas = dataGridView1.CurrentRow.Cells["yas"].Value.ToString();

            textBox1.Text = no;
            textBox2.Text = ad;
            textBox3.Text = soyad;
            textBox4.Text = yas;
        }

        //güncelle
        private void button3_Click(object sender, EventArgs e)
        {
            guncelle();
            temizle();
            listele();
        }

        public void guncelle()
        {
            baglanti.Open();
            SqlCommand guncelle = new SqlCommand("update Table2 set name = @p2, surname = @p3 , yas = @p4 where no =@p1 ", baglanti);
            guncelle.Parameters.AddWithValue("@p1", textBox1.Text);
            guncelle.Parameters.AddWithValue("@p2", textBox2.Text);
            guncelle.Parameters.AddWithValue("@p3", textBox3.Text);
            guncelle.Parameters.AddWithValue("@p4", textBox4.Text);
            guncelle.ExecuteNonQuery();
            baglanti.Close();
            //MessageBox.Show("Güncelleme Başarılı");
            MessageBox.Show(" Güncelleme Başarılı", "Güncelleme Talebi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

            SqlDataAdapter da = new SqlDataAdapter("Select * from Table2 where name like '%" + textBox5.Text + "%' order by no", baglanti);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}


/*
 Ana klasöre add form(Windows Form) diyerek ve Form(Windows form) sçeilerek  form2.cs açıldı

 */