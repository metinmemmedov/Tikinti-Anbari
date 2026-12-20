using System.ComponentModel;

namespace StroyMarket;

// Bu fayl yalnız proqramın məntiqini saxlayır. Controllar MainForm.Designer.cs-dədir.
public partial class MainForm : Form
{
    private const string Currency = "AZN";

    private readonly BindingList<SaleItem> _cart = new();
    private bool _loading;

    public MainForm()
    {
        InitializeComponent();
        dgvCart.DataSource = _cart;
    }

    // ===================================================================
    //  Ümumi
    // ===================================================================

    private void MainForm_Load(object sender, EventArgs e)
    {
        try
        {
            DataStore.Load();
        }
        catch (Exception ex)
        {
            Warn("Məlumat faylı oxuna bilmədi: " + ex.Message);
        }

        dtpFrom.Value = DateTime.Today.AddDays(-30);
        dtpTo.Value = DateTime.Today;

        FillCategoryList();
        RefreshProducts();
        RefreshSaleProducts();
        RefreshHistory();
        UpdateCartTotal();
    }

    private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tabMain.SelectedTab == tabSatis) RefreshSaleProducts();
        else if (tabMain.SelectedTab == tabTarix)
        {
            CenterSplitter();
            RefreshHistory();
        }
    }

    /// <summary>Tarixçə cədvəllərinin arasındakı bölgünü ortaya qoyur (yalnız ölçü uyğundursa).</summary>
    private void CenterSplitter()
    {
        int min = splitHistory.Panel1MinSize + splitHistory.Panel2MinSize + splitHistory.SplitterWidth;
        if (splitHistory.Height <= min + 20) return;

        int distance = splitHistory.Height / 2;
        int max = splitHistory.Height - splitHistory.Panel2MinSize - splitHistory.SplitterWidth;
        splitHistory.SplitterDistance = Math.Max(splitHistory.Panel1MinSize, Math.Min(distance, max));
    }

    private static void Warn(string message) =>
        MessageBox.Show(message, "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void Info(string message) =>
        MessageBox.Show(message, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static bool Confirm(string message) =>
        MessageBox.Show(message, "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private static decimal Clamp(decimal value, NumericUpDown nud) =>
        Math.Min(Math.Max(value, nud.Minimum), nud.Maximum);

    // ===================================================================
    //  ANBAR
    // ===================================================================

    private void FillCategoryList()
    {
        string current = cmbCategory.Text;
        var categories = DataStore.Products.Select(p => p.Category)
            .Concat(new[]
            {
                "Sement və qarışıqlar", "Kərpic və bloklar", "Armatur və metal", "Boya və laklar",
                "Taxta materialları", "Santexnika", "Elektrik", "Yapışdırıcılar"
            })
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c)
            .ToArray();

        cmbCategory.Items.Clear();
        cmbCategory.Items.AddRange(categories);
        cmbCategory.Text = current;
    }

    private void FilterChanged(object sender, EventArgs e) => RefreshProducts();

    private Product GetSelectedProduct() =>
        dgvProducts.SelectedRows.Count > 0 ? dgvProducts.SelectedRows[0].DataBoundItem as Product : null;

    private void RefreshProducts(int? selectId = null)
    {
        int? keep = selectId ?? GetSelectedProduct()?.Id;
        string q = txtSearch.Text.Trim();

        var list = DataStore.Products
            .Where(p => q.Length == 0
                        || p.Name.Contains(q, StringComparison.CurrentCultureIgnoreCase)
                        || p.Category.Contains(q, StringComparison.CurrentCultureIgnoreCase))
            .Where(p => !chkLowStock.Checked || p.IsLow)
            .OrderBy(p => p.Name)
            .ToList();

        _loading = true;
        dgvProducts.DataSource = list;
        _loading = false;

        dgvProducts.ClearSelection();
        if (keep != null)
        {
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if ((row.DataBoundItem as Product)?.Id == keep)
                {
                    row.Selected = true;
                    dgvProducts.CurrentCell = row.Cells[1];
                    break;
                }
            }
        }

        FillEditor();
        UpdateStats();
    }

    private void UpdateStats()
    {
        int count = DataStore.Products.Count;
        decimal value = DataStore.Products.Sum(p => p.Quantity * p.PurchasePrice);
        int low = DataStore.Products.Count(p => p.IsLow);
        lblStats.Text = $"Məhsul çeşidi: {count}     |     Anbarın dəyəri (alış qiyməti ilə): {value:N2} {Currency}     |     Azalan mallar: {low}";
    }

    private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (dgvProducts.Rows[e.RowIndex].DataBoundItem is Product p && p.IsLow)
        {
            e.CellStyle.BackColor = Color.MistyRose;
            e.CellStyle.ForeColor = Color.DarkRed;
        }
    }

    private void dgvProducts_SelectionChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        FillEditor();
    }

    private void FillEditor()
    {
        var p = GetSelectedProduct();
        if (p == null)
        {
            ClearEditor();
            return;
        }

        txtName.Text = p.Name;
        cmbCategory.Text = p.Category;
        cmbUnit.Text = p.Unit;
        nudQuantity.Value = Clamp(p.Quantity, nudQuantity);
        nudPurchasePrice.Value = Clamp(p.PurchasePrice, nudPurchasePrice);
        nudSalePrice.Value = Clamp(p.SalePrice, nudSalePrice);
        nudMinStock.Value = Clamp(p.MinStock, nudMinStock);
    }

    private void ClearEditor()
    {
        txtName.Clear();
        cmbCategory.Text = string.Empty;
        cmbUnit.Text = string.Empty;
        nudQuantity.Value = 0;
        nudPurchasePrice.Value = 0;
        nudSalePrice.Value = 0;
        nudMinStock.Value = 0;
        nudReceive.Value = 0;
    }

    /// <summary>Formadakı məlumatları yoxlayır; düzgündürsə target obyektinə yazır.</summary>
    private bool TryApplyEditor(Product target)
    {
        string name = txtName.Text.Trim();
        string unit = cmbUnit.Text.Trim();

        if (name.Length == 0) { Warn("Məhsulun adını daxil edin."); txtName.Focus(); return false; }
        if (unit.Length == 0) { Warn("Ölçü vahidini seçin və ya yazın."); cmbUnit.Focus(); return false; }
        if (nudSalePrice.Value <= 0) { Warn("Satış qiyməti 0-dan böyük olmalıdır."); nudSalePrice.Focus(); return false; }

        bool duplicate = DataStore.Products.Any(p => p.Id != target.Id
            && string.Equals(p.Name, name, StringComparison.CurrentCultureIgnoreCase)
            && string.Equals(p.Unit, unit, StringComparison.CurrentCultureIgnoreCase));
        if (duplicate) { Warn("Bu adda və vahiddə məhsul artıq mövcuddur."); txtName.Focus(); return false; }

        target.Name = name;
        target.Category = cmbCategory.Text.Trim();
        target.Unit = unit;
        target.Quantity = nudQuantity.Value;
        target.PurchasePrice = nudPurchasePrice.Value;
        target.SalePrice = nudSalePrice.Value;
        target.MinStock = nudMinStock.Value;
        return true;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var p = new Product { Id = DataStore.NextProductId() };
        if (!TryApplyEditor(p)) return;

        DataStore.Products.Add(p);
        DataStore.Save();

        FillCategoryList();
        RefreshProducts(p.Id);
        RefreshSaleProducts();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        var p = GetSelectedProduct();
        if (p == null) { Warn("Yeniləmək üçün cədvəldən məhsul seçin."); return; }
        if (!TryApplyEditor(p)) return;

        // Səbətdəki adları da yenilə
        foreach (var item in _cart.Where(i => i.ProductId == p.Id))
        {
            item.ProductName = p.Name;
            item.Unit = p.Unit;
            item.PurchasePrice = p.PurchasePrice;
        }
        _cart.ResetBindings();

        DataStore.Save();
        FillCategoryList();
        RefreshProducts(p.Id);
        RefreshSaleProducts();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        var p = GetSelectedProduct();
        if (p == null) { Warn("Silmək üçün cədvəldən məhsul seçin."); return; }
        if (!Confirm($"\"{p.Name}\" məhsulu silinsin?")) return;

        foreach (var item in _cart.Where(i => i.ProductId == p.Id).ToList())
            _cart.Remove(item);

        DataStore.Products.Remove(p);
        DataStore.Save();

        RefreshProducts();
        RefreshSaleProducts();
        UpdateCartTotal();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        dgvProducts.ClearSelection();
        ClearEditor();
    }

    private void btnReceive_Click(object sender, EventArgs e)
    {
        var p = GetSelectedProduct();
        if (p == null) { Warn("Əvvəlcə cədvəldən məhsul seçin."); return; }
        if (nudReceive.Value <= 0) { Warn("Daxil olan miqdarı yazın."); nudReceive.Focus(); return; }

        p.Quantity += nudReceive.Value;
        DataStore.Save();

        RefreshProducts(p.Id);
        RefreshSaleProducts();
    }

    // ===================================================================
    //  SATIŞ
    // ===================================================================

    private decimal Available(Product p) =>
        p.Quantity - _cart.Where(i => i.ProductId == p.Id).Sum(i => i.Quantity);

    private void RefreshSaleProducts()
    {
        int? prev = (cmbProduct.SelectedItem as Product)?.Id;
        var list = DataStore.Products.Where(p => p.Quantity > 0).OrderBy(p => p.Name).ToList();

        _loading = true;
        cmbProduct.DataSource = list;
        cmbProduct.DisplayMember = nameof(Product.DisplayText);
        _loading = false;

        int index = prev == null ? -1 : list.FindIndex(p => p.Id == prev);
        if (index < 0) index = list.Count > 0 ? 0 : -1;
        cmbProduct.SelectedIndex = index;

        OnProductPicked();
    }

    private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_loading) return;
        OnProductPicked();
    }

    private void OnProductPicked()
    {
        if (cmbProduct.SelectedItem is Product p)
            nudSaleUnitPrice.Value = Clamp(p.SalePrice, nudSaleUnitPrice);
        UpdateAvailableLabel();
    }

    private void UpdateAvailableLabel()
    {
        if (cmbProduct.SelectedItem is Product p)
            lblAvailable.Text = $"Anbarda: {Available(p):N2} {p.Unit}";
        else
            lblAvailable.Text = "Anbarda: —";
    }

    private void UpdateCartTotal()
    {
        lblTotal.Text = $"Cəmi: {_cart.Sum(i => i.Total):N2} {Currency}";
    }

    private void btnAddToCart_Click(object sender, EventArgs e)
    {
        if (cmbProduct.SelectedItem is not Product p) { Warn("Məhsul seçin."); return; }

        decimal qty = nudSaleQty.Value;
        decimal price = nudSaleUnitPrice.Value;

        if (price <= 0) { Warn("Qiymət 0-dan böyük olmalıdır."); nudSaleUnitPrice.Focus(); return; }
        if (qty > Available(p))
        {
            Warn($"Anbarda kifayət qədər mal yoxdur. Mövcud: {Available(p):N2} {p.Unit}");
            return;
        }

        var existing = _cart.FirstOrDefault(i => i.ProductId == p.Id && i.UnitPrice == price);
        if (existing != null)
        {
            existing.Quantity += qty;
            _cart.ResetBindings();
        }
        else
        {
            _cart.Add(new SaleItem
            {
                ProductId = p.Id,
                ProductName = p.Name,
                Unit = p.Unit,
                Quantity = qty,
                UnitPrice = price,
                PurchasePrice = p.PurchasePrice
            });
        }

        UpdateCartTotal();
        UpdateAvailableLabel();
    }

    private void btnRemoveItem_Click(object sender, EventArgs e)
    {
        if (dgvCart.CurrentRow?.DataBoundItem is SaleItem item)
        {
            _cart.Remove(item);
            UpdateCartTotal();
            UpdateAvailableLabel();
        }
    }

    private void btnClearCart_Click(object sender, EventArgs e)
    {
        if (_cart.Count == 0) return;
        if (!Confirm("Səbət təmizlənsin?")) return;

        _cart.Clear();
        UpdateCartTotal();
        UpdateAvailableLabel();
    }

    private void btnCompleteSale_Click(object sender, EventArgs e)
    {
        if (_cart.Count == 0) { Warn("Səbət boşdur."); return; }

        // Anbar qalığını yenidən yoxla
        foreach (var group in _cart.GroupBy(i => i.ProductId))
        {
            var p = DataStore.Products.FirstOrDefault(x => x.Id == group.Key);
            decimal need = group.Sum(i => i.Quantity);
            if (p == null || p.Quantity < need)
            {
                Warn($"\"{group.First().ProductName}\" üçün anbarda kifayət qədər mal yoxdur.");
                return;
            }
        }

        var sale = new Sale
        {
            Id = DataStore.NextSaleId(),
            Date = DateTime.Now,
            Customer = string.IsNullOrWhiteSpace(txtCustomer.Text) ? "Nağd müştəri" : txtCustomer.Text.Trim(),
            Items = _cart.Select(i => i.Clone()).ToList()
        };

        // Anbardan çıx
        foreach (var item in sale.Items)
        {
            var p = DataStore.Products.First(x => x.Id == item.ProductId);
            p.Quantity -= item.Quantity;
        }

        DataStore.Sales.Add(sale);
        DataStore.Save();

        _cart.Clear();
        txtCustomer.Clear();

        RefreshProducts();
        RefreshSaleProducts();
        RefreshHistory();
        UpdateCartTotal();

        Info($"Satış tamamlandı (№{sale.Id}).\nMəbləğ: {sale.Total:N2} {Currency}");
    }

    // ===================================================================
    //  SATIŞ TARİXÇƏSİ
    // ===================================================================

    private void btnFilter_Click(object sender, EventArgs e) => RefreshHistory();

    private void RefreshHistory()
    {
        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date.AddDays(1);

        var list = DataStore.Sales
            .Where(s => s.Date >= from && s.Date < to)
            .OrderByDescending(s => s.Date)
            .ToList();

        dgvSales.DataSource = list;

        lblRevenue.Text = $"Satış sayı: {list.Count}     |     Dövriyyə: {list.Sum(s => s.Total):N2} {Currency}     |     Təxmini qazanc: {list.Sum(s => s.Profit):N2} {Currency}";
        ShowSaleItems();
    }

    private void dgvSales_SelectionChanged(object sender, EventArgs e) => ShowSaleItems();

    private void ShowSaleItems()
    {
        var sale = dgvSales.SelectedRows.Count > 0 ? dgvSales.SelectedRows[0].DataBoundItem as Sale : null;
        dgvSaleItems.DataSource = sale?.Items;
    }

    private void btnCancelSale_Click(object sender, EventArgs e)
    {
        var sale = dgvSales.SelectedRows.Count > 0 ? dgvSales.SelectedRows[0].DataBoundItem as Sale : null;
        if (sale == null) { Warn("Ləğv etmək üçün satış seçin."); return; }
        if (!Confirm($"№{sale.Id} satışı ləğv edilsin?\nMallar anbara qaytarılacaq.")) return;

        foreach (var item in sale.Items)
        {
            var p = DataStore.Products.FirstOrDefault(x => x.Id == item.ProductId);
            if (p != null) p.Quantity += item.Quantity;
        }

        DataStore.Sales.Remove(sale);
        DataStore.Save();

        RefreshProducts();
        RefreshSaleProducts();
        RefreshHistory();
    }
}
