namespace StroyMarket;

// Bu fayl bütün controlları (düymə, textbox, cədvəl və s.) və onların event bağlantılarını saxlayır.
// Proqramın məntiqi MainForm.cs faylındadır.
partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Köməkçi metodlar (control yaratmaq üçün)

    private static Label Lbl(string text, int x, int y, int w = 110) => new Label
    {
        Text = text,
        Location = new Point(x, y),
        Size = new Size(w, 20),
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static NumericUpDown Nud(int x, int y, int w, int decimals = 2) => new NumericUpDown
    {
        Location = new Point(x, y),
        Size = new Size(w, 25),
        DecimalPlaces = decimals,
        Minimum = 0,
        Maximum = 100000000m,
        ThousandsSeparator = true,
        TextAlign = HorizontalAlignment.Right
    };

    private static Button Btn(string text, int x, int y, int w, int h = 30) => new Button
    {
        Text = text,
        Location = new Point(x, y),
        Size = new Size(w, h),
        UseVisualStyleBackColor = true
    };

    private static void StyleGrid(DataGridView g)
    {
        g.Dock = DockStyle.Fill;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.ReadOnly = true;
        g.MultiSelect = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoGenerateColumns = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        g.RowHeadersVisible = false;
        g.BackgroundColor = Color.White;
        g.BorderStyle = BorderStyle.FixedSingle;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        g.EnableHeadersVisualStyles = true;
    }

    private static DataGridViewTextBoxColumn Col(string name, string header, string prop,
        float weight = 100, string format = null, bool right = false)
    {
        var c = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = prop,
            FillWeight = weight,
            ReadOnly = true
        };
        if (format != null) c.DefaultCellStyle.Format = format;
        if (right) c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        return c;
    }

    #endregion

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        SuspendLayout();

        // ============================== TAB CONTROL ==============================
        tabMain = new TabControl { Dock = DockStyle.Fill };
        tabAnbar = new TabPage("  Anbar  ") { Padding = new Padding(6) };
        tabSatis = new TabPage("  Satış  ") { Padding = new Padding(6) };
        tabTarix = new TabPage("  Satış tarixçəsi  ") { Padding = new Padding(6) };
        tabMain.TabPages.AddRange(new TabPage[] { tabAnbar, tabSatis, tabTarix });
        tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;

        // ============================== ANBAR TAB ==============================
        // --- axtarış paneli
        pnlSearch = new Panel { Dock = DockStyle.Top, Height = 40 };
        txtSearch = new TextBox
        {
            Location = new Point(70, 8),
            Width = 260,
            PlaceholderText = "Ad və ya kateqoriya üzrə..."
        };
        chkLowStock = new CheckBox
        {
            Text = "Yalnız azalan mallar",
            Location = new Point(350, 10),
            AutoSize = true
        };
        txtSearch.TextChanged += FilterChanged;
        chkLowStock.CheckedChanged += FilterChanged;
        pnlSearch.Controls.Add(Lbl("Axtarış:", 0, 10, 65));
        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Controls.Add(chkLowStock);

        // --- statistika paneli
        pnlStats = new Panel { Dock = DockStyle.Bottom, Height = 30 };
        lblStats = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        pnlStats.Controls.Add(lblStats);

        // --- məhsullar cədvəli
        dgvProducts = new DataGridView();
        StyleGrid(dgvProducts);
        dgvProducts.Columns.AddRange(new DataGridViewColumn[]
        {
            Col("colPId", "№", "Id", 35),
            Col("colPName", "Məhsulun adı", "Name", 200),
            Col("colPCat", "Kateqoriya", "Category", 110),
            Col("colPUnit", "Vahid", "Unit", 50),
            Col("colPQty", "Qalıq", "Quantity", 70, "N2", true),
            Col("colPBuy", "Alış qiyməti", "PurchasePrice", 80, "N2", true),
            Col("colPSell", "Satış qiyməti", "SalePrice", 80, "N2", true),
            Col("colPMin", "Min. qalıq", "MinStock", 70, "N2", true)
        });
        dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
        dgvProducts.CellFormatting += dgvProducts_CellFormatting;

        // --- sağ panel: məhsul məlumatları
        pnlEdit = new Panel { Dock = DockStyle.Right, Width = 300 };

        grpProduct = new GroupBox
        {
            Text = "Məhsul məlumatları",
            Location = new Point(8, 4),
            Size = new Size(284, 340)
        };
        int Y(int row) => 28 + row * 32;

        txtName = new TextBox { Location = new Point(125, Y(0)), Size = new Size(145, 25) };
        cmbCategory = new ComboBox { Location = new Point(125, Y(1)), Size = new Size(145, 25), DropDownStyle = ComboBoxStyle.DropDown };
        cmbUnit = new ComboBox { Location = new Point(125, Y(2)), Size = new Size(145, 25), DropDownStyle = ComboBoxStyle.DropDown };
        cmbUnit.Items.AddRange(new object[] { "ədəd", "kq", "ton", "m", "m²", "m³", "torba", "vedrə", "litr", "paket", "rulon" });
        nudQuantity = Nud(125, Y(3), 145);
        nudPurchasePrice = Nud(125, Y(4), 145);
        nudSalePrice = Nud(125, Y(5), 145);
        nudMinStock = Nud(125, Y(6), 145);

        btnAdd = Btn("Əlavə et", 10, 260, 125);
        btnUpdate = Btn("Yenilə", 145, 260, 125);
        btnDelete = Btn("Sil", 10, 296, 125);
        btnClear = Btn("Təmizlə", 145, 296, 125);
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnClear.Click += btnClear_Click;

        grpProduct.Controls.AddRange(new Control[]
        {
            Lbl("Ad:", 10, Y(0) + 3),
            Lbl("Kateqoriya:", 10, Y(1) + 3),
            Lbl("Ölçü vahidi:", 10, Y(2) + 3),
            Lbl("Miqdar:", 10, Y(3) + 3),
            Lbl("Alış qiyməti:", 10, Y(4) + 3),
            Lbl("Satış qiyməti:", 10, Y(5) + 3),
            Lbl("Minimum qalıq:", 10, Y(6) + 3),
            txtName, cmbCategory, cmbUnit, nudQuantity, nudPurchasePrice, nudSalePrice, nudMinStock,
            btnAdd, btnUpdate, btnDelete, btnClear
        });

        // --- sağ panel: anbara mal daxil etmə
        grpReceive = new GroupBox
        {
            Text = "Anbara mal daxil etmə",
            Location = new Point(8, 352),
            Size = new Size(284, 110)
        };
        nudReceive = Nud(125, 29, 145);
        btnReceive = Btn("Seçilmiş məhsula daxil et", 10, 66, 260);
        btnReceive.Click += btnReceive_Click;
        grpReceive.Controls.AddRange(new Control[] { Lbl("Daxil olan miqdar:", 10, 32, 112), nudReceive, btnReceive });

        pnlEdit.Controls.Add(grpProduct);
        pnlEdit.Controls.Add(grpReceive);

        tabAnbar.Controls.Add(dgvProducts);   // Fill əvvəl əlavə olunur
        tabAnbar.Controls.Add(pnlEdit);
        tabAnbar.Controls.Add(pnlStats);
        tabAnbar.Controls.Add(pnlSearch);

        // ============================== SATIŞ TAB ==============================
        grpSale = new GroupBox { Text = "Yeni satış", Dock = DockStyle.Top, Height = 112 };
        txtCustomer = new TextBox
        {
            Location = new Point(80, 28),
            Size = new Size(220, 25),
            PlaceholderText = "Nağd müştəri"
        };
        cmbProduct = new ComboBox
        {
            Location = new Point(385, 28),
            Size = new Size(330, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbProduct.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;

        nudSaleQty = Nud(80, 68, 90);
        nudSaleQty.Minimum = 0.01m;
        nudSaleQty.Value = 1;
        nudSaleUnitPrice = Nud(250, 68, 100);
        lblAvailable = new Label
        {
            Location = new Point(365, 71),
            Size = new Size(200, 20),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "Anbarda: —"
        };
        btnAddToCart = Btn("Səbətə əlavə et", 570, 66, 145, 32);
        btnAddToCart.Click += btnAddToCart_Click;

        grpSale.Controls.AddRange(new Control[]
        {
            Lbl("Müştəri:", 10, 31, 65), txtCustomer,
            Lbl("Məhsul:", 320, 31, 60), cmbProduct,
            Lbl("Miqdar:", 10, 71, 65), nudSaleQty,
            Lbl("Qiymət:", 190, 71, 55), nudSaleUnitPrice,
            lblAvailable, btnAddToCart
        });

        dgvCart = new DataGridView();
        StyleGrid(dgvCart);
        dgvCart.Columns.AddRange(new DataGridViewColumn[]
        {
            Col("colCName", "Məhsul", "ProductName", 220),
            Col("colCUnit", "Vahid", "Unit", 50),
            Col("colCQty", "Miqdar", "Quantity", 70, "N2", true),
            Col("colCPrice", "Qiymət", "UnitPrice", 80, "N2", true),
            Col("colCTotal", "Cəmi", "Total", 90, "N2", true)
        });

        pnlCartBottom = new Panel { Dock = DockStyle.Bottom, Height = 60 };
        lblTotal = new Label
        {
            Dock = DockStyle.Left,
            Width = 380,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            Text = "Cəmi: 0.00 AZN"
        };
        flowCartButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 450,
            Padding = new Padding(0, 10, 0, 0),
            FlowDirection = FlowDirection.LeftToRight
        };
        btnRemoveItem = Btn("Seçilmişi sil", 0, 0, 120, 38);
        btnClearCart = Btn("Səbəti təmizlə", 0, 0, 130, 38);
        btnCompleteSale = Btn("Satışı tamamla", 0, 0, 150, 38);
        btnCompleteSale.BackColor = Color.SeaGreen;
        btnCompleteSale.ForeColor = Color.White;
        btnCompleteSale.FlatStyle = FlatStyle.Flat;
        btnCompleteSale.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCompleteSale.UseVisualStyleBackColor = false;
        btnRemoveItem.Click += btnRemoveItem_Click;
        btnClearCart.Click += btnClearCart_Click;
        btnCompleteSale.Click += btnCompleteSale_Click;
        flowCartButtons.Controls.AddRange(new Control[] { btnRemoveItem, btnClearCart, btnCompleteSale });
        pnlCartBottom.Controls.Add(flowCartButtons);
        pnlCartBottom.Controls.Add(lblTotal);

        tabSatis.Controls.Add(dgvCart);
        tabSatis.Controls.Add(pnlCartBottom);
        tabSatis.Controls.Add(grpSale);

        // ============================== TARİXÇƏ TAB ==============================
        pnlFilter = new Panel { Dock = DockStyle.Top, Height = 48 };
        dtpFrom = new DateTimePicker { Location = new Point(75, 11), Size = new Size(110, 25), Format = DateTimePickerFormat.Short };
        dtpTo = new DateTimePicker { Location = new Point(235, 11), Size = new Size(110, 25), Format = DateTimePickerFormat.Short };
        btnFilter = Btn("Göstər", 360, 9, 90);
        btnCancelSale = Btn("Satışı ləğv et", 460, 9, 130);
        btnFilter.Click += btnFilter_Click;
        btnCancelSale.Click += btnCancelSale_Click;
        pnlFilter.Controls.AddRange(new Control[]
        {
            Lbl("Başlanğıc:", 0, 14, 70), dtpFrom,
            Lbl("Son:", 195, 14, 35), dtpTo,
            btnFilter, btnCancelSale
        });

        pnlHistoryBottom = new Panel { Dock = DockStyle.Bottom, Height = 32 };
        lblRevenue = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
        };
        pnlHistoryBottom.Controls.Add(lblRevenue);

        splitHistory = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };

        dgvSales = new DataGridView();
        StyleGrid(dgvSales);
        dgvSales.Columns.AddRange(new DataGridViewColumn[]
        {
            Col("colSId", "№", "Id", 40),
            Col("colSDate", "Tarix", "Date", 110, "dd.MM.yyyy HH:mm"),
            Col("colSCustomer", "Müştəri", "Customer", 160),
            Col("colSTotal", "Məbləğ", "Total", 90, "N2", true),
            Col("colSProfit", "Təxmini qazanc", "Profit", 90, "N2", true)
        });
        dgvSales.SelectionChanged += dgvSales_SelectionChanged;

        dgvSaleItems = new DataGridView();
        StyleGrid(dgvSaleItems);
        dgvSaleItems.Columns.AddRange(new DataGridViewColumn[]
        {
            Col("colIName", "Məhsul", "ProductName", 220),
            Col("colIUnit", "Vahid", "Unit", 50),
            Col("colIQty", "Miqdar", "Quantity", 70, "N2", true),
            Col("colIPrice", "Qiymət", "UnitPrice", 80, "N2", true),
            Col("colITotal", "Cəmi", "Total", 90, "N2", true)
        });

        splitHistory.Panel1.Controls.Add(dgvSales);
        splitHistory.Panel2.Controls.Add(dgvSaleItems);

        tabTarix.Controls.Add(splitHistory);
        tabTarix.Controls.Add(pnlHistoryBottom);
        tabTarix.Controls.Add(pnlFilter);

        // ============================== FORM ==============================
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 9F);
        ClientSize = new Size(1100, 680);
        MinimumSize = new Size(1000, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "StroyMarket — Tikinti materiallarının satışı və anbar uçotu";
        Controls.Add(tabMain);
        Load += MainForm_Load;

        ResumeLayout(false);
    }

    // ---- Control sahələri ----
    private TabControl tabMain;
    private TabPage tabAnbar, tabSatis, tabTarix;

    // Anbar
    private Panel pnlSearch, pnlStats, pnlEdit;
    private TextBox txtSearch, txtName;
    private CheckBox chkLowStock;
    private Label lblStats;
    private DataGridView dgvProducts;
    private GroupBox grpProduct, grpReceive;
    private ComboBox cmbCategory, cmbUnit;
    private NumericUpDown nudQuantity, nudPurchasePrice, nudSalePrice, nudMinStock, nudReceive;
    private Button btnAdd, btnUpdate, btnDelete, btnClear, btnReceive;

    // Satış
    private GroupBox grpSale;
    private TextBox txtCustomer;
    private ComboBox cmbProduct;
    private NumericUpDown nudSaleQty, nudSaleUnitPrice;
    private Label lblAvailable, lblTotal;
    private Button btnAddToCart, btnRemoveItem, btnClearCart, btnCompleteSale;
    private DataGridView dgvCart;
    private Panel pnlCartBottom;
    private FlowLayoutPanel flowCartButtons;

    // Tarixçə
    private Panel pnlFilter, pnlHistoryBottom;
    private DateTimePicker dtpFrom, dtpTo;
    private Button btnFilter, btnCancelSale;
    private Label lblRevenue;
    private SplitContainer splitHistory;
    private DataGridView dgvSales, dgvSaleItems;
}
