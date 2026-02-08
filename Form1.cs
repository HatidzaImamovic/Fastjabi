using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace OnlineFoodOrderSystem
{
    public partial class FourthForm : Form
    {
        private string connectionString = "server=localhost; database=onlinefoodordersystem; user=hatidza; password=staticAnkestor;";
        private ComboBox comboBox1;
        private TextBox txtID;
        private Button btnLoad, btnUpdate;
        private Label lblStatus;
        private List<Control> dynamicControls = new List<Control>();
        private string primaryKeyColumn;

        public FourthForm()
        {
            InitializeComponent();
            InitializeComboBox();
            InitializeIDField();
            InitializeButtons();
            InitializeStatusLabel();
            InitializeTablePick();
        }

        private void InitializeComboBox()
        {
            comboBox1 = new ComboBox
            {
                Location = new Point(220, 20),
                Size = new Size(350, 30),
                Font = new Font("Impact", 16),
                ForeColor = Color.FromArgb(50, 76, 40),
                BackColor = Color.FromArgb(194, 209, 173),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            this.Controls.Add(comboBox1);
        }

        private void InitializeIDField()
        {
            txtID = new TextBox
            {
                Location = new Point(230, 110),
                Size = new Size(320, 30),
                Font = new Font("Impact", 12),
            };
            this.Controls.Add(txtID);
        }

        private void InitializeButtons()
        {
            btnLoad = new Button
            {
                Text = "Load",
                Location = new Point(600, 200),
                Size = new Size(150, 50),
                BackColor = Color.FromArgb(194, 209, 173),
                Font = new Font("Impact", 12),
                ForeColor = Color.FromArgb(50, 76, 40)
            };
            btnLoad.Click += BtnLoad_Click;
            this.Controls.Add(btnLoad);

            btnUpdate = new Button
            {
                Text = "Update",
                Location = new Point(600, 300),
                Size = new Size(150, 50),
                BackColor = Color.FromArgb(194, 209, 173),
                Font = new Font("Impact", 12),
                ForeColor = Color.FromArgb(50, 76, 40)
            };
            btnUpdate.Click += BtnUpdate_Click;
            this.Controls.Add(btnUpdate);
        }

        private void InitializeStatusLabel()
        {
            lblStatus = new Label
            {
                Location = new Point(270, 500),
                AutoSize = true,
                ForeColor = Color.Red
            };
            this.Controls.Add(lblStatus);
        }

        private void InitializeTablePick()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SHOW TABLES";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        comboBox1.Items.Clear();
                        while (reader.Read())
                        {
                            comboBox1.Items.Add(reader[0].ToString());
                        }
                        if (comboBox1.Items.Count > 0)
                            comboBox1.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tables: " + ex.Message);
            }
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string selectedTable = comboBox1.SelectedItem.ToString();
                LoadPrimaryKeyField(selectedTable);
            }
            ClearDynamicControls();
        }

        private void LoadPrimaryKeyField(string tableName)
        {
            primaryKeyColumn = null;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = $"SHOW KEYS FROM `{tableName}` WHERE Key_name = 'PRIMARY'";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            primaryKeyColumn = reader["Column_name"].ToString();
                        }
                    }
                }

                if (primaryKeyColumn != null)
                {
                    txtID.PlaceholderText = $"Enter {primaryKeyColumn}";
                }
                else
                {
                    lblStatus.Text = "No primary key found for this table.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading primary key: " + ex.Message);
            }
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || string.IsNullOrWhiteSpace(txtID.Text))
            {
                lblStatus.Text = "Please select a table and enter an ID.";
                return;
            }

            string tableName = comboBox1.SelectedItem.ToString();
            string idValue = txtID.Text.Trim();

            LoadRecord(tableName, idValue);
        }

        private void LoadRecord(string tableName, string idValue)
        {
            ClearDynamicControls();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    if (primaryKeyColumn == null)
                    {
                        lblStatus.Text = "No primary key found in the selected table.";
                        return;
                    }

                    string query = $"SELECT * FROM `{tableName}` WHERE `{primaryKeyColumn}` = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idValue);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int startY = 180;
                                int spacing = 45;
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string columnName = reader.GetName(i);
                                    if (tableName.Equals("order", StringComparison.OrdinalIgnoreCase) && columnName.ToLower().Contains("date"))
                                        continue;

                                    string columnValue = reader[i].ToString();

                                    Label lbl = new Label
                                    {
                                        Text = $"{columnName}:",
                                        Location = new Point(30, startY),
                                        Font = new Font("Impact", 12),
                                        ForeColor = Color.FromArgb(50, 76, 40),
                                        AutoSize = true
                                    };
                                    this.Controls.Add(lbl);
                                    dynamicControls.Add(lbl);

                                    TextBox txtBox = new TextBox
                                    {
                                        Text = columnValue,
                                        Location = new Point(280, startY),
                                        Size = new Size(250, 30),
                                        Font = new Font("Impact", 10),
                                        ReadOnly = columnName == primaryKeyColumn
                                    };
                                    this.Controls.Add(txtBox);
                                    dynamicControls.Add(txtBox);

                                    startY += spacing;
                                }
                                lblStatus.Text = "Record loaded.";
                            }
                            else
                            {
                                lblStatus.Text = "No record found with the given ID.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error loading record: " + ex.Message;
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || string.IsNullOrWhiteSpace(txtID.Text))
            {
                lblStatus.Text = "Please select a table and enter an ID.";
                return;
            }

            string tableName = comboBox1.SelectedItem.ToString();
            string idValue = txtID.Text.Trim();

            UpdateRecord(tableName, idValue);
        }

        private void UpdateRecord(string tableName, string idValue)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    if (primaryKeyColumn == null)
                    {
                        lblStatus.Text = "No primary key found in the selected table.";
                        return;
                    }

                    List<string> columns = new List<string>();
                    List<MySqlParameter> parameters = new List<MySqlParameter>();

                    for (int i = 0; i < dynamicControls.Count; i += 2)
                    {
                        Label lbl = (Label)dynamicControls[i];
                        TextBox txtBox = (TextBox)dynamicControls[i + 1];

                        string columnName = lbl.Text.TrimEnd(':');
                        if (columnName == primaryKeyColumn)
                            continue;

                        columns.Add($"`{columnName}` = @{columnName}");
                        parameters.Add(new MySqlParameter($"@{columnName}", txtBox.Text));
                    }

                    if (columns.Count == 0)
                    {
                        lblStatus.Text = "No columns to update.";
                        return;
                    }

                    string updateQuery = $"UPDATE `{tableName}` SET {string.Join(", ", columns)} WHERE `{primaryKeyColumn}` = @id";
                    using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.Add(param);
                        }
                        cmd.Parameters.AddWithValue("@id", idValue);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        lblStatus.Text = rowsAffected > 0 ? "Record updated successfully." : "No changes made.";
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error updating record: " + ex.Message;
            }
        }

        private void ClearDynamicControls()
        {
            foreach (Control ctrl in dynamicControls)
            {
                this.Controls.Remove(ctrl);
                ctrl.Dispose();
            }
            dynamicControls.Clear();
            lblStatus.Text = "";
        }
    }
}
