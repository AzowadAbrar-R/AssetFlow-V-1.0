
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace p
{
    public partial class MyCart : Form
    {
        string connectionString = "Data Source=DESKTOP-613IGL7\\SQLEXPRESS2025;Initial Catalog=AssetFlowDB;User ID=sa;Password=YOUR_SQL_PASSWORD;";

        private bool isLoading = false;

        public MyCart()
        {
            InitializeComponent();

            // CONNECT BUTTON EVENTS

            btnRemoveSelected.Click -= btnRemoveSelected_Click;
            btnRemoveSelected.Click += btnRemoveSelected_Click;

            btnClearCart.Click -= btnClearCart_Click;
            btnClearCart.Click += btnClearCart_Click;

            btnSubmitBorrowRequest.Click -= btnSubmitBorrowRequest_Click;
            btnSubmitBorrowRequest.Click += btnSubmitBorrowRequest_Click;

            // CONNECT DATAGRIDVIEW EVENTS

            cartDataGridView.SelectionChanged -=
                cartDataGridView_SelectionChanged;

            cartDataGridView.SelectionChanged +=
                cartDataGridView_SelectionChanged;

            // CONNECT DATE EVENTS

            dtpCollectionDate.ValueChanged -=
                dtpCollectionDate_ValueChanged;

            dtpCollectionDate.ValueChanged +=
                dtpCollectionDate_ValueChanged;

            // SET BUTTON CURSOR

            btnBack.Cursor = Cursors.Hand;
            btnRemoveSelected.Cursor = Cursors.Hand;
            btnClearCart.Cursor = Cursors.Hand;
            btnSubmitBorrowRequest.Cursor = Cursors.Hand;
        }

        //
        // FORM LOAD
        //

        private void MyCart_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                MyCartContentPanel.Enabled = false;

                return;
            }

            isLoading = true;

            // SET COLLECTION DATE

            dtpCollectionDate.MinDate = DateTime.Today;

            dtpCollectionDate.Value = DateTime.Today;

            // SET PROPOSED RETURN DATE

            dtpProposedReturnDate.MinDate =
                DateTime.Today.AddDays(1);

            dtpProposedReturnDate.Value =
                DateTime.Today.AddDays(7);

            // SET DATAGRIDVIEW

            cartDataGridView.AutoGenerateColumns = false;

            cartDataGridView.ReadOnly = true;

            cartDataGridView.MultiSelect = false;

            cartDataGridView.AllowUserToAddRows = false;

            cartDataGridView.AllowUserToDeleteRows = false;

            cartDataGridView.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            cartDataGridView.RowHeadersVisible = false;

            cartDataGridView.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            cartDataGridView.EnableHeadersVisualStyles = false;

            cartDataGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(40, 52, 77);

            cartDataGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            cartDataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(40, 52, 77);

            cartDataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            cartDataGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(36, 90, 154);

            cartDataGridView.DefaultCellStyle.SelectionForeColor =
                Color.White;

            // ADD HIDDEN CART ITEM ID COLUMN

            if (!cartDataGridView.Columns.Contains("colCartItemID"))
            {
                DataGridViewTextBoxColumn idColumn =
                    new DataGridViewTextBoxColumn();

                idColumn.Name = "colCartItemID";

                idColumn.DataPropertyName = "CartItemID";

                idColumn.Visible = false;

                cartDataGridView.Columns.Add(idColumn);
            }

            isLoading = false;

            LoadCart();

            UpdateButtons();
        }

        //
        // LOAD BORROWER CART
        //

        private void LoadCart()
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
                        "SELECT " +

                        "C.CartItemID, " +

                        "E.EquipmentName, " +

                        "CAT.CategoryName, " +

                        "ISNULL(E.Model, '') AS Model, " +

                        "C.Quantity, " +

                        "(SELECT COUNT(*) " +
                        "FROM Assets A " +
                        "WHERE A.EquipmentID = C.EquipmentID " +
                        "AND A.AssetStatus = 'Available') " +
                        "AS AvailableUnits " +

                        "FROM CartItems C " +

                        "INNER JOIN Equipment E " +
                        "ON C.EquipmentID = E.EquipmentID " +

                        "INNER JOIN Categories CAT " +
                        "ON E.CategoryID = CAT.CategoryID " +

                        "WHERE C.BorrowerID = @borrowerID " +

                        "ORDER BY C.CartItemID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    // SET DATAGRIDVIEW DATA SOURCE

                    cartDataGridView.DataSource = null;

                    colEquipmentName.DataPropertyName = "EquipmentName";

                    colCategory.DataPropertyName = "CategoryName";

                    colModel.DataPropertyName = "Model";

                    colAvailableUnits.DataPropertyName = "AvailableUnits";

                    colQuantity.DataPropertyName = "Quantity";

                    cartDataGridView.DataSource = dt;

                    // SET COLUMN HEADERS

                    colEquipmentName.HeaderText = "Equipment Name";

                    colCategory.HeaderText = "Category";

                    colModel.HeaderText = "Model";

                    colAvailableUnits.HeaderText = "Available Units";

                    colQuantity.HeaderText = "Quantity";

                    // SET EMPTY CART MESSAGE

                    bool isEmpty = dt.Rows.Count == 0;

                    lblEmptyCartHint.Visible = isEmpty;

                    lblCartItemCount.Text =
                        "Items: " + dt.Rows.Count;

                    if (isEmpty)
                    {
                        lblEmptyCartHint.BringToFront();
                    }

                    // SELECT FIRST ROW

                    if (cartDataGridView.Rows.Count > 0)
                    {
                        cartDataGridView.ClearSelection();

                        cartDataGridView.Rows[0].Selected = true;

                        cartDataGridView.CurrentCell =
                            cartDataGridView.Rows[0]
                            .Cells["colEquipmentName"];
                    }
                    else
                    {
                        cartDataGridView.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load cart items.\n\n" + ex.Message,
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
        // GET SELECTED CART ITEM
        //

        private int GetSelectedCartItemID()
        {
            if (cartDataGridView.CurrentRow == null)
            {
                MessageBox.Show("Please select a cart item.");

                return -1;
            }

            object value =
                cartDataGridView.CurrentRow.Cells["colCartItemID"].Value;

            if (value == null || value == DBNull.Value)
            {
                MessageBox.Show("Unable to identify selected cart item.");

                return -1;
            }

            return Convert.ToInt32(value);
        }

        //
        // UPDATE BUTTON STATUS
        //

        private void UpdateButtons()
        {
            bool hasItems =
                cartDataGridView.Rows.Count > 0;

            btnRemoveSelected.Enabled =
                hasItems &&
                cartDataGridView.CurrentRow != null;

            btnClearCart.Enabled = hasItems;

            btnSubmitBorrowRequest.Enabled = hasItems;
        }

        private void cartDataGridView_SelectionChanged(
            object sender, EventArgs e)
        {
            UpdateButtons();
        }

        //
        // REMOVE SELECTED CART ITEM
        //

        private void btnRemoveSelected_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            int cartItemID = GetSelectedCartItemID();

            if (cartItemID < 0)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this equipment from your cart?",

                "Remove Cart Item",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "DELETE FROM CartItems " +

                        "WHERE CartItemID = @cartItemID " +

                        "AND BorrowerID = @borrowerID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@cartItemID", cartItemID);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    int affected = cmd.ExecuteNonQuery();

                    if (affected == 1)
                    {
                        MessageBox.Show(
                            "Cart item removed successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Cart item could not be removed.");

                        return;
                    }
                }

                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to remove cart item.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // CLEAR BORROWER CART
        //

        private void btnClearCart_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            if (cartDataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Your cart is already empty.");

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove all items from your cart?",

                "Clear Cart",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "DELETE FROM CartItems " +

                        "WHERE BorrowerID = @borrowerID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@borrowerID", Login.LoggedInUserID);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Your cart has been cleared successfully.",
                    "Cart Cleared",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to clear cart.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //
        // UPDATE PROPOSED RETURN DATE
        //

        private void dtpCollectionDate_ValueChanged(
            object sender, EventArgs e)
        {
            DateTime minimumReturnDate =
                dtpCollectionDate.Value.Date.AddDays(1);

            dtpProposedReturnDate.MinDate =
                minimumReturnDate;

            if (dtpProposedReturnDate.Value.Date <
                minimumReturnDate)
            {
                dtpProposedReturnDate.Value =
                    minimumReturnDate;
            }
        }

        //
        // VALIDATE BORROWING DETAILS
        //

        private bool ValidateBorrowingDetails()
        {
            if (cartDataGridView.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Your cart is empty. Please add equipment first.");

                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBorrowingPurpose.Text))
            {
                MessageBox.Show(
                    "Please enter your borrowing purpose.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtBorrowingPurpose.Focus();

                return false;
            }

            if (dtpCollectionDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show(
                    "Collection date cannot be in the past.");

                return false;
            }

            if (dtpProposedReturnDate.Value.Date <=
                dtpCollectionDate.Value.Date)
            {
                MessageBox.Show(
                    "Proposed return date must be after collection date.");

                return false;
            }

            return true;
        }

        //
        // SUBMIT BORROW REQUEST
        //

        private void btnSubmitBorrowRequest_Click(
            object sender, EventArgs e)
        {
            if (Login.LoggedInRoleID != 3)
            {
                MessageBox.Show("Access denied.");

                return;
            }

            if (!ValidateBorrowingDetails())
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to submit this borrowing request?\n\n" +

                "Total Equipment Items: " +
                cartDataGridView.Rows.Count + "\n\n" +

                "Collection Date: " +
                dtpCollectionDate.Value.ToString("dd MMM yyyy") + "\n\n" +

                "Proposed Return Date: " +
                dtpProposedReturnDate.Value.ToString("dd MMM yyyy"),

                "Confirm Borrow Request",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            SubmitBorrowRequest();
        }

        //
        // PROCESS BORROW REQUEST
        //

        private void SubmitBorrowRequest()
        {
            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    SqlTransaction transaction =
                        con.BeginTransaction(
                            System.Data.IsolationLevel.Serializable);

                    try
                    {
                        // LOAD CURRENT CART ITEMS

                        string cartQuery =
                            "SELECT " +

                            "EquipmentID, " +

                            "Quantity " +

                            "FROM CartItems WITH (UPDLOCK, HOLDLOCK) " +

                            "WHERE BorrowerID = @borrowerID";

                        SqlCommand cartCommand =
                            new SqlCommand(cartQuery, con, transaction);

                        cartCommand.Parameters.AddWithValue(
                            "@borrowerID", Login.LoggedInUserID);

                        DataTable cartTable = new DataTable();

                        using (SqlDataAdapter da =
                            new SqlDataAdapter(cartCommand))
                        {
                            da.Fill(cartTable);
                        }

                        if (cartTable.Rows.Count == 0)
                        {
                            throw new Exception(
                                "Your cart is empty.");
                        }

                        // CHECK AVAILABLE STOCK

                        foreach (DataRow cartRow in cartTable.Rows)
                        {
                            int equipmentID =
                                Convert.ToInt32(cartRow["EquipmentID"]);

                            int requestedQuantity =
                                Convert.ToInt32(cartRow["Quantity"]);

                            SqlCommand stockCommand =
                                new SqlCommand(
                                    "SELECT COUNT(*) " +

                                    "FROM Assets WITH (UPDLOCK, HOLDLOCK) " +

                                    "WHERE EquipmentID = @equipmentID " +

                                    "AND AssetStatus = 'Available'",

                                    con, transaction);

                            stockCommand.Parameters.AddWithValue(
                                "@equipmentID", equipmentID);

                            int availableStock =
                                Convert.ToInt32(
                                    stockCommand.ExecuteScalar());

                            if (requestedQuantity > availableStock)
                            {
                                throw new Exception(
                                    "Requested quantity exceeds available stock.\n\n" +

                                    "Equipment ID: " + equipmentID + "\n" +

                                    "Requested Quantity: " +
                                    requestedQuantity + "\n" +

                                    "Available Units: " + availableStock);
                            }
                        }

                        // CREATE BORROW REQUEST

                        string requestQuery =
                            "INSERT INTO BorrowRequests " +

                            "(BorrowerID, RequestDate, " +

                            "ExpectedBorrowDate, ExpectedReturnDate, " +

                            "Purpose, RequestStatus) " +

                            "OUTPUT INSERTED.RequestID " +

                            "VALUES " +

                            "(@borrowerID, SYSDATETIME(), " +

                            "@borrowDate, @returnDate, " +

                            "@purpose, 'Pending')";

                        SqlCommand requestCommand =
                            new SqlCommand(
                                requestQuery, con, transaction);

                        requestCommand.Parameters.AddWithValue(
                            "@borrowerID", Login.LoggedInUserID);

                        requestCommand.Parameters.AddWithValue(
                            "@borrowDate",
                            dtpCollectionDate.Value.Date);

                        requestCommand.Parameters.AddWithValue(
                            "@returnDate",
                            dtpProposedReturnDate.Value.Date);

                        requestCommand.Parameters.AddWithValue(
                            "@purpose",
                            txtBorrowingPurpose.Text.Trim());

                        int requestID =
                            Convert.ToInt32(
                                requestCommand.ExecuteScalar());

                        // INSERT BORROW REQUEST ITEMS

                        foreach (DataRow cartRow in cartTable.Rows)
                        {
                            int equipmentID =
                                Convert.ToInt32(cartRow["EquipmentID"]);

                            int quantity =
                                Convert.ToInt32(cartRow["Quantity"]);

                            SqlCommand itemCommand =
                                new SqlCommand(
                                    "INSERT INTO BorrowRequestItems " +

                                    "(RequestID, EquipmentID, " +

                                    "RequestedQuantity) " +

                                    "VALUES " +

                                    "(@requestID, @equipmentID, @quantity)",

                                    con, transaction);

                            itemCommand.Parameters.AddWithValue(
                                "@requestID", requestID);

                            itemCommand.Parameters.AddWithValue(
                                "@equipmentID", equipmentID);

                            itemCommand.Parameters.AddWithValue(
                                "@quantity", quantity);

                            itemCommand.ExecuteNonQuery();
                        }

                        // CLEAR BORROWER CART

                        SqlCommand clearCartCommand =
                            new SqlCommand(
                                "DELETE FROM CartItems " +

                                "WHERE BorrowerID = @borrowerID",

                                con, transaction);

                        clearCartCommand.Parameters.AddWithValue(
                            "@borrowerID", Login.LoggedInUserID);

                        clearCartCommand.ExecuteNonQuery();

                        // COMMIT TRANSACTION

                        transaction.Commit();

                        MessageBox.Show(
                            "Borrow Request Submitted Successfully!\n\n" +

                            "Request ID: " + requestID + "\n\n" +

                            "Total Equipment Items: " +
                            cartTable.Rows.Count + "\n\n" +

                            "Request Status: Pending\n\n" +

                            "Your request is waiting for Equipment Officer approval.",

                            "Request Submitted",

                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }

                // RESET FORM

                txtBorrowingPurpose.Clear();

                dtpCollectionDate.Value = DateTime.Today;

                dtpProposedReturnDate.Value =
                    DateTime.Today.AddDays(7);

                LoadCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit borrow request.\n\n" + ex.Message,
                    "Request Failed",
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
