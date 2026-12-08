using System.ComponentModel;

namespace WinFormsApp2;

public partial class Form1 : Form
{
    private DictionaryStore? store;
    private readonly string? dataDirectory;
    private List<DictionaryWord> words = new();
    private HashSet<long> saved = new();
    private long? selectedId;
    private bool refreshing;

    public Form1()
    {
        InitializeComponent();
    }

    internal Form1(string dataDirectory) : this() => this.dataDirectory = dataDirectory;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        RunAction(() =>
        {
            store = new DictionaryStore(dataDirectory ?? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WinFormsApp2", "Data"));
            Reload();
            ClearFields();
        });
    }

    private void Reload(long? focusId = null)
    {
        if (store is null) return;
        (words, saved) = store.Load();
        RefreshGrids(focusId);
    }

    private void RefreshGrids(long? focusId = null)
    {
        string query = txtSearch.Text.Trim();
        int language = cmbLanguage.SelectedIndex;
        refreshing = true;
        try
        {
            dgvWords.Rows.Clear();
            dgvSaved.Rows.Clear();
            DataGridViewRow? focus = null;
            foreach (var word in words)
            {
                if (Matches(word, query, language))
                {
                    var row = dgvWords.Rows[dgvWords.Rows.Add(word.Id, word.English, word.Mongolian, word.Russian)];
                    row.Tag = word.Id;
                    if (word.Id == focusId) focus = row;
                }
                if (saved.Contains(word.Id))
                {
                    var row = dgvSaved.Rows[dgvSaved.Rows.Add($"{word.English} · {word.Mongolian} · {word.Russian}")];
                    row.Tag = word.Id;
                }
            }
            dgvWords.ClearSelection();
            dgvSaved.ClearSelection();
            if (focus is not null)
            {
                dgvWords.CurrentCell = focus.Cells[0];
                focus.Selected = true;
            }
        }
        finally { refreshing = false; }
        lblStatus.Text = $"Нийт: {words.Count} үг · Харагдаж буй: {dgvWords.Rows.Count} · Санасан: {saved.Count}";
    }

    internal static bool Matches(DictionaryWord w, string query, int language)
    {
        if (query.Length == 0) return true;
        bool Has(string text) => text.Contains(query, StringComparison.OrdinalIgnoreCase);
        return language switch
        {
            1 => Has(w.English),
            2 => Has(w.Mongolian),
            3 => Has(w.Russian),
            _ => Has(w.English) || Has(w.Mongolian) || Has(w.Russian)
        };
    }

    private void SearchChanged(object? sender, EventArgs e)
    {
        if (store is null) return;
        ClearFields();
        RefreshGrids();
    }

    private void SelectWord(object? sender, EventArgs e)
    {
        if (refreshing || sender is not DataGridView grid ||
            grid.SelectedRows.Count == 0 || grid.SelectedRows[0].Tag is not long id) return;
        DisplayWord(id);
        refreshing = true;
        try { (grid == dgvWords ? dgvSaved : dgvWords).ClearSelection(); }
        finally { refreshing = false; }
    }

    private void DisplayWord(long id)
    {
        var word = words.FirstOrDefault(w => w.Id == id);
        if (word is null) return;
        selectedId = id;
        txtEnglish.Text = word.English;
        txtMongolian.Text = word.Mongolian;
        txtRussian.Text = word.Russian;
        btnSave.Text = saved.Contains(id) ? "Санаснаас хасах" : "Санах";
    }

    private void ClearFields()
    {
        selectedId = null;
        txtEnglish.Clear();
        txtMongolian.Clear();
        txtRussian.Clear();
        dgvWords.ClearSelection();
        dgvSaved.ClearSelection();
        btnSave.Text = "Санах";
    }

    private DictionaryWord? ReadFields(long id = 0)
    {
        TextBox? missing = new[] { txtEnglish, txtMongolian, txtRussian }
            .FirstOrDefault(t => string.IsNullOrWhiteSpace(t.Text));
        if (missing is not null)
        {
            Inform("Англи, Монгол, Орос гурван талбарыг бөглөнө үү.");
            missing.Focus();
            return null;
        }
        return new DictionaryWord(id, txtEnglish.Text.Trim(), txtMongolian.Text.Trim(), txtRussian.Text.Trim());
    }

    private void AddWord(object? sender, EventArgs e) => RunAction(() =>
    {
        if (store is null || ReadFields() is not { } word) return;
        long id = store.Add(word);
        txtSearch.Clear();
        Reload(id);
        DisplayWord(id);
    });

    private void EditWord(object? sender, EventArgs e) => RunAction(() =>
    {
        if (store is null) return;
        if (selectedId is not long id) { Inform("Засах үгээ хүснэгтээс сонгоно уу."); return; }
        if (ReadFields(id) is not { } word) return;
        store.Edit(word);
        Reload(id);
        DisplayWord(id);
    });

    private void DeleteWord(object? sender, EventArgs e) => RunAction(() =>
    {
        if (store is null) return;
        if (selectedId is not long id) { Inform("Устгах үгээ хүснэгтээс сонгоно уу."); return; }
        string word = words.First(w => w.Id == id).Mongolian;
        if (MessageBox.Show(this, $"«{word}» үгийг устгах уу?", "Устгах",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        store.Delete(id);
        Reload();
        ClearFields();
    });

    private void ClearInput(object? sender, EventArgs e)
    {
        ClearFields();
        txtEnglish.Focus();
    }

    private void ToggleSaved(object? sender, EventArgs e) => RunAction(() =>
    {
        if (store is null) return;
        if (selectedId is not long id) { Inform("Санах үгээ хүснэгтээс сонгоно уу."); return; }
        store.SetSaved(id, !saved.Contains(id));
        Reload(id);
        DisplayWord(id);
    });

    internal const string AuthorDetails = "B.Tuguldur";

    private void ShowAuthor(object? sender, EventArgs e) =>
        MessageBox.Show(this, AuthorDetails, "Зохиогч", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void Inform(string message) =>
        MessageBox.Show(this, message, "Толь бичиг", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void RunAction(Action action)
    {
        try { action(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            MessageBox.Show(this, e.Message, "Толь бичгийн өгөгдлийн алдаа",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
