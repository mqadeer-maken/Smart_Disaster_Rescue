
using System;
using System.Drawing;
using System.Windows.Forms;

namespace DisasterRescueGUI
{
    public partial class Form1 : Form
    {
        Color navy = Color.FromArgb(20, 32, 52);
        Color blue = Color.FromArgb(45, 105, 190);
        Color background = Color.FromArgb(244, 247, 251);

        public Form1()
        {
            InitializeComponent();
            BuildDashboard();
        }

        // MAIN DASHBOARD
        void BuildDashboard()
        {
            Controls.Clear();

            Text = "Smart Disaster Rescue System";
            Size = new Size(1250, 800);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;

            // MAIN CONTENT PANEL
            Panel main = new Panel();
            main.Dock = DockStyle.Fill;
            main.BackColor = background;
            Controls.Add(main);

            // SIDEBAR
            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 235;
            sidebar.BackColor = navy;
            Controls.Add(sidebar);

            Label brand = new Label();
            brand.Text = "RESCUE\nMANAGEMENT";
            brand.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            brand.ForeColor = Color.White;
            brand.Location = new Point(25, 30);
            brand.Size = new Size(195, 75);
            sidebar.Controls.Add(brand);

            string[] menu =
            {
                "Dashboard",
                "Victim Management",
                "Rescue Teams",
                "Emergency Queue",
                "Rescue Operations",
                "Route Finder (BFS)",
                "Operation History",
                "Statistics"
            };

            int y = 145;

            foreach (string item in menu)
            {
                Button b = new Button();

                b.Text = item;
                b.Location = new Point(15, y);
                b.Size = new Size(205, 45);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.ForeColor = Color.White;
                b.BackColor = item == "Dashboard" ? blue : navy;
                b.Font = new Font("Segoe UI", 10);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(15, 0, 0, 0);
                b.Cursor = Cursors.Hand;

                b.Click += (s, e) =>
                {
                    if (item == "Victim Management")
                    {
                        OpenVictimManagement();
                    }
                    else if (item == "Dashboard")
                    {
                        MessageBox.Show("You are already on Dashboard.");
                    }
                    else
                    {
                        MessageBox.Show(item + " screen will be added next.");
                    }
                };

                sidebar.Controls.Add(b);
                y += 52;
            }

            // DASHBOARD HEADING
            Label heading = new Label();
            heading.Text = "Dashboard Overview";
            heading.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 25);
            heading.Size = new Size(500, 45);
            main.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Monitor rescue activities and emergency response";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(32, 75);
            subtitle.Size = new Size(500, 30);
            main.Controls.Add(subtitle);

            // DASHBOARD CARDS
            AddCard(main, "TOTAL VICTIMS", "00",
                "Registered victims", 30, 135);

            AddCard(main, "PENDING CASES", "00",
                "Awaiting rescue", 260, 135);

            AddCard(main, "RESCUE TEAMS", "00",
                "Available teams", 490, 135);

            // QUICK ACTIONS
            Label quick = new Label();
            quick.Text = "QUICK ACTIONS";
            quick.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            quick.ForeColor = navy;
            quick.Location = new Point(30, 340);
            quick.Size = new Size(300, 35);
            main.Controls.Add(quick);

            AddAction(main, "Register New Victim", 30, 395);
            AddAction(main, "Register Rescue Team", 260, 395);
            AddAction(main, "Find Rescue Route", 490, 395);

            // RECENT ACTIVITY
            Label activity = new Label();
            activity.Text = "RECENT ACTIVITY";
            activity.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            activity.ForeColor = navy;
            activity.Location = new Point(30, 510);
            activity.Size = new Size(300, 35);
            main.Controls.Add(activity);

            Panel activityPanel = new Panel();
            activityPanel.Location = new Point(30, 555);
            activityPanel.Size = new Size(690, 120);
            activityPanel.BackColor = Color.White;
            main.Controls.Add(activityPanel);

            Label info = new Label();
            info.Text = "No recent operations available.";
            info.Font = new Font("Segoe UI", 11);
            info.ForeColor = Color.Gray;
            info.Location = new Point(25, 35);
            info.AutoSize = true;
            activityPanel.Controls.Add(info);
        }

        // DASHBOARD CARD
        void AddCard(Control parent, string title, string value,
                     string detail, int x, int y)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(210, 155);
            card.BackColor = Color.White;
            parent.Controls.Add(card);

            Label t = new Label();
            t.Text = title;
            t.Location = new Point(18, 18);
            t.Size = new Size(180, 25);
            t.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            t.ForeColor = Color.Gray;
            card.Controls.Add(t);

            Label v = new Label();
            v.Text = value;
            v.Location = new Point(18, 50);
            v.Size = new Size(170, 50);
            v.Font = new Font("Segoe UI", 27, FontStyle.Bold);
            v.ForeColor = blue;
            card.Controls.Add(v);

            Label d = new Label();
            d.Text = detail;
            d.Location = new Point(18, 112);
            d.Size = new Size(180, 25);
            d.ForeColor = Color.Gray;
            card.Controls.Add(d);
        }

        // QUICK ACTION BUTTON
        void AddAction(Control parent, string title, int x, int y)
        {
            Button b = new Button();
            b.Text = title;
            b.Location = new Point(x, y);
            b.Size = new Size(210, 65);
            b.BackColor = Color.White;
            b.ForeColor = navy;
            b.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Color.LightGray;
            b.Cursor = Cursors.Hand;

            b.Click += (s, e) =>
            {
                if (title == "Register New Victim")
                {
                    OpenVictimManagement();
                }
                else
                {
                    MessageBox.Show(title + " screen will be added next.");
                }
            };

            parent.Controls.Add(b);
        }

        // VICTIM MANAGEMENT SCREEN
        void OpenVictimManagement()
        {
            Form victimForm = new Form();

            victimForm.Text = "Victim Management";
            victimForm.Size = new Size(950, 650);
            victimForm.MinimumSize = new Size(950, 650);
            victimForm.StartPosition = FormStartPosition.CenterScreen;
            victimForm.BackColor = background;

            Label heading = new Label();
            heading.Text = "Victim Management";
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 25);
            heading.Size = new Size(400, 45);
            victimForm.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Register and manage disaster victims";
            subtitle.Location = new Point(32, 75);
            subtitle.Size = new Size(400, 25);
            subtitle.ForeColor = Color.Gray;
            victimForm.Controls.Add(subtitle);

            // VICTIM NAME
            AddFieldLabel(victimForm, "Victim Name", 35, 130);

            TextBox nameBox = new TextBox();
            nameBox.Location = new Point(160, 128);
            nameBox.Size = new Size(220, 30);
            victimForm.Controls.Add(nameBox);

            // AGE
            AddFieldLabel(victimForm, "Age", 35, 175);

            TextBox ageBox = new TextBox();
            ageBox.Location = new Point(160, 173);
            ageBox.Size = new Size(220, 30);
            victimForm.Controls.Add(ageBox);

            // LOCATION
            AddFieldLabel(victimForm, "Location", 35, 220);

            TextBox locationBox = new TextBox();
            locationBox.Location = new Point(160, 218);
            locationBox.Size = new Size(220, 30);
            victimForm.Controls.Add(locationBox);

            // SEVERITY
            AddFieldLabel(victimForm, "Severity", 35, 265);

            ComboBox severityBox = new ComboBox();
            severityBox.Location = new Point(160, 263);
            severityBox.Size = new Size(220, 30);
            severityBox.DropDownStyle = ComboBoxStyle.DropDownList;

            severityBox.Items.AddRange(new string[]
            {
                "Critical",
                "High",
                "Medium",
                "Low"
            });

            severityBox.SelectedIndex = 0;
            victimForm.Controls.Add(severityBox);

            // VICTIM TABLE
            DataGridView table = new DataGridView();

            table.Location = new Point(420, 130);
            table.Size = new Size(490, 350);
            table.BackgroundColor = Color.White;
            table.AllowUserToAddRows = false;
            table.ReadOnly = true;
            table.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            table.RowHeadersVisible = false;
            table.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            table.Columns.Add("ID", "Victim ID");
            table.Columns.Add("Name", "Name");
            table.Columns.Add("Age", "Age");
            table.Columns.Add("Location", "Location");
            table.Columns.Add("Severity", "Severity");

            victimForm.Controls.Add(table);

            // REGISTER BUTTON
            Button addButton = new Button();

            addButton.Text = "Register Victim";
            addButton.Location = new Point(160, 320);
            addButton.Size = new Size(220, 45);
            addButton.BackColor = blue;
            addButton.ForeColor = Color.White;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            addButton.Cursor = Cursors.Hand;

            victimForm.Controls.Add(addButton);

            int victimID = 1;

            // REGISTER BUTTON FUNCTION
            addButton.Click += (s, e) =>
            {
                int age;

                if (nameBox.Text.Trim() == "" ||
                    locationBox.Text.Trim() == "" ||
                    !int.TryParse(ageBox.Text, out age) ||
                    age < 0 || age > 120)
                {
                    MessageBox.Show(
                        "Please enter a valid name, age and location."
                    );
                    return;
                }

                table.Rows.Add(
                    victimID,
                    nameBox.Text.Trim(),
                    age,
                    locationBox.Text.Trim(),
                    severityBox.Text
                );

                victimID++;

                nameBox.Clear();
                ageBox.Clear();
                locationBox.Clear();
                severityBox.SelectedIndex = 0;

                MessageBox.Show(
                    "Victim registered successfully!"
                );
            };

            victimForm.ShowDialog();
        }

        // FIELD LABEL HELPER
        void AddFieldLabel(Form parent, string title, int x, int y)
        {
            Label label = new Label();

            label.Text = title;
            label.Location = new Point(x, y);
            label.Size = new Size(120, 25);
            label.Font = new Font("Segoe UI", 10);
            label.ForeColor = navy;

            parent.Controls.Add(label);
        }
    }
}
