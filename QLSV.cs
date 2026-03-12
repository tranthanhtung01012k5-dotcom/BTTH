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
    public partial class QLSV : Form
    {
        public QLSV()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void QLSV_Load(object sender, EventArgs e)
        {
            LoadData();
            dataGridView1.CellClick += dataGridView1_CellClick;


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
             
        }

        private void txtMa_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void LoadData()
        {
            using (DatabaseDataContext db = new DatabaseDataContext())
            {
                var data = db.sinhviens.Select(sv => new
                {
                    sv.ma_sv,
                    sv.ho_ten_sv,
                    sv.id_lop_hp,
                    sv.diem_hp
                }).ToList();

                dataGridView1.DataSource = data;
                dataGridView1.Columns[0].HeaderText = "Mã Sinh Viên";
                dataGridView1.Columns[1].HeaderText = "Họ và Tên";
                dataGridView1.Columns[2].HeaderText = "Lớp Học Phần";
                dataGridView1.Columns[3].HeaderText = "Điểm Học Phần";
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

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btn_qllh_Click(object sender, EventArgs e)
        {
            QLLH qllhForm = new QLLH();
            qllhForm.Show();
            this.Close();
        }
    }
}
