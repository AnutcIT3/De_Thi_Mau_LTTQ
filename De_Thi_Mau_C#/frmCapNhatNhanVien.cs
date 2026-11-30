using De_Thi_Mau_C_.Classes;
using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
        private string tenAnh = "";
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
            tenAnh = dgvNhanVien.CurrentRow.Cells[6].Value.ToString();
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

        private void btnAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlgopen =  new OpenFileDialog();
            dlgopen.Filter = "Bitmap(*.bmp)|*.bmp|JPEG(*.jpg)|*.jpg|PNG(*.png)|*.png|All files(*.*)|*.*";
            dlgopen.InitialDirectory = Application.StartupPath + @"\Images\";
            dlgopen.Title = "Chọn ảnh nhân viên";

            if(dlgopen.ShowDialog() == DialogResult.OK)
            {
                picAnh.Image = Image.FromFile(dlgopen.FileName);
                tenAnh = Path.GetFileName(dlgopen.FileName);

                string destPath = Application.StartupPath + @"\Images\" + tenAnh;
                if (!File.Exists(destPath)){
                    File.Copy(dlgopen.FileName, destPath );
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                MessageBox.Show("Bạn phải nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;
            }
            if (!rdoNam.Checked && !rdoNu.Checked)
            {
                MessageBox.Show("Bạn phải chọn Giới tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSoDT.Text))
            {
                MessageBox.Show("Bạn phải nhập số điện thoại","Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                txtSoDT.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMucLuong.Text))
            {
                MessageBox.Show("Bạn phải nhập Mức lương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMucLuong.Focus();
                return;
            }
            if (!double.TryParse(txtMucLuong.Text.Trim(), out double mucLuong))
            {
                MessageBox.Show("Mức lương phải là giá trị số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMucLuong.Focus();
                return;
            }
            string maNV = txtMaNV.Text.Trim();
            DataTable dtCheck = dp.DocBang(
                "SELECT MaNV FROM tblNhanVien WHERE MaNV = @MaNV",
                new SqlParameter("@MaNV", maNV)
            );

            if (dtCheck.Rows.Count > 0)
            {
                MessageBox.Show("Mã nhân viên này đã tồn tại! Vui lòng nhập mã khác.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaNV.Focus();
                txtMaNV.SelectAll();
                return;
            }

            // Thêm mới vào CSDL bằng CapNhat + SqlParameter
            string gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            string sqlInsert = @"INSERT INTO tblNhanVien (MaNV, TenNV, SoDT, GioiTinh, PhongBan, MucLuong, Anh, MatKhau) 
                                 VALUES (@MaNV, @TenNV, @SoDT, @GioiTinh, @PhongBan, @MucLuong, @Anh, @MatKhau)";

            dp.CapNhat(sqlInsert,
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@TenNV", txtTenNV.Text.Trim()),
                new SqlParameter("@SoDT", txtSoDT.Text.Trim()),
                new SqlParameter("@GioiTinh", gioiTinh),
                new SqlParameter("@PhongBan", cboPhongBan.Text),
                new SqlParameter("@MucLuong", mucLuong),
                new SqlParameter("@Anh", tenAnh),
                new SqlParameter("@MatKhau", maNV) // Mật khẩu mặc định là Mã NV
            );

            LoadDataGridView();
            ResetControls();
            MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ResetControls()
        {
            txtMaNV.Clear();
            txtMaNV.Enabled = true;
            txtTenNV.Clear();
            txtSoDT.Clear();
            rdoNam.Checked = false;
            rdoNu.Checked = false;
            cboPhongBan.SelectedIndex = -1;
            txtMucLuong.Clear();
            picAnh.Image = null;
            tenAnh = "";

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
