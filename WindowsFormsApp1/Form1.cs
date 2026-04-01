using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'sqlVideoDataSet.Table2' table. You can move, or remove it, as needed.
            this.table2TableAdapter3.Fill(this.sqlVideoDataSet.Table2);
 



        }
    }
}

/*
 windows form aplication olarak açıldı toolboxtan datagridview getirildi sağ üst kulakçığından choose data source ile sekmek kutucuğundan add project data soruce seçildi databse next dataset next new connexction diyerek server name . girildi yada sql name ismi ne ise altta trust server certificate seçili hale select or enter a databse name altındaki kutucukta data base seçip ok dedik bi geri ekrana atıcaktır üstte o databse gemesi gerekir alttak kutucu işaretle (show the connection...) bağlantısı çıkcıaktır kontrol et next de tablonu seç finish bu hazır eklemek genelde böyle eklemicez

 Not: Bağlantı adresi başka yerdende getirtilebilir üstte project -> add new data source -> gerisi aynen devam eder
 */
