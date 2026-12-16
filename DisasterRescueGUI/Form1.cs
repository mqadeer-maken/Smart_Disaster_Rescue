using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DisasterRescueGUI
{
    public partial class Form1 : Form
    {
        private readonly Color navy = Color.FromArgb(24, 38, 62);
        private readonly Color blue = Color.FromArgb(43, 112, 210);
        private readonly Color background = Color.FromArgb(240, 244, 250);
        private readonly Color green = Color.FromArgb(28, 150, 112);
        private readonly Color muted = Color.FromArgb(105, 119, 139);
        private readonly Color border = Color.FromArgb(225, 231, 240);

        private Label totalVictimsValue;
        private Label pendingCasesValue;
        private Label rescueTeamsValue;
        private Label assignedCasesValue;
        private Label rescuedCasesValue;
        private Label lastUpdatedValue;

        private readonly string[] locations =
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

        // ---------------- MAIN DASHBOARD ----------------

        private void BuildDashboard()
        {
            Controls.Clear();

            Text = "Smart Disaster Rescue System";
            Size = new Size(1250, 800);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            Font = new Font("Segoe UI", 10);

            // Keep the sidebar and dashboard content in separate areas.
            // The old Dock layout allowed the sidebar to cover the first dashboard column.
            const int sidebarWidth = 245;

            Panel main = new Panel();
            main.Location = new Point(sidebarWidth, 0);
            main.Size = new Size(ClientSize.Width - sidebarWidth, ClientSize.Height);
            main.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                          AnchorStyles.Left | AnchorStyles.Right;
            main.BackColor = background;
            main.AutoScroll = true;

            Panel sidebar = new Panel();
            sidebar.Location = new Point(0, 0);
            sidebar.Size = new Size(sidebarWidth, ClientSize.Height);
            sidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            sidebar.BackColor = navy;

            Controls.Add(main);
            Controls.Add(sidebar);
            sidebar.BringToFront();

            Label brand = new Label();
            brand.Text = "SMART DISASTER\nRESCUE SYSTEM";
            brand.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            brand.ForeColor = Color.White;
            brand.Location = new Point(22, 28);
            brand.Size = new Size(210, 75);
            sidebar.Controls.Add(brand);

            Label brandTagline = new Label();
            brandTagline.Text = "EMERGENCY RESPONSE PLATFORM";
            brandTagline.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            brandTagline.ForeColor = Color.FromArgb(160, 180, 205);
            brandTagline.Location = new Point(23, 94);
            brandTagline.Size = new Size(210, 20);
            sidebar.Controls.Add(brandTagline);

            Label menuHeading = new Label();
            menuHeading.Text = "MAIN MENU";
            menuHeading.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            menuHeading.ForeColor = Color.Silver;
            menuHeading.Location = new Point(22, 128);
            menuHeading.Size = new Size(180, 22);
            sidebar.Controls.Add(menuHeading);

            string[] menu =
            {
                "Dashboard",
                "Victim Management",
                "Rescue Teams",
                "Emergency Queue",
                "Emergency Monitoring",
                "Rescue Operations",
                "Route Finder (BFS)",
                "Operation History",
                "Statistics"
            };

            int y = 158;

            foreach (string item in menu)
            {
                Button button = CreateButton(item, 205, 43,
                    item == "Dashboard" ? blue : navy, Color.White);

                button.Location = new Point(15, y);
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(13, 0, 0, 0);
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(39, 59, 88);
                button.FlatAppearance.MouseDownBackColor = blue;

                button.Click += (sender, e) => OpenMenu(item);

                sidebar.Controls.Add(button);
                y += 49;
            }

            Label sidebarFooter = new Label();
            sidebarFooter.Text = "DSA SEMESTER PROJECT  |  C++ BACKEND";
            sidebarFooter.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            sidebarFooter.ForeColor = Color.FromArgb(145, 162, 185);
            sidebarFooter.Dock = DockStyle.Bottom;
            sidebarFooter.Height = 42;
            sidebarFooter.TextAlign = ContentAlignment.MiddleCenter;
            sidebar.Controls.Add(sidebarFooter);

            Label heading = new Label();
            heading.Text = "Dashboard Overview";
            heading.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(30, 25);
            heading.Size = new Size(550, 48);
            main.Controls.Add(heading);

            Label subtitle = new Label();
            subtitle.Text = "Monitor victims, rescue teams and emergency response";
            subtitle.ForeColor = Color.Gray;
            subtitle.Location = new Point(33, 78);
            subtitle.Size = new Size(600, 25);
            main.Controls.Add(subtitle);

            Label systemStatus = new Label();
            systemStatus.Text = "●  SYSTEM READY";
            systemStatus.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            systemStatus.ForeColor = green;
            systemStatus.TextAlign = ContentAlignment.MiddleRight;
            systemStatus.Location = new Point(690, 35);
            systemStatus.Size = new Size(260, 28);
            systemStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            main.Controls.Add(systemStatus);

            totalVictimsValue = AddDashboardCard(main, "TOTAL VICTIMS", "0",
                "All registered victims", 30, 135);

            pendingCasesValue = AddDashboardCard(main, "PENDING CASES", "0",
                "Waiting for a rescue team", 260, 135);

            rescueTeamsValue = AddDashboardCard(main, "RESCUE TEAMS", "0",
                "Registered teams", 490, 135);

            assignedCasesValue = AddDashboardCard(main, "ASSIGNED CASES", "0",
                "Team assigned", 30, 315);

            rescuedCasesValue = AddDashboardCard(main, "RESCUED CASES", "0",
                "Successfully rescued", 260, 315);

            Label quick = new Label();
            quick.Text = "QUICK ACTIONS";
            quick.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            quick.ForeColor = navy;
            quick.Location = new Point(30, 505);
            quick.Size = new Size(300, 30);
            main.Controls.Add(quick);

            AddQuickAction(main, "Register New Victim", 30, 550,
                () => OpenVictimManagement());

            AddQuickAction(main, "Register Rescue Team", 260, 550,
                () => OpenRescueTeams());

            AddQuickAction(main, "Assign Rescue Team", 490, 550,
                () => OpenRescueOperations());

            Button refresh = CreateButton("Refresh Dashboard", 180, 38, navy, Color.White);
            refresh.Location = new Point(30, 640);
            refresh.Click += (sender, e) => RefreshDashboardStats();
            main.Controls.Add(refresh);

            lastUpdatedValue = new Label();
            lastUpdatedValue.Text = "Last updated: --";
            lastUpdatedValue.Font = new Font("Segoe UI", 9);
            lastUpdatedValue.ForeColor = muted;
            lastUpdatedValue.Location = new Point(230, 647);
            lastUpdatedValue.Size = new Size(350, 25);
            main.Controls.Add(lastUpdatedValue);
        }

        private Label AddDashboardCard(
            Control parent, string title, string value, string detail, int x, int y)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(210, 145);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(card);

            Panel accent = new Panel();
            accent.Dock = DockStyle.Top;
            accent.Height = 5;
            accent.BackColor = blue;
            card.Controls.Add(accent);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            titleLabel.ForeColor = Color.Gray;
            titleLabel.Location = new Point(17, 17);
            titleLabel.Size = new Size(180, 25);
            card.Controls.Add(titleLabel);

            Label valueLabel = new Label();
            valueLabel.Text = value;
            valueLabel.Font = new Font("Segoe UI", 27, FontStyle.Bold);
            valueLabel.ForeColor = blue;
            valueLabel.Location = new Point(17, 48);
            valueLabel.Size = new Size(175, 48);
            card.Controls.Add(valueLabel);

            Label detailLabel = new Label();
            detailLabel.Text = detail;
            detailLabel.ForeColor = Color.Gray;
            detailLabel.Font = new Font("Segoe UI", 9);
            detailLabel.Location = new Point(17, 108);
            detailLabel.Size = new Size(185, 22);
            card.Controls.Add(detailLabel);

            return valueLabel;
        }

        private void AddQuickAction(
            Control parent, string title, int x, int y, Action action)
        {
            Button button = CreateButton(title, 210, 60, Color.White, navy);
            button.Location = new Point(x, y);
            button.FlatAppearance.BorderColor = Color.LightGray;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Click += (sender, e) => action();
            parent.Controls.Add(button);
        }

        private void OpenMenu(string item)
        {
            if (item == "Dashboard")
                RefreshDashboardStats();
            else if (item == "Victim Management")
                OpenVictimManagement();
            else if (item == "Rescue Teams")
                OpenRescueTeams();
            else if (item == "Emergency Queue")
                OpenEmergencyQueue();
            else if (item == "Emergency Monitoring")
                OpenEmergencyMonitoring();
            else if (item == "Rescue Operations")
                OpenRescueOperations();
            else if (item == "Route Finder (BFS)")
                OpenRouteFinder();
            else if (item == "Operation History")
                OpenOperationHistory();
            else if (item == "Statistics")
                OpenStatistics();
        }

        // ---------------- COMMON UI HELPERS ----------------

        private Button CreateButton(
            string text, int width, int height, Color backColor, Color foreColor)
        {
            Button button = new Button();
            button.Text = text;
            button.Size = new Size(width, height);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.12f);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.08f);
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private Form CreatePage(string title, string subtitle, int width = 1120, int height = 700)
        {
            Form page = new Form();
            page.Text = title;
            page.Size = new Size(width, height);
            page.MinimumSize = new Size(1000, 620);
            page.StartPosition = FormStartPosition.CenterParent;
            page.BackColor = background;
            page.Font = new Font("Segoe UI", 10);
            page.FormBorderStyle = FormBorderStyle.Sizable;
            page.MaximizeBox = true;

            Label heading = new Label();
            heading.Text = title;
            heading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            heading.ForeColor = navy;
            heading.Location = new Point(28, 22);
            heading.Size = new Size(width - 70, 45);
            page.Controls.Add(heading);

            Panel titleAccent = new Panel();
            titleAccent.BackColor = blue;
            titleAccent.Location = new Point(30, 112);
            titleAccent.Size = new Size(72, 4);
            page.Controls.Add(titleAccent);

            Label description = new Label();
            description.Text = subtitle;
            description.ForeColor = Color.Gray;
            description.Location = new Point(31, 72);
            description.Size = new Size(width - 70, 25);
            page.Controls.Add(description);

            return page;
        }

        private void AddFieldLabel(Control parent, string title, int x, int y)
        {
            Label label = new Label();
            label.Text = title;
            label.Location = new Point(x, y);
            label.Size = new Size(115, 27);
            label.ForeColor = navy;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            parent.Controls.Add(label);
        }

        private TextBox AddTextBox(Control parent, int x, int y, int width = 220)
        {
            TextBox box = new TextBox();
            box.Location = new Point(x, y);
            box.Size = new Size(width, 30);
            box.Font = new Font("Segoe UI", 10);
            parent.Controls.Add(box);
            return box;
        }

        private ComboBox AddComboBox(Control parent, string[] items, int x, int y, int width = 220)
        {
            ComboBox combo = new ComboBox();
            combo.Location = new Point(x, y);
            combo.Size = new Size(width, 30);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.AddRange(items);
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
            parent.Controls.Add(combo);
            return combo;
        }

        private DataGridView CreateGrid(Control parent, int x, int y, int width, int height,
            string[] columnNames, string[] headings)
        {
            DataGridView grid = new DataGridView();
            grid.Location = new Point(x, y);
            grid.Size = new Size(width, height);
            grid.BackgroundColor = Color.White;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.Font = new Font("Segoe UI", 9);
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = border;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 34;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = navy;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 232, 252);
            grid.DefaultCellStyle.SelectionForeColor = navy;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);

            for (int i = 0; i < columnNames.Length; i++)
                grid.Columns.Add(columnNames[i], headings[i]);

            parent.Controls.Add(grid);
            return grid;
        }

        private string[] GetLines(string output)
        {
            return output.Split(
                new string[] { "\r\n", "\n" },
                StringSplitOptions.RemoveEmptyEntries
            );
        }

        private string[] GetFields(string line)
        {
            return line.Split('|');
        }

        private bool IsValidText(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   !value.Contains("|") &&
                   !value.Contains("\n") &&
                   !value.Contains("\r");
        }

        private void ShowBackendError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Backend Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        // ---------------- VICTIM MANAGEMENT ----------------

        private void OpenVictimManagement()
        {
            Form page = CreatePage(
                "Victim Management",
                "Register new victims, search by ID and view saved victim records."
            );

            AddFieldLabel(page, "Victim Name", 35, 135);
            TextBox nameBox = AddTextBox(page, 155, 132);

            AddFieldLabel(page, "Age", 35, 180);
            TextBox ageBox = AddTextBox(page, 155, 177);

            AddFieldLabel(page, "Location", 35, 225);
            ComboBox locationBox = AddComboBox(page, locations, 155, 222);

            AddFieldLabel(page, "Severity", 35, 270);
            ComboBox severityBox = AddComboBox(
                page, new string[] { "Low", "Medium", "High" }, 155, 267
            );

            Button addButton = CreateButton("Register Victim", 220, 42, blue, Color.White);
            addButton.Location = new Point(155, 325);
            page.Controls.Add(addButton);

            AddFieldLabel(page, "Search ID", 35, 405);
            TextBox searchBox = AddTextBox(page, 155, 402, 100);

            Button searchButton = CreateButton("Search", 105, 32, navy, Color.White);
            searchButton.Location = new Point(265, 400);
            page.Controls.Add(searchButton);

            Button showAllButton = CreateButton("Show All", 100, 38, Color.White, navy);
            showAllButton.Location = new Point(35, 455);
            showAllButton.FlatAppearance.BorderColor = Color.LightGray;
            page.Controls.Add(showAllButton);

            Button editButton = CreateButton("Update", 100, 38, blue, Color.White);
            editButton.Location = new Point(145, 455);
            page.Controls.Add(editButton);

            Button deleteButton = CreateButton("Delete", 100, 38, Color.Firebrick, Color.White);
            deleteButton.Location = new Point(255, 455);
            page.Controls.Add(deleteButton);

            DataGridView grid = CreateGrid(
                page, 420, 130, 650, 450,
                new string[] { "ID", "Name", "Age", "Location", "Severity", "Status", "Team" },
                new string[] { "Victim ID", "Name", "Age", "Location", "Severity", "Status", "Team ID" }
            );

            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow selected = grid.Rows[e.RowIndex];
                    searchBox.Text = Convert.ToString(selected.Cells[0].Value);
                    nameBox.Text = Convert.ToString(selected.Cells[1].Value);
                    ageBox.Text = Convert.ToString(selected.Cells[2].Value);
                    locationBox.SelectedItem = Convert.ToString(selected.Cells[3].Value);
                    severityBox.SelectedItem = Convert.ToString(selected.Cells[4].Value);
                }
            };

            Label message = new Label();
            message.Location = new Point(35, 510);
            message.Size = new Size(350, 60);
            message.ForeColor = green;
            page.Controls.Add(message);

            Action refresh = () =>
            {
                try
                {
                    LoadVictims(grid);
                    message.Text = "Victim records loaded from C++ backend.";
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            refresh();

            addButton.Click += (sender, e) =>
            {
                int age;

                if (!IsValidText(nameBox.Text) ||
                    !int.TryParse(ageBox.Text, out age) ||
                    age < 0 || age > 120 ||
                    locationBox.SelectedIndex < 0 ||
                    severityBox.SelectedIndex < 0)
                {
                    MessageBox.Show("Please enter a valid name, age, location and severity.");
                    return;
                }

                try
                {
                    int id = GetNextID("LIST_VICTIMS", "VICTIM");
                    int severity = severityBox.SelectedIndex + 1;

                    string command = "ADD_VICTIM|" + id + "|" +
                        nameBox.Text.Trim() + "|" + age + "|" +
                        locationBox.SelectedIndex + "|" + severity;

                    string result = BackendService.Execute(command);

                    if (result.StartsWith("OK|"))
                    {
                        nameBox.Clear();
                        ageBox.Clear();
                        locationBox.SelectedIndex = 0;
                        severityBox.SelectedIndex = 0;
                        refresh();
                        RefreshDashboardStats();
                        MessageBox.Show(result.Substring(3), "Success");
                    }
                    else
                    {
                        MessageBox.Show(result, "Registration Failed");
                    }
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            searchButton.Click += (sender, e) =>
            {
                int id;
                if (!int.TryParse(searchBox.Text, out id) || id <= 0)
                {
                    MessageBox.Show("Enter a valid victim ID.");
                    return;
                }

                try
                {
                    string result = BackendService.Execute("SEARCH_VICTIM|" + id);
                    if (result.StartsWith("VICTIM|"))
                    {
                        grid.Rows.Clear();
                        AddVictimRow(grid, GetFields(result));
                        message.Text = "Victim found.";
                    }
                    else
                    {
                        grid.Rows.Clear();
                        message.Text = result;
                    }
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            showAllButton.Click += (sender, e) => refresh();

            editButton.Click += (sender, e) =>
            {
                int id, age;
                if (!int.TryParse(searchBox.Text, out id) || id <= 0 ||
                    !IsValidText(nameBox.Text) ||
                    !int.TryParse(ageBox.Text, out age) || age < 0 || age > 120 ||
                    locationBox.SelectedIndex < 0 || severityBox.SelectedIndex < 0)
                {
                    MessageBox.Show("Select a victim from the table and enter valid details before updating.");
                    return;
                }

                try
                {
                    string command = "EDIT_VICTIM|" + id + "|" + nameBox.Text.Trim() + "|" +
                        age + "|" + locationBox.SelectedIndex + "|" + (severityBox.SelectedIndex + 1);
                    string result = BackendService.Execute(command);

                    if (result.StartsWith("OK|"))
                    {
                        refresh();
                        RefreshDashboardStats();
                        MessageBox.Show(result.Substring(3), "Updated");
                    }
                    else MessageBox.Show(result, "Update Failed");
                }
                catch (Exception ex) { ShowBackendError(ex); }
            };

            deleteButton.Click += (sender, e) =>
            {
                int id;
                if (!int.TryParse(searchBox.Text, out id) || id <= 0)
                {
                    MessageBox.Show("Select a victim or enter a valid victim ID first.");
                    return;
                }

                if (MessageBox.Show("Delete victim ID " + id + "? This cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                try
                {
                    string result = BackendService.Execute("DELETE_VICTIM|" + id);
                    if (result.StartsWith("OK|"))
                    {
                        searchBox.Clear();
                        nameBox.Clear();
                        ageBox.Clear();
                        refresh();
                        RefreshDashboardStats();
                        MessageBox.Show(result.Substring(3), "Deleted");
                    }
                    else MessageBox.Show(result, "Delete Failed");
                }
                catch (Exception ex) { ShowBackendError(ex); }
            };

            page.ShowDialog(this);
        }

        private void LoadVictims(DataGridView grid)
        {
            string output = BackendService.Execute("LIST_VICTIMS");
            grid.Rows.Clear();

            foreach (string line in GetLines(output))
            {
                string[] fields = GetFields(line);
                if (fields.Length >= 8 && fields[0] == "VICTIM")
                    AddVictimRow(grid, fields);
            }
        }

        private void AddVictimRow(DataGridView grid, string[] fields)
        {
            int location = Convert.ToInt32(fields[4]);
            int severity = Convert.ToInt32(fields[5]);

            string locationName = location >= 0 && location < locations.Length
                ? locations[location] : "Unknown";

            string severityName = GetSeverityName(severity);

            int rowIndex = grid.Rows.Add(
                fields[1], fields[2], fields[3],
                locationName, severityName, fields[6], fields[7]
            );

            DataGridViewCell severityCell = grid.Rows[rowIndex].Cells[4];
            severityCell.Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            severityCell.Style.ForeColor = severity == 3
                ? Color.Firebrick
                : severity == 2 ? Color.DarkOrange : green;

            grid.Rows[rowIndex].Cells[5].Style.ForeColor =
                fields[6].Equals("Rescued", StringComparison.OrdinalIgnoreCase)
                    ? green : muted;
        }

        private string GetSeverityName(int severity)
        {
            if (severity == 3) return "High";
            if (severity == 2) return "Medium";
            if (severity == 1) return "Low";
            return "Unknown";
        }

        // ---------------- RESCUE TEAM MANAGEMENT ----------------

        private void OpenRescueTeams()
        {
            Form page = CreatePage(
                "Rescue Team Management",
                "Register rescue teams and check which teams are available."
            );

            AddFieldLabel(page, "Team Name", 35, 145);
            TextBox nameBox = AddTextBox(page, 155, 142);

            AddFieldLabel(page, "Team Type", 35, 195);
            ComboBox typeBox = AddComboBox(
                page,
                new string[] { "Medical", "Fire Rescue", "Search and Rescue", "General Rescue" },
                155, 192
            );

            Button addButton = CreateButton("Register Team", 220, 42, blue, Color.White);
            addButton.Location = new Point(155, 250);
            page.Controls.Add(addButton);

            Button refreshButton = CreateButton("Refresh Teams", 220, 38, Color.White, navy);
            refreshButton.Location = new Point(155, 305);
            refreshButton.FlatAppearance.BorderColor = Color.LightGray;
            page.Controls.Add(refreshButton);

            AddFieldLabel(page, "Team ID", 35, 365);
            TextBox teamIdBox = AddTextBox(page, 155, 362, 120);

            Button editTeamButton = CreateButton("Update Team", 145, 38, blue, Color.White);
            editTeamButton.Location = new Point(35, 415);
            page.Controls.Add(editTeamButton);

            Button deleteTeamButton = CreateButton("Delete Team", 145, 38, Color.Firebrick, Color.White);
            deleteTeamButton.Location = new Point(190, 415);
            page.Controls.Add(deleteTeamButton);

            DataGridView grid = CreateGrid(
                page, 420, 135, 650, 430,
                new string[] { "ID", "Name", "Type", "Availability" },
                new string[] { "Team ID", "Team Name", "Team Type", "Availability" }
            );

            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    teamIdBox.Text = Convert.ToString(grid.Rows[e.RowIndex].Cells[0].Value);
                    nameBox.Text = Convert.ToString(grid.Rows[e.RowIndex].Cells[1].Value);
                    typeBox.SelectedItem = Convert.ToString(grid.Rows[e.RowIndex].Cells[2].Value);
                }
            };

            Label info = new Label();
            info.Location = new Point(35, 470);
            info.Size = new Size(340, 65);
            info.ForeColor = Color.Gray;
            info.Text = "Newly registered teams are available for assignment.";
            page.Controls.Add(info);

            Action refresh = () =>
            {
                try
                {
                    LoadTeams(grid);
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            refresh();

            addButton.Click += (sender, e) =>
            {
                if (!IsValidText(nameBox.Text) || typeBox.SelectedItem == null)
                {
                    MessageBox.Show("Enter a valid team name and type.");
                    return;
                }

                try
                {
                    int id = GetNextID("LIST_TEAMS", "TEAM");
                    string command = "ADD_TEAM|" + id + "|" +
                        nameBox.Text.Trim() + "|" + typeBox.Text;

                    string result = BackendService.Execute(command);

                    if (result.StartsWith("OK|"))
                    {
                        nameBox.Clear();
                        typeBox.SelectedIndex = 0;
                        refresh();
                        RefreshDashboardStats();
                        MessageBox.Show(result.Substring(3), "Success");
                    }
                    else
                    {
                        MessageBox.Show(result, "Registration Failed");
                    }
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            refreshButton.Click += (sender, e) => refresh();

            editTeamButton.Click += (sender, e) =>
            {
                int id;
                if (!int.TryParse(teamIdBox.Text, out id) || id <= 0 ||
                    !IsValidText(nameBox.Text) || typeBox.SelectedItem == null)
                {
                    MessageBox.Show("Select a team from the table and enter valid details.");
                    return;
                }

                try
                {
                    string command = "EDIT_TEAM|" + id + "|" + nameBox.Text.Trim() + "|" + typeBox.Text;
                    string result = BackendService.Execute(command);
                    if (result.StartsWith("OK|"))
                    {
                        refresh();
                        MessageBox.Show(result.Substring(3), "Updated");
                    }
                    else MessageBox.Show(result, "Update Failed");
                }
                catch (Exception ex) { ShowBackendError(ex); }
            };

            deleteTeamButton.Click += (sender, e) =>
            {
                int id;
                if (!int.TryParse(teamIdBox.Text, out id) || id <= 0)
                {
                    MessageBox.Show("Select a team from the table first.");
                    return;
                }

                if (MessageBox.Show("Delete rescue team ID " + id + "? This cannot be undone.",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                try
                {
                    string result = BackendService.Execute("DELETE_TEAM|" + id);
                    if (result.StartsWith("OK|"))
                    {
                        teamIdBox.Clear();
                        nameBox.Clear();
                        refresh();
                        RefreshDashboardStats();
                        MessageBox.Show(result.Substring(3), "Deleted");
                    }
                    else MessageBox.Show(result, "Delete Failed");
                }
                catch (Exception ex) { ShowBackendError(ex); }
            };

            page.ShowDialog(this);
        }

        private void LoadTeams(DataGridView grid)
        {
            string output = BackendService.Execute("LIST_TEAMS");
            grid.Rows.Clear();

            foreach (string line in GetLines(output))
            {
                string[] fields = GetFields(line);

                if (fields.Length >= 5 && fields[0] == "TEAM")
                {
                    string availability = fields[4] == "1" ? "Available" : "Busy";
                    grid.Rows.Add(fields[1], fields[2], fields[3], availability);
                }
            }
        }

        // ---------------- EMERGENCY PRIORITY QUEUE ----------------

        private void OpenEmergencyQueue()
        {
            Form page = CreatePage(
                "Emergency Priority Queue",
                "Pending victims are handled according to emergency severity."
            );

            Label note = new Label();
            note.Text = "Severity: High is the highest priority, followed by Medium and Low.";
            note.Location = new Point(35, 120);
            note.Size = new Size(800, 28);
            note.ForeColor = navy;
            page.Controls.Add(note);

            DataGridView grid = CreateGrid(
                page, 35, 165, 1035, 390,
                new string[] { "Position", "Victim ID", "Severity" },
                new string[] { "Heap Position", "Victim ID", "Severity" }
            );

            Button refreshButton = CreateButton("Refresh Queue", 180, 42, blue, Color.White);
            refreshButton.Location = new Point(35, 575);
            page.Controls.Add(refreshButton);

            Label explanation = new Label();
            explanation.Text = "The C++ backend uses a manually implemented binary heap Priority Queue.";
            explanation.Location = new Point(240, 583);
            explanation.Size = new Size(750, 30);
            explanation.ForeColor = Color.Gray;
            page.Controls.Add(explanation);

            Action refresh = () =>
            {
                try
                {
                    grid.Rows.Clear();
                    string output = BackendService.Execute("LIST_QUEUE");
                    int position = 1;

                    foreach (string line in GetLines(output))
                    {
                        string[] fields = GetFields(line);

                        if (fields.Length >= 3 && fields[0] == "EMERGENCY")
                        {
                            int severity = Convert.ToInt32(fields[2]);
                            grid.Rows.Add(position, fields[1], GetSeverityName(severity));
                            position++;
                        }
                    }

                    if (grid.Rows.Count == 0)
                        explanation.Text = "There are currently no pending emergency cases.";
                    else
                        explanation.Text = "Heap array view: the highest-priority item is stored at the root.";
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            refreshButton.Click += (sender, e) => refresh();
            refresh();

            page.ShowDialog(this);
        }


        // ---------------- EMERGENCY MONITORING ----------------

        private void OpenEmergencyMonitoring()
        {
            Form page = CreatePage(
                "Emergency Monitoring",
                "Monitor active cases, high-severity victims and rescue progress in one place."
            );

            Label pendingValue = AddMonitorCard(page, "PENDING", "0", 35, 135, blue);
            Label highValue = AddMonitorCard(page, "HIGH PRIORITY", "0", 285, 135, Color.Firebrick);
            Label assignedValue = AddMonitorCard(page, "ASSIGNED", "0", 535, 135, Color.DarkOrange);
            Label rescuedValue = AddMonitorCard(page, "RESCUED", "0", 785, 135, green);

            AddFieldLabel(page, "Show Cases", 35, 330);
            ComboBox filterBox = AddComboBox(
                page,
                new string[] { "All Cases", "Pending", "High Priority", "Assigned", "Rescued" },
                145, 327, 210
            );

            Button refreshButton = CreateButton("Refresh Monitor", 180, 38, blue, Color.White);
            refreshButton.Location = new Point(375, 325);
            page.Controls.Add(refreshButton);

            DataGridView grid = CreateGrid(
                page, 35, 385, 1035, 205,
                new string[] { "ID", "Name", "Age", "Location", "Severity", "Status", "Team" },
                new string[] { "Victim ID", "Victim Name", "Age", "Location", "Severity", "Status", "Team ID" }
            );

            Label note = new Label();
            note.Text = "High priority means severity level High. This monitor uses live victim records from the C++ linked list.";
            note.Location = new Point(35, 605);
            note.Size = new Size(1000, 30);
            note.ForeColor = muted;
            page.Controls.Add(note);

            Action refresh = () =>
            {
                try
                {
                    string output = BackendService.Execute("LIST_VICTIMS");
                    string[] lines = GetLines(output);
                    int pending = 0, high = 0, assigned = 0, rescued = 0;
                    grid.Rows.Clear();

                    foreach (string line in lines)
                    {
                        string[] fields = GetFields(line);
                        if (fields.Length < 8 || fields[0] != "VICTIM")
                            continue;

                        int severity = Convert.ToInt32(fields[5]);
                        string status = fields[6];

                        if (status == "Pending") pending++;
                        if (status == "Assigned") assigned++;
                        if (status == "Rescued") rescued++;
                        if (severity == 3 && status != "Rescued") high++;

                        string filter = Convert.ToString(filterBox.SelectedItem);
                        bool show = filter == "All Cases" ||
                                    filter == status ||
                                    (filter == "High Priority" && severity == 3 && status != "Rescued");

                        if (show)
                            AddVictimRow(grid, fields);
                    }

                    pendingValue.Text = pending.ToString();
                    highValue.Text = high.ToString();
                    assignedValue.Text = assigned.ToString();
                    rescuedValue.Text = rescued.ToString();

                    if (grid.Rows.Count == 0)
                        note.Text = "No records match the selected filter.";
                    else
                        note.Text = "Showing " + grid.Rows.Count + " matching record(s). High priority cases are highlighted in red.";
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            filterBox.SelectedIndexChanged += (sender, e) => refresh();
            refreshButton.Click += (sender, e) => refresh();
            refresh();

            page.ShowDialog(this);
        }

        private Label AddMonitorCard(Form page, string title, string value, int x, int y, Color accentColor)
        {
            Panel card = new Panel();
            card.Location = new Point(x, y);
            card.Size = new Size(220, 145);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            page.Controls.Add(card);

            Panel accent = new Panel();
            accent.Dock = DockStyle.Top;
            accent.Height = 5;
            accent.BackColor = accentColor;
            card.Controls.Add(accent);

            Label heading = new Label();
            heading.Text = title;
            heading.Location = new Point(16, 22);
            heading.Size = new Size(185, 25);
            heading.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            heading.ForeColor = muted;
            card.Controls.Add(heading);

            Label number = new Label();
            number.Text = value;
            number.Location = new Point(16, 58);
            number.Size = new Size(185, 60);
            number.Font = new Font("Segoe UI", 29, FontStyle.Bold);
            number.ForeColor = accentColor;
            card.Controls.Add(number);

            return number;
        }

        // ---------------- RESCUE OPERATIONS ----------------

        private void OpenRescueOperations()
        {
            Form page = CreatePage(
                "Rescue Operations",
                "Assign an available rescue team to a pending victim and complete the rescue."
            );

            AddFieldLabel(page, "Victim ID", 35, 145);
            TextBox idBox = AddTextBox(page, 155, 142, 150);

            Button assignButton = CreateButton("Assign Team", 180, 42, blue, Color.White);
            assignButton.Location = new Point(35, 195);
            page.Controls.Add(assignButton);

            Button completeButton = CreateButton("Complete Rescue", 180, 42, green, Color.White);
            completeButton.Location = new Point(225, 195);
            page.Controls.Add(completeButton);

            Button refreshButton = CreateButton("Refresh Records", 180, 38, Color.White, navy);
            refreshButton.Location = new Point(35, 255);
            refreshButton.FlatAppearance.BorderColor = Color.LightGray;
            page.Controls.Add(refreshButton);

            Label info = new Label();
            info.Location = new Point(35, 315);
            info.Size = new Size(340, 95);
            info.ForeColor = Color.Gray;
            info.Text = "1. Enter a pending victim ID.\n2. Assign an available team.\n3. Complete the rescue after the operation.";
            page.Controls.Add(info);

            DataGridView grid = CreateGrid(
                page, 420, 135, 650, 430,
                new string[] { "ID", "Name", "Location", "Severity", "Status", "Team" },
                new string[] { "Victim ID", "Name", "Location", "Severity", "Status", "Team ID" }
            );

            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0)
                    idBox.Text = Convert.ToString(grid.Rows[e.RowIndex].Cells[0].Value);
            };

            Action refresh = () =>
            {
                try
                {
                    LoadOperationVictims(grid);
                    RefreshDashboardStats();
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            assignButton.Click += (sender, e) =>
            {
                int id;
                if (!int.TryParse(idBox.Text, out id) || id <= 0)
                {
                    MessageBox.Show("Enter a valid victim ID.");
                    return;
                }

                try
                {
                    string result = BackendService.Execute("ASSIGN_TEAM|" + id);

                    if (result.StartsWith("OK|"))
                    {
                        MessageBox.Show(result.Substring(3), "Team Assigned");
                        refresh();
                    }
                    else
                    {
                        MessageBox.Show(result, "Cannot Assign Team");
                    }
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            completeButton.Click += (sender, e) =>
            {
                int id;
                if (!int.TryParse(idBox.Text, out id) || id <= 0)
                {
                    MessageBox.Show("Enter a valid victim ID.");
                    return;
                }

                if (MessageBox.Show(
                    "Are you sure you want to mark this victim as rescued?",
                    "Confirm Rescue Completion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                try
                {
                    string result = BackendService.Execute("COMPLETE_RESCUE|" + id);

                    if (result.StartsWith("OK|"))
                    {
                        MessageBox.Show(result.Substring(3), "Rescue Completed");
                        refresh();
                    }
                    else
                    {
                        MessageBox.Show(result, "Cannot Complete Rescue");
                    }
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            refreshButton.Click += (sender, e) => refresh();
            refresh();

            page.ShowDialog(this);
        }

        private void LoadOperationVictims(DataGridView grid)
        {
            string output = BackendService.Execute("LIST_VICTIMS");
            grid.Rows.Clear();

            foreach (string line in GetLines(output))
            {
                string[] fields = GetFields(line);

                if (fields.Length >= 8 && fields[0] == "VICTIM")
                {
                    int location = Convert.ToInt32(fields[4]);
                    string locationName = location >= 0 && location < locations.Length
                        ? locations[location] : "Unknown";

                    grid.Rows.Add(
                        fields[1],
                        fields[2],
                        locationName,
                        GetSeverityName(Convert.ToInt32(fields[5])),
                        fields[6],
                        fields[7] == "-1" ? "-" : fields[7]
                    );
                }
            }
        }

        // ---------------- BFS ROUTE FINDER ----------------

        private void OpenRouteFinder()
        {
            Form page = CreatePage(
                "Route Finder - Breadth First Search",
                "Choose a starting point and destination to find a route through the location graph."
            );

            AddFieldLabel(page, "Start Location", 55, 155);
            ComboBox startBox = AddComboBox(page, locations, 190, 152, 260);

            AddFieldLabel(page, "Destination", 55, 215);
            ComboBox destinationBox = AddComboBox(page, locations, 190, 212, 260);

            Button findButton = CreateButton("Find Route", 260, 48, blue, Color.White);
            findButton.Location = new Point(190, 285);
            page.Controls.Add(findButton);

            Panel resultPanel = new Panel();
            resultPanel.Location = new Point(520, 145);
            resultPanel.Size = new Size(530, 300);
            resultPanel.BackColor = Color.White;
            page.Controls.Add(resultPanel);

            Label resultHeading = new Label();
            resultHeading.Text = "ROUTE RESULT";
            resultHeading.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            resultHeading.ForeColor = navy;
            resultHeading.Location = new Point(25, 25);
            resultHeading.Size = new Size(450, 30);
            resultPanel.Controls.Add(resultHeading);

            Label resultText = new Label();
            resultText.Text = "Select locations and click Find Route.";
            resultText.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            resultText.ForeColor = blue;
            resultText.Location = new Point(25, 85);
            resultText.Size = new Size(470, 150);
            resultText.AutoSize = false;
            resultPanel.Controls.Add(resultText);

            Label algorithmNote = new Label();
            algorithmNote.Text = "Algorithm used: BFS (Breadth First Search) with a manual Queue and adjacency matrix.";
            algorithmNote.Location = new Point(55, 500);
            algorithmNote.Size = new Size(950, 55);
            algorithmNote.ForeColor = Color.Gray;
            page.Controls.Add(algorithmNote);

            findButton.Click += (sender, e) =>
            {
                try
                {
                    string command = "FIND_ROUTE|" +
                        startBox.SelectedIndex + "|" +
                        destinationBox.SelectedIndex;

                    string result = BackendService.Execute(command);

                    if (result.StartsWith("ROUTE|"))
                        resultText.Text = result.Substring(6);
                    else
                        resultText.Text = result;
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            page.ShowDialog(this);
        }

        // ---------------- OPERATION HISTORY ----------------

        private void OpenOperationHistory()
        {
            Form page = CreatePage(
                "Operation History",
                "View the latest recorded rescue system activities."
            );

            ListBox historyList = new ListBox();
            historyList.Location = new Point(35, 135);
            historyList.Size = new Size(1035, 420);
            historyList.Font = new Font("Segoe UI", 11);
            historyList.BackColor = Color.White;
            page.Controls.Add(historyList);

            Button refreshButton = CreateButton("Refresh History", 180, 42, blue, Color.White);
            refreshButton.Location = new Point(35, 580);
            page.Controls.Add(refreshButton);

            Label note = new Label();
            note.Text = "History records are stored using the Stack implemented in C++.";
            note.Location = new Point(245, 588);
            note.Size = new Size(650, 28);
            note.ForeColor = Color.Gray;
            page.Controls.Add(note);

            Action refresh = () =>
            {
                try
                {
                    historyList.Items.Clear();
                    string output = BackendService.Execute("HISTORY");

                    foreach (string line in GetLines(output))
                    {
                        string[] fields = GetFields(line);
                        if (fields.Length >= 2 && fields[0] == "HISTORY")
                            historyList.Items.Add("•  " + line.Substring(8));
                    }

                    if (historyList.Items.Count == 0)
                        historyList.Items.Add("No operation history available.");
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            refreshButton.Click += (sender, e) => refresh();
            refresh();

            page.ShowDialog(this);
        }

        // ---------------- STATISTICS ----------------

        private void OpenStatistics()
        {
            Form page = CreatePage(
                "System Statistics",
                "Live summary calculated from victim records stored by the C++ backend."
            );

            Label[] values = new Label[5];
            string[] titles =
            {
                "TOTAL VICTIMS",
                "PENDING",
                "ASSIGNED",
                "RESCUED",
                "REGISTERED TEAMS"
            };

            int[] xPositions = { 35, 245, 455, 665, 875 };

            for (int i = 0; i < titles.Length; i++)
            {
                Panel card = new Panel();
                card.Location = new Point(xPositions[i], 160);
                card.Size = new Size(185, 145);
                card.BackColor = Color.White;
                page.Controls.Add(card);

                Label title = new Label();
                title.Text = titles[i];
                title.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                title.ForeColor = Color.Gray;
                title.Location = new Point(12, 20);
                title.Size = new Size(160, 25);
                card.Controls.Add(title);

                values[i] = new Label();
                values[i].Text = "0";
                values[i].Font = new Font("Segoe UI", 28, FontStyle.Bold);
                values[i].ForeColor = blue;
                values[i].Location = new Point(12, 60);
                values[i].Size = new Size(160, 55);
                card.Controls.Add(values[i]);
            }

            Button refreshButton = CreateButton("Refresh Statistics", 200, 42, blue, Color.White);
            refreshButton.Location = new Point(35, 350);
            page.Controls.Add(refreshButton);

            Label explanation = new Label();
            explanation.Text = "Statistics are calculated by traversing the Victim Linked List in the C++ backend.";
            explanation.Location = new Point(35, 420);
            explanation.Size = new Size(900, 40);
            explanation.ForeColor = Color.Gray;
            page.Controls.Add(explanation);

            Action refresh = () =>
            {
                try
                {
                    string output = BackendService.Execute("STATS");
                    string[] fields = output.Split('|');

                    if (fields.Length >= 5 && fields[0] == "STATS")
                    {
                        values[0].Text = fields[1];
                        values[1].Text = fields[2];
                        values[2].Text = fields[3];
                        values[3].Text = fields[4];
                    }

                    values[4].Text = CountRecords("LIST_TEAMS", "TEAM").ToString();
                }
                catch (Exception ex)
                {
                    ShowBackendError(ex);
                }
            };

            refreshButton.Click += (sender, e) => refresh();
            refresh();

            page.ShowDialog(this);
        }

        // ---------------- DASHBOARD STATISTICS ----------------

        private void RefreshDashboardStats()
        {
            try
            {
                if (totalVictimsValue == null)
                    return;

                string output = BackendService.Execute("STATS");
                string[] fields = output.Split('|');

                if (fields.Length >= 5 && fields[0] == "STATS")
                {
                    totalVictimsValue.Text = fields[1];
                    pendingCasesValue.Text = fields[2];
                    assignedCasesValue.Text = fields[3];
                    rescuedCasesValue.Text = fields[4];
                }

                rescueTeamsValue.Text = CountRecords("LIST_TEAMS", "TEAM").ToString();
                if (lastUpdatedValue != null)
                    lastUpdatedValue.Text = "Last updated: " + DateTime.Now.ToString("dd MMM yyyy  |  hh:mm:ss tt");
            }
            catch (Exception ex)
            {
                totalVictimsValue.Text = "!";
                pendingCasesValue.Text = "!";
                assignedCasesValue.Text = "!";
                rescuedCasesValue.Text = "!";
                rescueTeamsValue.Text = "!";
            }
        }

        // ---------------- SIMPLE ID AND RECORD HELPERS ----------------

        private int GetNextID(string command, string recordType)
        {
            string output = BackendService.Execute(command);
            int highestID = 0;

            foreach (string line in GetLines(output))
            {
                string[] fields = GetFields(line);

                if (fields.Length > 1 && fields[0] == recordType)
                {
                    int id;
                    if (int.TryParse(fields[1], out id) && id > highestID)
                        highestID = id;
                }
            }

            return highestID + 1;
        }

        private int CountRecords(string command, string recordType)
        {
            string output = BackendService.Execute(command);
            int count = 0;

            foreach (string line in GetLines(output))
            {
                if (line.StartsWith(recordType + "|"))
                    count++;
            }

            return count;
        }
    }
}