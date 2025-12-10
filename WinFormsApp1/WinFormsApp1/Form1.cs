using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly AppDbContext _context = new();
        private readonly User _currentUser;
        private string lastSortedColumn = "";
        private bool sortAscending = true;
        private void CreateStudentFilterPanel()
        {
            // Фильтр панелін құру коды осында
        }

        private void CreateCuratorFilterPanel()
        {
            // Фильтр панелін құру коды осында
        }

        private void CreatePacketFilterPanel()
        {
            // Фильтр панелін құру коды осында
        }

        private void CreateAtaAnaFilterPanel()
        {
            // Фильтр панелін құру коды осында
        }


        public Form1(User currentUser)
        {
            InitializeComponent();
            _currentUser = currentUser;
            ApplyRolePermissions();

            CreateStudentFilterPanel();
            CreateCuratorFilterPanel();
            CreatePacketFilterPanel();
            CreateAtaAnaFilterPanel();

            // Сұрыптау оқиғаларын қосу
            dataGridViewStudent.ColumnHeaderMouseClick += (s, e) =>
            {
                string col = dataGridViewStudent.Columns[e.ColumnIndex].DataPropertyName;
                SortGrid(dataGridViewStudent, col, _context.Student.ToList());
            };

            dataGridViewCurator.ColumnHeaderMouseClick += (s, e) =>
            {
                string col = dataGridViewCurator.Columns[e.ColumnIndex].DataPropertyName;
                SortGrid(dataGridViewCurator, col, _context.Curator.ToList());
            };

            dataGridViewPacket.ColumnHeaderMouseClick += (s, e) =>
            {
                string col = dataGridViewPacket.Columns[e.ColumnIndex].DataPropertyName;
                SortGrid(dataGridViewPacket, col, _context.Packet.ToList());
            };

            dataGridViewAtaAna.ColumnHeaderMouseClick += (s, e) =>
            {
                string col = dataGridViewAtaAna.Columns[e.ColumnIndex].DataPropertyName;
                SortGrid(dataGridViewAtaAna, col, _context.AtaAna.ToList());
            };

            // CRUD event-тер
            btnLoadStudent.Click += btnLoadStudent_Click;
            btnAddStudent.Click += btnAddStudent_Click;
            btnUpdateStudent.Click += btnUpdateStudent_Click;
            btnDeleteStudent.Click += btnDeleteStudent_Click;

            btnLoadCurator.Click += btnLoadCurator_Click;
            btnAddCurator.Click += btnAddCurator_Click;
            btnUpdateCurator.Click += btnUpdateCurator_Click;
            btnDeleteCurator.Click += btnDeleteCurator_Click;

            btnLoadPacket.Click += btnLoadPacket_Click;
            btnAddPacket.Click += btnAddPacket_Click;
            btnUpdatePacket.Click += btnUpdatePacket_Click;
            btnDeletePacket.Click += btnDeletePacket_Click;

            btnLoadAtaAna.Click += btnLoadAtaAna_Click;
            btnAddAtaAna.Click += btnAddAtaAna_Click;
            btnUpdateAtaAna.Click += btnUpdateAtaAna_Click;
            btnDeleteAtaAna.Click += btnDeleteAtaAna_Click;

            btnExportPdf.Click += btnExportPdf_Click;
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = _currentUser.Role == UserRole.Admin;
            // CRUD батырмалар тек admin-ге ашық
            btnAddStudent.Enabled = btnUpdateStudent.Enabled = btnDeleteStudent.Enabled = isAdmin;
            btnAddCurator.Enabled = btnUpdateCurator.Enabled = btnDeleteCurator.Enabled = isAdmin;
            btnAddPacket.Enabled = btnUpdatePacket.Enabled = btnDeletePacket.Enabled = isAdmin;
            btnAddAtaAna.Enabled = btnUpdateAtaAna.Enabled = btnDeleteAtaAna.Enabled = isAdmin;
            // Жүктеу/фильтр/pdf — барлықтарға ашық
            btnLoadStudent.Enabled = btnLoadCurator.Enabled = btnLoadPacket.Enabled = btnLoadAtaAna.Enabled = true;
            btnExportPdf.Enabled = true;
        }

        // ---------- CRUD логикасы ----------
        // STUDENT
        private void LoadStudents() => dataGridViewStudent.DataSource = _context.Student.ToList();
        private void btnLoadStudent_Click(object sender, EventArgs e) => LoadStudents();
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin)
            {
                ShowForbidden(); return;
            }
            try
            {
                var s = new Student
                {
                    Esimi = txtEsimi.Text,
                    Tegi = txtTegi.Text,
                    Synyby = txtSynyby.Text,
                    Pancombinatsiyasy = txtPan.Text,
                    Mekenzhai = txtAddress.Text,
                    NomerTelefon = txtPhone.Text,
                    IDPacket = int.Parse(txtPacket.Text),
                    IDCurator = int.Parse(txtCurator.Text)
                };
                _context.Student.Add(s); _context.SaveChanges(); LoadStudents();
            }
            catch { MessageBox.Show("Деректер қате толтырылған!"); }
        }
        private void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewStudent.CurrentRow == null) return;
            if (!int.TryParse(dataGridViewStudent.CurrentRow.Cells["IDStudent"].Value?.ToString(), out int id)) return;
            var s = _context.Student.FirstOrDefault(x => x.IDStudent == id); if (s == null) return;

            s.Esimi = txtEsimi.Text;
            s.Tegi = txtTegi.Text;
            s.Synyby = txtSynyby.Text;
            s.Pancombinatsiyasy = txtPan.Text;
            s.Mekenzhai = txtAddress.Text;
            s.NomerTelefon = txtPhone.Text;
            s.IDPacket = int.Parse(txtPacket.Text);
            s.IDCurator = int.Parse(txtCurator.Text);
            _context.SaveChanges(); LoadStudents();
        }
        private void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewStudent.CurrentRow == null) return;
            int id = (int)dataGridViewStudent.CurrentRow.Cells["IDStudent"].Value;
            var s = _context.Student.FirstOrDefault(x => x.IDStudent == id); if (s == null) return;
            _context.Student.Remove(s); _context.SaveChanges(); LoadStudents();
        }

        // CURATOR
        private void LoadCurators() => dataGridViewCurator.DataSource = _context.Curator.ToList();
        private void btnLoadCurator_Click(object sender, EventArgs e) => LoadCurators();
        private void btnAddCurator_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            try
            {
                var c = new Curator
                {
                    Esimi = txtCuratorEsimi.Text,
                    Pancombinatsiyasy = txtCuratorPan.Text,
                    Mentor = txtCuratorMentor.Text == "1" || txtCuratorMentor.Text.ToLower() == "true",
                    Kosymsha = txtCuratorKosymsha.Text == "1" || txtCuratorKosymsha.Text.ToLower() == "true",
                    Vebinar = txtCuratorVebinar.Text == "1" || txtCuratorVebinar.Text.ToLower() == "true"
                };
                _context.Curator.Add(c); _context.SaveChanges(); LoadCurators();
            }
            catch { MessageBox.Show("Деректер қате толтырылған!"); }
        }
        private void btnUpdateCurator_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewCurator.CurrentRow == null) return;
            if (!int.TryParse(dataGridViewCurator.CurrentRow.Cells["IDCurator"].Value?.ToString(), out int id)) return;
            var c = _context.Curator.FirstOrDefault(x => x.IDCurator == id); if (c == null) return;

            c.Esimi = txtCuratorEsimi.Text;
            c.Pancombinatsiyasy = txtCuratorPan.Text;
            c.Mentor = txtCuratorMentor.Text == "1" || txtCuratorMentor.Text.ToLower() == "true";
            c.Kosymsha = txtCuratorKosymsha.Text == "1" || txtCuratorKosymsha.Text.ToLower() == "true";
            c.Vebinar = txtCuratorVebinar.Text == "1" || txtCuratorVebinar.Text.ToLower() == "true";
            _context.SaveChanges(); LoadCurators();
        }
        private void btnDeleteCurator_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewCurator.CurrentRow == null) return;
            int id = (int)dataGridViewCurator.CurrentRow.Cells["IDCurator"].Value;
            var c = _context.Curator.FirstOrDefault(x => x.IDCurator == id); if (c == null) return;
            _context.Curator.Remove(c); _context.SaveChanges(); LoadCurators();
        }

        // PACKET
        private void LoadPackets() => dataGridViewPacket.DataSource = _context.Packet.ToList();
        private void btnLoadPacket_Click(object sender, EventArgs e) => LoadPackets();
        private void btnAddPacket_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            try
            {
                var p = new Packet
                {
                    Atauy = txtPacketAtauy.Text,
                    Planshet = txtPacketPlanshet.Text == "1" || txtPacketPlanshet.Text.ToLower() == "true",
                    English = txtPacketEnglish.Text == "1" || txtPacketEnglish.Text.ToLower() == "true",
                    Psycholog = txtPacketPsycholog.Text == "1" || txtPacketPsycholog.Text.ToLower() == "true",
                    Stipendia = decimal.TryParse(txtPacketStipendia.Text, out var s) ? s : (decimal?)null,
                    Vypusknoi = txtPacketVypusknoi.Text == "1" || txtPacketVypusknoi.Text.ToLower() == "true",
                    Bagasy = decimal.TryParse(txtPacketBagasy.Text, out var b) ? b : 0
                };
                _context.Packet.Add(p); _context.SaveChanges(); LoadPackets();
            }
            catch { MessageBox.Show("Деректер қате толтырылған!"); }
        }
        private void btnUpdatePacket_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewPacket.CurrentRow == null) return;
            if (!int.TryParse(dataGridViewPacket.CurrentRow.Cells["IDPacket"].Value?.ToString(), out int id)) return;
            var p = _context.Packet.FirstOrDefault(x => x.IDPacket == id); if (p == null) return;

            p.Atauy = txtPacketAtauy.Text;
            p.Planshet = txtPacketPlanshet.Text == "1" || txtPacketPlanshet.Text.ToLower() == "true";
            p.English = txtPacketEnglish.Text == "1" || txtPacketEnglish.Text.ToLower() == "true";
            p.Psycholog = txtPacketPsycholog.Text == "1" || txtPacketPsycholog.Text.ToLower() == "true";
            p.Stipendia = decimal.TryParse(txtPacketStipendia.Text, out var s) ? s : (decimal?)null;
            p.Vypusknoi = txtPacketVypusknoi.Text == "1" || txtPacketVypusknoi.Text.ToLower() == "true";
            p.Bagasy = decimal.TryParse(txtPacketBagasy.Text, out var b) ? b : 0;
            _context.SaveChanges(); LoadPackets();
        }
        private void btnDeletePacket_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewPacket.CurrentRow == null) return;
            int id = (int)dataGridViewPacket.CurrentRow.Cells["IDPacket"].Value;
            var p = _context.Packet.FirstOrDefault(x => x.IDPacket == id); if (p == null) return;
            _context.Packet.Remove(p); _context.SaveChanges(); LoadPackets();
        }

        // ATAANA
        private void LoadAtaAna() => dataGridViewAtaAna.DataSource = _context.AtaAna.ToList();
        private void btnLoadAtaAna_Click(object sender, EventArgs e) => LoadAtaAna();
        private void btnAddAtaAna_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            try
            {
                var a = new AtaAna
                {
                    Esimi = txtAtaAnaEsimi.Text,
                    TelefonNomer = txtAtaAnaPhone.Text,
                    IDStudent = int.Parse(txtAtaAnaStudent.Text)
                };
                _context.AtaAna.Add(a); _context.SaveChanges(); LoadAtaAna();
            }
            catch { MessageBox.Show("Деректер қате толтырылған!"); }
        }
        private void btnUpdateAtaAna_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewAtaAna.CurrentRow == null) return;
            if (!int.TryParse(dataGridViewAtaAna.CurrentRow.Cells["IDAtaAna"].Value?.ToString(), out int id)) return;
            var a = _context.AtaAna.FirstOrDefault(x => x.IDAtaAna == id); if (a == null) return;

            a.Esimi = txtAtaAnaEsimi.Text;
            a.TelefonNomer = txtAtaAnaPhone.Text;
            a.IDStudent = int.Parse(txtAtaAnaStudent.Text);
            _context.SaveChanges(); LoadAtaAna();
        }
        private void btnDeleteAtaAna_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != UserRole.Admin) { ShowForbidden(); return; }
            if (dataGridViewAtaAna.CurrentRow == null) return;
            int id = (int)dataGridViewAtaAna.CurrentRow.Cells["IDAtaAna"].Value;
            var a = _context.AtaAna.FirstOrDefault(x => x.IDAtaAna == id); if (a == null) return;
            _context.AtaAna.Remove(a); _context.SaveChanges(); LoadAtaAna();
        }

        // --------- ФИЛЬТР/СОРТ ---------
        private void SortGrid<T>(DataGridView grid, string columnName, System.Collections.Generic.IEnumerable<T> source)
        {
            if (lastSortedColumn == columnName) sortAscending = !sortAscending;
            else sortAscending = true;
            lastSortedColumn = columnName;

            var sorted = sortAscending
                ? source.OrderBy(x => x!.GetType().GetProperty(columnName)?.GetValue(x, null)).ToList()
                : source.OrderByDescending(x => x!.GetType().GetProperty(columnName)?.GetValue(x, null)).ToList();

            grid.DataSource = sorted;
            grid.Columns[columnName].HeaderText = sortAscending ? columnName + " ▲" : columnName + " ▼";
        }
        // Фильтр панельдері осында

        private void ShowForbidden()
        {
            MessageBox.Show("Бұл әрекет тек Admin үшін рұқсат!", "Шектеу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // PDF экспорт (намыс үшін: аутсорс файл, мысал коды)
        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            MessageBox.Show("PDF экспорт функциясын осында қосыңыз!");
            // Pdf генерация коды керек болса, бөлек түсіндіріп берем
        }
    }
}