
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace p
{
    public partial class EquipmentCatalogue : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public EquipmentCatalogue()
        {
            InitializeComponent();

            // CONNECT BUTTON EVENTS

            btnRefreshCatalogue.Click -= btnRefreshCatalogue_Click;
            btnRefreshCatalogue.Click += btnRefreshCatalogue_Click;

            btnViewDetails.Click -= btnViewDetails_Click;
            btnViewDetails.Click += btnViewDetails_Click;

            btnAddToCart.Click -= btnAddToCart_Click;
            btnAddToCart.Click += btnAddToCart_Click;

            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            // CONNECT SEARCH AND FILTER EVENTS

            txtSearchEquipment.TextChanged -= txtSearchEquipment_TextChanged;
            txtSearchEquipment.TextChanged += txtSearchEquipment_TextChanged;

            cmbCategory.SelectedIndexChanged -= cmbCategory_SelectedIndexChanged;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            cmbAvailability.SelectedIndexChanged -= cmbAvailability_SelectedIndexChanged;
            cmbAvailability.SelectedIndexChanged += cmbAvailability_SelectedIndexChanged;

            // CONNECT DATAGRIDVIEW EVENTS

            equipmentCatalogueDataGridView.SelectionChanged +=
                equipmentCatalogueDataGridView_SelectionChanged;

            // SET BUTTON CURSOR

            btnBack.Cursor = Cursors.Hand;
            btnRefreshCatalogue.Cursor = Cursors.Hand;
            btnViewDetails.Cursor = Cursors.Hand;
            btnAddToCart.Cursor = Cursors.Hand;
        }

        //
        // FORM LOAD
        //

        private void EquipmentCatalogue_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                EquipmentCatalogueContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            cmbCategory.SelectedIndex = 0;

            cmbAvailability.SelectedIndex = 0;

            equipmentCatalogueDataGridView.AutoGenerateColumns = true;

            equipmentCatalogueDataGridView.ReadOnly = true;

            equipmentCatalogueDataGridView.MultiSelect = false;

            equipmentCatalogueDataGridView.AllowUserToAddRows = false;

            equipmentCatalogueDataGridView.AllowUserToDeleteRows = false;

            equipmentCatalogueDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            equipmentCatalogueDataGridView.RowHeadersVisible = false;

            equipmentCatalogueDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            equipmentCatalogueDataGridView.EnableHeadersVisualStyles = false;

            equipmentCatalogueDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            equipmentCatalogueDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            equipmentCatalogueDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            equipmentCatalogueDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            equipmentCatalogueDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            equipmentCatalogueDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            isLoading = false;

            LoadCounts();

            LoadData();

            UpdateButtons();
        }

        //
        // LOAD EQUIPMENT SUMMARY
        //

        private void LoadCounts()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT " +

                        "COUNT(*) AS TotalEquipment, " +

                        "SUM(CASE WHEN AssetStatus = 'Available' " +
                        "THEN 1 ELSE 0 END) AS AvailableUnits, " +

                        "SUM(CASE WHEN AssetStatus = 'Reserved' " +
                        "THEN 1 ELSE 0 END) AS ReservedUnits, " +

                        "SUM(CASE WHEN AssetStatus = 'Under Maintenance' " +
                        "THEN 1 ELSE 0 END) AS MaintenanceUnits " +

                        "FROM Assets";

                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lblTotalEquipmentCount.Text =
                            Convert.ToString(reader["TotalEquipment"]);

                        lblAvailableUnitsCount.Text =
                            reader["AvailableUnits"] == DBNull.Value
                            ? "0"
                            : reader["AvailableUnits"].ToString();

                        lblReservedUnitsCount.Text =
                            reader["ReservedUnits"] == DBNull.Value
                            ? "0"
                            : reader["ReservedUnits"].ToString();

                        lblUnderMaintenanceCount.Text =
                            reader["MaintenanceUnits"] == DBNull.Value
                            ? "0"
                            : reader["MaintenanceUnits"].ToString();
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load equipment summary.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // LOAD EQUIPMENT CATALOGUE
        //

        private void LoadData()
        {
            if (isLoading || Login.LoggedInRoleID != 3)
            {
                return;
            }

            try
            {
                isLoading = true;

                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT * FROM " +

                        "(SELECT " +

                        "E.EquipmentID, " +

                        "E.EquipmentName, " +

                        "C.CategoryName, " +

                        "E.Brand, " +

                        "E.Model, " +

                        "E.Description, " +

                        "COUNT(A.AssetID) AS TotalUnits, " +

                        "SUM(CASE WHEN A.AssetStatus = 'Available' " +
                        "THEN 1 ELSE 0 END) AS AvailableUnits, " +

                        "SUM(CASE WHEN A.AssetStatus = 'Reserved' " +
                        "THEN 1 ELSE 0 END) AS ReservedUnits, " +

                        "SUM(CASE WHEN A.AssetStatus = 'Under Maintenance' " +
                        "THEN 1 ELSE 0 END) AS MaintenanceUnits, " +

                        "CASE " +

                        "WHEN SUM(CASE WHEN A.AssetStatus = 'Available' " +
                        "THEN 1 ELSE 0 END) > 0 " +

                        "THEN 'Available' " +

                        "ELSE 'Unavailable' END AS Availability " +

                        "FROM Equipment E " +

                        "INNER JOIN Categories C " +
                        "ON E.CategoryID = C.CategoryID " +

                        "LEFT JOIN Assets A " +
                        "ON E.EquipmentID = A.EquipmentID " +

                        "WHERE E.IsActive = 1 " +

                        "GROUP BY " +

                        "E.EquipmentID, " +
                        "E.EquipmentName, " +
                        "C.CategoryName, " +
                        "E.Brand, " +
                        "E.Model, " +
                        "E.Description) AS EquipmentList " +

                        "WHERE " +

                        "(CAST(EquipmentID AS NVARCHAR(20)) LIKE @search " +

                        "OR EquipmentName LIKE @search " +

                        "OR ISNULL(Brand, '') LIKE @search " +

                        "OR ISNULL(Model, '') LIKE @search " +

                        "OR CategoryName LIKE @search)";

                    // CATEGORY FILTER

                    if (cmbCategory.Text != "All Categories")
                    {
                        query += " AND CategoryName = @category";
                    }

                    // AVAILABILITY FILTER

                    if (cmbAvailability.Text == "Available")
                    {
                        query += " AND AvailableUnits > 0";
                    }
                    else if (cmbAvailability.Text == "Unavailable")
                    {
                        query += " AND AvailableUnits = 0";
                    }

                    query += " ORDER BY EquipmentName ASC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@search",
                        "%" + txtSearchEquipment.Text.Trim() + "%");

                    if (cmbCategory.Text != "All Categories")
                    {
                        cmd.Parameters.AddWithValue(
                            "@category", cmbCategory.Text);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // SET DATAGRIDVIEW DATA SOURCE

                    equipmentCatalogueDataGridView.DataSource = null;

                    equipmentCatalogueDataGridView.DataSource = dt;

                    // SET COLUMN HEADERS

                    equipmentCatalogueDataGridView.Columns["EquipmentID"].HeaderText =
                        "Equipment ID";

                    equipmentCatalogueDataGridView.Columns["EquipmentName"].HeaderText =
                        "Equipment Name";

                    equipmentCatalogueDataGridView.Columns["CategoryName"].HeaderText =
                        "Category";

                    equipmentCatalogueDataGridView.Columns["Brand"].HeaderText =
                        "Brand";

                    equipmentCatalogueDataGridView.Columns["Model"].HeaderText =
                        "Model";

                    equipmentCatalogueDataGridView.Columns["Description"].HeaderText =
                        "Description";

                    equipmentCatalogueDataGridView.Columns["TotalUnits"].HeaderText =
                        "Total Units";

                    equipmentCatalogueDataGridView.Columns["AvailableUnits"].HeaderText =
                        "Available Units";

                    equipmentCatalogueDataGridView.Columns["ReservedUnits"].HeaderText =
                        "Reserved Units";

                    equipmentCatalogueDataGridView.Columns["MaintenanceUnits"].HeaderText =
                        "Under Maintenance";

                    equipmentCatalogueDataGridView.Columns["Availability"].HeaderText =
                        "Availability";

                    // SET COLUMN WIDTH

                    equipmentCatalogueDataGridView.Columns["EquipmentID"].FillWeight = 65;

                    equipmentCatalogueDataGridView.Columns["EquipmentName"].FillWeight = 115;

                    equipmentCatalogueDataGridView.Columns["CategoryName"].FillWeight = 100;

                    equipmentCatalogueDataGridView.Columns["Brand"].FillWeight = 75;

                    equipmentCatalogueDataGridView.Columns["Model"].FillWeight = 90;

                    equipmentCatalogueDataGridView.Columns["Description"].FillWeight = 140;

                    equipmentCatalogueDataGridView.Columns["TotalUnits"].FillWeight = 65;

                    equipmentCatalogueDataGridView.Columns["AvailableUnits"].FillWeight = 75;

                    equipmentCatalogueDataGridView.Columns["ReservedUnits"].FillWeight = 75;

                    equipmentCatalogueDataGridView.Columns["MaintenanceUnits"].FillWeight = 90;

                    equipmentCatalogueDataGridView.Columns["Availability"].FillWeight = 85;

                    // SET ROW HEIGHT

                    equipmentCatalogueDataGridView.RowTemplate.Height = 34;

                    // SELECT FIRST ROW

                    if (equipmentCatalogueDataGridView.Rows.Count > 0)
                    {
                        equipmentCatalogueDataGridView.ClearSelection();

                        equipmentCatalogueDataGridView.Rows[0].Selected = true;

                        equipmentCatalogueDataGridView.CurrentCell =
                            equipmentCatalogueDataGridView.Rows[0]
                            .Cells["EquipmentID"];
                    }
                    else
                    {
                        equipmentCatalogueDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load equipment catalogue.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                isLoading = false;

                UpdateButtons();
            }
        }

        //
        // SEARCH EQUIPMENT
        //

        private void txtSearchEquipment_TextChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER EQUIPMENT CATEGORY
        //

        private void cmbCategory_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // FILTER EQUIPMENT AVAILABILITY
        //

        private void cmbAvailability_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadData();
        }

        //
        // REFRESH EQUIPMENT CATALOGUE
        //

        private void btnRefreshCatalogue_Click(
            object sender, EventArgs e)
        {
            isLoading = true;

            txtSearchEquipment.Clear();

            cmbCategory.SelectedIndex = 0;

            cmbAvailability.SelectedIndex = 0;

            isLoading = false;

            LoadCounts();

            LoadData();
        }

        //
        // GET SELECTED EQUIPMENT
        //

        private DataRow GetSelectedEquipment()
        {
            if (equipmentCatalogueDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select an equipment first.");

                return null;
            }

            DataRowView row =
                equipmentCatalogueDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Unable to read selected equipment.");

                return null;
            }

            return row.Row;
        }

        //
        // UPDATE BUTTON STATUS
        //

        private void UpdateButtons()
        {
            btnViewDetails.Enabled = false;

            btnAddToCart.Enabled = false;

            DataRow row = GetSelectedRow();

            if (row == null)
            {
                return;
            }

            btnViewDetails.Enabled = true;

            int availableUnits =
                Convert.ToInt32(row["AvailableUnits"]);

            if (availableUnits > 0)
            {
                btnAddToCart.Enabled = true;
            }
        }

        private DataRow GetSelectedRow()
        {
            if (equipmentCatalogueDataGridView.CurrentRow == null)
            {
                return null;
            }

            DataRowView row =
                equipmentCatalogueDataGridView.CurrentRow.DataBoundItem
                as DataRowView;

            return row == null ? null : row.Row;
        }

        private void equipmentCatalogueDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // VIEW EQUIPMENT DETAILS
        //

        private void btnViewDetails_Click(
            object sender, EventArgs e)
        {
            DataRow row = GetSelectedEquipment();

            if (row == null)
            {
                return;
            }

            string details =

                "Equipment ID: " + row["EquipmentID"] + "\n\n" +

                "Equipment Name: " + row["EquipmentName"] + "\n\n" +

                "Category: " + row["CategoryName"] + "\n\n" +

                "Brand: " + row["Brand"] + "\n\n" +

                "Model: " + row["Model"] + "\n\n" +

                "Description: " + row["Description"] + "\n\n" +

                "Total Units: " + row["TotalUnits"] + "\n\n" +

                "Available Units: " + row["AvailableUnits"] + "\n\n" +

                "Reserved Units: " + row["ReservedUnits"] + "\n\n" +

                "Under Maintenance: " + row["MaintenanceUnits"] + "\n\n" +

                "Availability: " + row["Availability"];

            MessageBox.Show(
                details,
                "Equipment Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //
        // ADD EQUIPMENT TO CART
        //

        private void btnAddToCart_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Only borrowers can add equipment to cart.");

                return;
            }

            DataRow row = GetSelectedEquipment();

            if (row == null)
            {
                return;
            }

            int equipmentID =
                Convert.ToInt32(row["EquipmentID"]);

            string equipmentName =
                Convert.ToString(row["EquipmentName"]);

            int borrowerID = Login.LoggedInUserID;

            DialogResult result = MessageBox.Show(
                "Add this equipment to your cart?\n\n" +

                "Equipment: " + equipmentName + "\n\n" +

                "Available Units: " + row["AvailableUnits"] + "\n\n" +

                "Quantity: 1",

                "Confirm Add to Cart",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            AddEquipmentToCart(
                borrowerID,
                equipmentID,
                equipmentName);
        }

        //
        // PROCESS ADD TO CART
        //

        private void AddEquipmentToCart(
            int borrowerID,
            int equipmentID,
            string equipmentName)
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction =
                        con.BeginTransaction();

                    try
                    {
                        // CHECK AVAILABLE EQUIPMENT

                        SqlCommand stockCommand = new SqlCommand(
                            "SELECT COUNT(*) " +

                            "FROM Assets WITH (UPDLOCK, HOLDLOCK) " +

                            "WHERE EquipmentID = @equipmentID " +

                            "AND AssetStatus = 'Available'",

                            con, transaction);

                        stockCommand.Parameters.AddWithValue(
                            "@equipmentID", equipmentID);

                        int availableStock =
                            Convert.ToInt32(stockCommand.ExecuteScalar());

                        if (availableStock <= 0)
                        {
                            throw new Exception(
                                "This equipment is currently unavailable.");
                        }

                        // CHECK EXISTING CART ITEM

                        SqlCommand checkCart = new SqlCommand(
                            "SELECT TOP 1 CartItemID, Quantity " +

                            "FROM CartItems WITH (UPDLOCK, HOLDLOCK) " +

                            "WHERE BorrowerID = @borrowerID " +

                            "AND EquipmentID = @equipmentID " +

                            "ORDER BY CartItemID",

                            con, transaction);

                        checkCart.Parameters.AddWithValue(
                            "@borrowerID", borrowerID);

                        checkCart.Parameters.AddWithValue(
                            "@equipmentID", equipmentID);

                        object cartID = null;

                        int currentQuantity = 0;

                        using (SqlDataReader reader =
                            checkCart.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cartID = reader["CartItemID"];

                                currentQuantity =
                                    Convert.ToInt32(reader["Quantity"]);
                            }
                        }

                        if (currentQuantity + 1 > availableStock)
                        {
                            throw new Exception(
                                "Cart quantity cannot exceed available stock.\n\n" +

                                "Available Units: " + availableStock + "\n" +

                                "Current Cart Quantity: " + currentQuantity);
                        }

                        if (cartID != null)
                        {
                            // UPDATE EXISTING CART ITEM

                            SqlCommand updateCart = new SqlCommand(
                                "UPDATE CartItems " +

                                "SET Quantity = Quantity + 1, " +

                                "AddedAt = SYSDATETIME() " +

                                "WHERE CartItemID = @cartID " +

                                "AND BorrowerID = @borrowerID",

                                con, transaction);

                            updateCart.Parameters.AddWithValue(
                                "@cartID", Convert.ToInt32(cartID));

                            updateCart.Parameters.AddWithValue(
                                "@borrowerID", borrowerID);

                            updateCart.ExecuteNonQuery();
                        }
                        else
                        {
                            // INSERT NEW CART ITEM

                            SqlCommand insertCart = new SqlCommand(
                                "INSERT INTO CartItems " +

                                "(BorrowerID, EquipmentID, Quantity, AddedAt) " +

                                "VALUES " +

                                "(@borrowerID, @equipmentID, 1, SYSDATETIME())",

                                con, transaction);

                            insertCart.Parameters.AddWithValue(
                                "@borrowerID", borrowerID);

                            insertCart.Parameters.AddWithValue(
                                "@equipmentID", equipmentID);

                            insertCart.ExecuteNonQuery();
                        }

                        // COMMIT TRANSACTION

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                MessageBox.Show(
                    equipmentName +
                    " has been added to your cart successfully.",

                    "Added to Cart",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add equipment to cart.\n\n" + ex.Message,
                    "Cart Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // BACK TO BORROWER DASHBOARD
        //

        private void btnBack_Click(object sender, EventArgs e)
        {
            BorrowerDashboard dashboard =
                new BorrowerDashboard();

            dashboard.Show();

            this.Hide();
        }
    }
}
