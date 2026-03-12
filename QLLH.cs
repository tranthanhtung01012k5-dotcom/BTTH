using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baithwin
{
    public partial class QLLH : Form
    {
        public QLLH()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void LoadData()
        {
            using (DatabaseDataContext db = new DatabaseDataContext())
            {
                var data = db.lophps.Select(sv => new
                {
                    sv.ma_lop,
                    sv.ho_ten_lop,
                    sv.so_sv,
                    sv.khoa
                }).ToList();

                dataGridView1.DataSource = data;
                dataGridView1.Columns[0].HeaderText = "Mã Lớp Học";
                dataGridView1.Columns[1].HeaderText = "Tên Lớp";
                dataGridView1.Columns[2].HeaderText = "Số Sinh Viên";
                dataGridView1.Columns[3].HeaderText = "Khoa";
                dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMa.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtHoTen.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtLop.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtDiem.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void QLLH_Load(object sender, EventArgs e)
        {
            LoadData();
            dataGridView1 .CellClick += dataGridView1_CellClick;    
        }

        private void btn_qllh_Click(object sender, EventArgs e)
        {
            QLSV sv = new QLSV();
            sv.Show();
            this.Close();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }
    }
}
