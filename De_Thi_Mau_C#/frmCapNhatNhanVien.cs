using De_Thi_Mau_C_.Classes;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace De_Thi_Mau_C_
{
    public partial class frmCapNhatNhanVien : Form
    {
        private readonly DataProcesser dp = new DataProcesser();
        private readonly Function fn = new Function();
        public frmCapNhatNhanVien()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Bạn có muốn thoát không ?", "Xác nhận thoát",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void frmCapNhatNhanVien_Load(object sender, EventArgs e)
        {
            fn.FillCombox(cboPhongBan, dp.DocBang("SELECT PhongBan FROM tblNhanVien"), "MaNV", "PhongBan");
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            LoadDataGridView();
        }

        private void LoadDataGridView()
        {
            dgvNhanVien.DataSource = dp.DocBang("SELECT * FROM tblNhanVien");

            dgvNhanVien.Columns[0].HeaderText = "Mã NV";
            dgvNhanVien.Columns[1].HeaderText = "Tên NV";
            dgvNhanVien.Columns[2].HeaderText = "Số ĐT";
            dgvNhanVien.Columns[3].HeaderText = "Giới tính";
            dgvNhanVien.Columns[4].HeaderText = "Phòng ban";
            dgvNhanVien.Columns[5].HeaderText = "Mức lương";
            dgvNhanVien.Columns[6].HeaderText = "Ảnh";

            dgvNhanVien.Columns[0].Width = 150;
            dgvNhanVien.Columns[1].Width = 250;
            dgvNhanVien.Columns[2].Width = 150;
            dgvNhanVien.Columns[3].Width = 150;
            dgvNhanVien.Columns[4].Width = 150;
            dgvNhanVien.Columns[5].Width = 150;
            dgvNhanVien.Columns[6].Width = 150;
            dgvNhanVien.BackgroundColor = Color.LightBlue;
            

        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNhanVien.CurrentRow == null) return;

            //hiển thị thông tin
            txtMaNV.Text = dgvNhanVien.CurrentRow.Cells[0].Value.ToString();
            txtTenNV.Text = dgvNhanVien.CurrentRow.Cells[1].Value.ToString();
            txtSoDT.Text = dgvNhanVien.CurrentRow.Cells[2].Value.ToString();
            string GioiTinh = dgvNhanVien.CurrentRow.Cells[3].Value.ToString();
            if(GioiTinh == "Nam")
            {
                rdoNam.Checked = true;
            }
            else rdoNu.Checked = true;
            cboPhongBan.Text = dgvNhanVien.CurrentRow.Cells[4].Value.ToString();
            txtMucLuong.Text = dgvNhanVien.CurrentRow.Cells[5].Value.ToString();
            string tenAnh = dgvNhanVien.CurrentRow.Cells[6].Value.ToString();
            string pathAnh = Application.StartupPath + @"\Images\" + tenAnh;
            if(!string.IsNullOrEmpty(tenAnh) && File.Exists(pathAnh))
            {
                picAnh.Image = Image.FromFile(pathAnh);
            }
            else picAnh.Image = null;

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnThem.Enabled = false;
        }
    }
}
