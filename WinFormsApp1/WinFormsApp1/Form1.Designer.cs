using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    partial class Form1
    {
        private TabControl tabControl;
        private TabPage tabStudent, tabCurator, tabPacket, tabAtaAna;
        // Student
        private DataGridView dataGridViewStudent;
        private TextBox txtEsimi, txtTegi, txtSynyby, txtPan, txtAddress, txtPhone, txtPacket, txtCurator;
        private Button btnLoadStudent, btnAddStudent, btnUpdateStudent, btnDeleteStudent;
        // Curator
        private DataGridView dataGridViewCurator;
        private TextBox txtCuratorEsimi, txtCuratorPan, txtCuratorMentor, txtCuratorKosymsha, txtCuratorVebinar;
        private Button btnLoadCurator, btnAddCurator, btnUpdateCurator, btnDeleteCurator;
        // Packet
        private DataGridView dataGridViewPacket;
        private TextBox txtPacketAtauy, txtPacketPlanshet, txtPacketEnglish, txtPacketPsycholog, txtPacketStipendia, txtPacketVypusknoi, txtPacketBagasy;
        private Button btnLoadPacket, btnAddPacket, btnUpdatePacket, btnDeletePacket;
        // AtaAna
        private DataGridView dataGridViewAtaAna;
        private TextBox txtAtaAnaEsimi, txtAtaAnaPhone, txtAtaAnaStudent;
        private Button btnLoadAtaAna, btnAddAtaAna, btnUpdateAtaAna, btnDeleteAtaAna;
        // Export
        private Button btnExportPdf;

        private void InitializeComponent()
        {
            this.Text = "I4U Оқу орталығы — База";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10);

            tabControl = new TabControl { Dock = DockStyle.Fill };
            tabStudent = new TabPage("Student");
            tabCurator = new TabPage("Curator");
            tabPacket = new TabPage("Packet");
            tabAtaAna = new TabPage("AtaAna");
            tabControl.Controls.AddRange(new[] { tabStudent, tabCurator, tabPacket, tabAtaAna });
            this.Controls.Add(tabControl);

            // --------- STUDENT ---------
            dataGridViewStudent = new DataGridView { Dock = DockStyle.Top, Height = 280, AutoGenerateColumns = true };
            txtEsimi = new TextBox { PlaceholderText = "Esimi", Width = 110, Margin = new Padding(5) };
            txtTegi = new TextBox { PlaceholderText = "Tegi", Width = 110, Margin = new Padding(5) };
            txtSynyby = new TextBox { PlaceholderText = "Synyby", Width = 110, Margin = new Padding(5) };
            txtPan = new TextBox { PlaceholderText = "Pan", Width = 110, Margin = new Padding(5) };
            txtAddress = new TextBox { PlaceholderText = "Address", Width = 110, Margin = new Padding(5) };
            txtPhone = new TextBox { PlaceholderText = "Phone", Width = 110, Margin = new Padding(5) };
            txtPacket = new TextBox { PlaceholderText = "IDPacket", Width = 110, Margin = new Padding(5) };
            txtCurator = new TextBox { PlaceholderText = "IDCurator", Width = 110, Margin = new Padding(5) };
            btnLoadStudent = new Button { Text = "Жүктеу", Width = 90, Margin = new Padding(5) };
            btnAddStudent = new Button { Text = "Қосу", Width = 90, Margin = new Padding(5) };
            btnUpdateStudent = new Button { Text = "Өзгерту", Width = 90, Margin = new Padding(5) };
            btnDeleteStudent = new Button { Text = "Өшіру", Width = 90, Margin = new Padding(5) };
            btnExportPdf = new Button { Text = "PDF экспорт", Width = 120, Margin = new Padding(10) };

            FlowLayoutPanel studentPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 100, BackColor = Color.WhiteSmoke };
            studentPanel.Controls.AddRange(new Control[] {
                txtEsimi, txtTegi, txtSynyby, txtPan, txtAddress, txtPhone, txtPacket, txtCurator,
                btnLoadStudent, btnAddStudent, btnUpdateStudent, btnDeleteStudent, btnExportPdf
            });
            tabStudent.Controls.Add(dataGridViewStudent);
            tabStudent.Controls.Add(studentPanel);

            // --------- CURATOR ---------
            dataGridViewCurator = new DataGridView { Dock = DockStyle.Top, Height = 250, AutoGenerateColumns = true };
            txtCuratorEsimi = new TextBox { PlaceholderText = "Esimi", Width = 110, Margin = new Padding(5) };
            txtCuratorPan = new TextBox { PlaceholderText = "Pan", Width = 110, Margin = new Padding(5) };
            txtCuratorMentor = new TextBox { PlaceholderText = "Mentor (0/1)", Width = 110, Margin = new Padding(5) };
            txtCuratorKosymsha = new TextBox { PlaceholderText = "Kosymsha (0/1)", Width = 110, Margin = new Padding(5) };
            txtCuratorVebinar = new TextBox { PlaceholderText = "Vebinar (0/1)", Width = 110, Margin = new Padding(5) };
            btnLoadCurator = new Button { Text = "Жүктеу", Width = 90, Margin = new Padding(5) };
            btnAddCurator = new Button { Text = "Қосу", Width = 90, Margin = new Padding(5) };
            btnUpdateCurator = new Button { Text = "Өзгерту", Width = 90, Margin = new Padding(5) };
            btnDeleteCurator = new Button { Text = "Өшіру", Width = 90, Margin = new Padding(5) };

            FlowLayoutPanel curatorPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 90, BackColor = Color.WhiteSmoke };
            curatorPanel.Controls.AddRange(new Control[] {
                txtCuratorEsimi, txtCuratorPan, txtCuratorMentor, txtCuratorKosymsha, txtCuratorVebinar,
                btnLoadCurator, btnAddCurator, btnUpdateCurator, btnDeleteCurator
            });
            tabCurator.Controls.Add(dataGridViewCurator);
            tabCurator.Controls.Add(curatorPanel);

            // --------- PACKET ---------
            dataGridViewPacket = new DataGridView { Dock = DockStyle.Top, Height = 220, AutoGenerateColumns = true };
            txtPacketAtauy = new TextBox { PlaceholderText = "Atauy", Width = 110, Margin = new Padding(5) };
            txtPacketPlanshet = new TextBox { PlaceholderText = "Planshet (0/1)", Width = 110, Margin = new Padding(5) };
            txtPacketEnglish = new TextBox { PlaceholderText = "English (0/1)", Width = 110, Margin = new Padding(5) };
            txtPacketPsycholog = new TextBox { PlaceholderText = "Psycholog (0/1)", Width = 110, Margin = new Padding(5) };
            txtPacketStipendia = new TextBox { PlaceholderText = "Stipendia", Width = 110, Margin = new Padding(5) };
            txtPacketVypusknoi = new TextBox { PlaceholderText = "Vypusknoi (0/1)", Width = 110, Margin = new Padding(5) };
            txtPacketBagasy = new TextBox { PlaceholderText = "Bagasy", Width = 110, Margin = new Padding(5) };
            btnLoadPacket = new Button { Text = "Жүктеу", Width = 90, Margin = new Padding(5) };
            btnAddPacket = new Button { Text = "Қосу", Width = 90, Margin = new Padding(5) };
            btnUpdatePacket = new Button { Text = "Өзгерту", Width = 90, Margin = new Padding(5) };
            btnDeletePacket = new Button { Text = "Өшіру", Width = 90, Margin = new Padding(5) };

            FlowLayoutPanel packetPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 85, BackColor = Color.WhiteSmoke };
            packetPanel.Controls.AddRange(new Control[] {
                txtPacketAtauy, txtPacketPlanshet, txtPacketEnglish, txtPacketPsycholog, txtPacketStipendia, txtPacketVypusknoi, txtPacketBagasy,
                btnLoadPacket, btnAddPacket, btnUpdatePacket, btnDeletePacket
            });
            tabPacket.Controls.Add(dataGridViewPacket);
            tabPacket.Controls.Add(packetPanel);

            // --------- ATAANA ---------
            dataGridViewAtaAna = new DataGridView { Dock = DockStyle.Top, Height = 180, AutoGenerateColumns = true };
            txtAtaAnaEsimi = new TextBox { PlaceholderText = "Esimi", Width = 110, Margin = new Padding(5) };
            txtAtaAnaPhone = new TextBox { PlaceholderText = "Telefon", Width = 110, Margin = new Padding(5) };
            txtAtaAnaStudent = new TextBox { PlaceholderText = "IDStudent", Width = 110, Margin = new Padding(5) };
            btnLoadAtaAna = new Button { Text = "Жүктеу", Width = 90, Margin = new Padding(5) };
            btnAddAtaAna = new Button { Text = "Қосу", Width = 90, Margin = new Padding(5) };
            btnUpdateAtaAna = new Button { Text = "Өзгерту", Width = 90, Margin = new Padding(5) };
            btnDeleteAtaAna = new Button { Text = "Өшіру", Width = 90, Margin = new Padding(5) };

            FlowLayoutPanel ataAnaPanel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 80, BackColor = Color.WhiteSmoke };
            ataAnaPanel.Controls.AddRange(new Control[] {
                txtAtaAnaEsimi, txtAtaAnaPhone, txtAtaAnaStudent,
                btnLoadAtaAna, btnAddAtaAna, btnUpdateAtaAna, btnDeleteAtaAna
            });
            tabAtaAna.Controls.Add(dataGridViewAtaAna);
            tabAtaAna.Controls.Add(ataAnaPanel);
        }
    }
}