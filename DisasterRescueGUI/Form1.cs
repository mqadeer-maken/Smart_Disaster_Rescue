using System;
using System.Drawing;
using System.Windows.Forms;

namespace DisasterRescueGUI
{
    public partial class Form1 : Form
    {
        private Color navy = Color.FromArgb(20, 32, 52);
        private Color blue = Color.FromArgb(45, 105, 190);
        private Color background = Color.FromArgb(244, 247, 251);

        private Label totalVictimsValue;
        private Label pendingCasesValue;
        private Label rescueTeamsValue;

        private string[] locations =
        {
            "Hospital",
            "Residential Area",
            "School",
            "Market",
            "Rescue Station"
        };

        public Form1()
        {
            InitializeComponent();
            BuildDashboard();
            RefreshDashboardStats();
        }

        // MAIN DASHBOARD
        private void BuildDashboard()
        {
            Controls.Clear();

            Text = "Smart Disaster Rescue System";
            Size = new Size(1250, 800);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;

            Panel main = new Panel();
            main.Dock = DockStyle.Fill;
            main.BackColor = background;
            Controls.Add(main);

            Panel sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 235;
            sidebar.BackColor = navy;
            Controls.Add(sidebar);
            sidebar.BringToFront();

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
                Button button = new Button();
                button.Text = item;
                button.Location = new Point(15, y);
                button.Size = new Size(205, 45);
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.ForeColor = Color.White;
                button.BackColor = item == "Dashboard" ? blue : navy;
                button.Font = new Font("Segoe UI", 10);
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(15, 0, 0, 0);
                button.Cursor = Cursors.Hand;

                button.Click += (sender, e) =>
                {
                    if (item == "Victim Management")
                    {
                        OpenVictimManagement();
                    }
                    else if (item == "Dashboard")
                    {
                        RefreshDashboardStats();
                    }
                    else
                    {
                        MessageBox.Show(
                            item + " screen will be connected in the next steps.",
                            "Coming Next",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                };

                sidebar.Controls.Add(button);
                y += 52;
            }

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

            totalVictimsValue = AddCard(
                main, "TOTAL VICTIMS", "0", "Registered victims", 30, 135
            );

            pendingCasesValue = AddCard(
                main, "PENDING CASES", "0", "Awaiting rescue", 260, 135
            );

            rescueTeamsValue = AddCard(
                main, "RESCUE TEAMS", "0", "Registered teams", 490, 135
            );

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
            info.Text = "Victim records are now connected to the C++ backend.";
            info.Font = new Font("Segoe UI", 11);
            info.ForeColor = Color.Gray;
            info.Location = new Point(25, 35);
            info.AutoSize = true;
            activityPanel.Controls.Add(info);
        }

        // CREATE A DASHBOARD CARD
        private Label AddCard(
            Control parent,
            string title,
            string value,
            string detail,
            int x,
            int y
        )
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(210, 155);
            card.BackColor = Color.White;
            parent.Controls.Add(card);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Location = new Point(18, 18);
            titleLabel.Size = new Size(180, 25);
            titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            titleLabel.ForeColor = Color.Gray;
            card.Controls.Add(titleLabel);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Location = new Point(18, 50);
            valueLabel.Size = new Size(170, 50);
            valueLabel.Font = new Font("Segoe UI", 27, FontStyle.Bold);
            valueLabel.ForeColor = blue;
            card.Controls.Add(valueLabel);

            Label detailLabel = new Label();
            detailLabel.Text = detail;
            detailLabel.Location = new Point(18, 112);
            detailLabel.Size = new Size(180, 25);
            detailLabel.ForeColor = Color.Gray;
            card.Controls.Add(detailLabel);

            return valueLabel;
        }

        // QUICK ACTION BUTTON
        private void AddAction(Control parent, string title, int x, int y)
        {
            Button button = new Button();
            button.Text = title;
            button.Location = new Point(x, y);
            button.Size = new Size(210, 65);
            button.BackColor = Color.White;
            button.ForeColor = navy;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.LightGray;
            button.Cursor = Cursors.Hand;

            button.Click += (sender, e) =>
            {
                if (title == "Register New Victim")
                {
                    OpenVictimManagement();
                }
                else
                {
                    MessageBox.Show(
                        title + " will be connected in the next steps."
                    );
                }
            };

            parent.Controls.Add(button);
        }

        // VICTIM MANAGEMENT SCREEN
        private void OpenVictimManagement()
        {
            Form victimForm = new Form();

            victimForm.Text = "Victim Management";
            victimForm.Size = new Size(1050, 680);
            victimForm.MinimumSize = new Size(1050, 680);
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
            subtitle.Text = "Register victims and view records saved by the C++ backend";
            subtitle.Location = new Point(32, 75);
            subtitle.Size = new Size(650, 25);
            subtitle.ForeColor = Color.Gray;
            victimForm.Controls.Add(subtitle);

            AddFieldLabel(victimForm, "Victim Name", 35, 135);

            TextBox nameBox = new TextBox();
            nameBox.Location = new Point(160, 132);
            nameBox.Size = new Size(220, 30);
            victimForm.Controls.Add(nameBox);

            AddFieldLabel(victimForm, "Age", 35, 180);

            TextBox ageBox = new TextBox();
            ageBox.Location = new Point(160, 177);
            ageBox.Size = new Size(220, 30);
            victimForm.Controls.Add(ageBox);

            AddFieldLabel(victimForm, "Location", 35, 225);

            ComboBox locationBox = new ComboBox();
            locationBox.Location = new Point(160, 222);
            locationBox.Size = new Size(220, 30);
            locationBox.DropDownStyle = ComboBoxStyle.DropDownList;
            locationBox.Items.AddRange(locations);
            locationBox.SelectedIndex = 0;
            victimForm.Controls.Add(locationBox);

            AddFieldLabel(victimForm, "Severity", 35, 270);

            ComboBox severityBox = new ComboBox();
            severityBox.Location = new Point(160, 267);
            severityBox.Size = new Size(220, 30);
            severityBox.DropDownStyle = ComboBoxStyle.DropDownList;
            severityBox.Items.AddRange(new string[]
            {
                "Low",
                "Medium",
                "High"
            });
            severityBox.SelectedIndex = 2;
            victimForm.Controls.Add(severityBox);

            DataGridView table = new DataGridView();
            table.Location = new Point(420, 130);
            table.Size = new Size(590, 390);
            table.BackgroundColor = Color.White;
            table.AllowUserToAddRows = false;
            table.ReadOnly = true;
            table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            table.RowHeadersVisible = false;
            table.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            table.Columns.Add("ID", "Victim ID");
            table.Columns.Add("Name", "Name");
            table.Columns.Add("Age", "Age");
            table.Columns.Add("Location", "Location");
            table.Columns.Add("Severity", "Severity");
            table.Columns.Add("Status", "Status");
            victimForm.Controls.Add(table);

            Button addButton = new Button();
            addButton.Text = "Register Victim";
            addButton.Location = new Point(160, 330);
            addButton.Size = new Size(220, 45);
            addButton.BackColor = blue;
            addButton.ForeColor = Color.White;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            addButton.Cursor = Cursors.Hand;
            victimForm.Controls.Add(addButton);

            Button refreshButton = new Button();
            refreshButton.Text = "Refresh List";
            refreshButton.Location = new Point(160, 390);
            refreshButton.Size = new Size(220, 40);
            refreshButton.BackColor = Color.White;
            refreshButton.ForeColor = navy;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            victimForm.Controls.Add(refreshButton);

            // Load records from the C++ backend when the screen opens.
            try
            {
                RefreshVictimTable(table);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Backend Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            refreshButton.Click += (sender, e) =>
            {
                try
                {
                    RefreshVictimTable(table);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Backend Error");
                }
            };

            // Register a new victim through the C++ command system.
            addButton.Click += (sender, e) =>
            {
                int age;

                if (nameBox.Text.Trim() == "" ||
                    nameBox.Text.Contains("|") ||
                    nameBox.Text.Contains("\n") ||
                    nameBox.Text.Contains("\r") ||
                    !int.TryParse(ageBox.Text, out age) ||
                    age < 0 || age > 120 ||
                    locationBox.SelectedIndex < 0 ||
                    severityBox.SelectedIndex < 0)
                {
                    MessageBox.Show(
                        "Enter a valid name, age, location and severity.",
                        "Invalid Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                try
                {
                    int victimID = GetNextVictimID();

                    // C++ severity values: 1 = Low, 2 = Medium, 3 = High.
                    int severity = severityBox.SelectedIndex + 1;

                    string command =
                        "ADD_VICTIM|" +
                        victimID + "|" +
                        nameBox.Text.Trim() + "|" +
                        age + "|" +
                        locationBox.SelectedIndex + "|" +
                        severity;

                    string result = BackendService.Execute(command);

                    if (result.StartsWith("OK|"))
                    {
                        RefreshVictimTable(table);
                        RefreshDashboardStats();

                        nameBox.Clear();
                        ageBox.Clear();
                        locationBox.SelectedIndex = 0;
                        severityBox.SelectedIndex = 2;

                        MessageBox.Show(
                            result.Substring(3),
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    else
                    {
                        MessageBox.Show(
                            result,
                            "Registration Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Backend Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            };

            victimForm.ShowDialog();
        }

        // GET THE NEXT AVAILABLE VICTIM ID
        private int GetNextVictimID()
        {
            string output = BackendService.Execute("LIST_VICTIMS");
            string[] lines = output.Split(
                new string[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries
            );

            int highestID = 0;

            foreach (string line in lines)
            {
                string[] fields = line.Split('|');

                if (fields.Length > 1 && fields[0] == "VICTIM")
                {
                    int id;

                    if (int.TryParse(fields[1], out id) && id > highestID)
                    {
                        highestID = id;
                    }
                }
            }

            return highestID + 1;
        }

        // LOAD VICTIMS FROM THE C++ BACKEND INTO THE TABLE
        private void RefreshVictimTable(DataGridView table)
        {
            string output = BackendService.Execute("LIST_VICTIMS");

            table.Rows.Clear();

            string[] lines = output.Split(
                new string[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries
            );

            foreach (string line in lines)
            {
                string[] fields = line.Split('|');

                if (fields.Length >= 8 && fields[0] == "VICTIM")
                {
                    int locationIndex = Convert.ToInt32(fields[4]);
                    int severityValue = Convert.ToInt32(fields[5]);

                    string locationName = "Unknown";
                    if (locationIndex >= 0 && locationIndex < locations.Length)
                    {
                        locationName = locations[locationIndex];
                    }

                    string severityName = "Unknown";
                    if (severityValue == 1) severityName = "Low";
                    if (severityValue == 2) severityName = "Medium";
                    if (severityValue == 3) severityName = "High";

                    table.Rows.Add(
                        fields[1],
                        fields[2],
                        fields[3],
                        locationName,
                        severityName,
                        fields[6]
                    );
                }
            }
        }

        // UPDATE DASHBOARD COUNTERS FROM THE BACKEND
        private void RefreshDashboardStats()
        {
            try
            {
                string stats = BackendService.Execute("STATS");
                string[] fields = stats.Split('|');

                if (fields.Length >= 5 && fields[0] == "STATS")
                {
                    totalVictimsValue.Text = fields[1];
                    pendingCasesValue.Text = fields[2];
                }

                string teamsOutput = BackendService.Execute("LIST_TEAMS");
                string[] teamLines = teamsOutput.Split(
                    new string[] { "\r\n", "\n" },
                    StringSplitOptions.RemoveEmptyEntries
                );

                int teamCount = 0;

                foreach (string line in teamLines)
                {
                    if (line.StartsWith("TEAM|"))
                    {
                        teamCount++;
                    }
                }

                rescueTeamsValue.Text = teamCount.ToString();
            }
            catch
            {
                if (totalVictimsValue != null) totalVictimsValue.Text = "0";
                if (pendingCasesValue != null) pendingCasesValue.Text = "0";
                if (rescueTeamsValue != null) rescueTeamsValue.Text = "0";
            }
        }

        // FIELD LABEL
        private void AddFieldLabel(
            Control parent,
            string title,
            int x,
            int y
        )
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
