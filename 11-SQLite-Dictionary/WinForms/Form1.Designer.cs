#nullable disable
namespace WinFormsApp2;

partial class Form1
{
    private System.ComponentModel.IContainer components;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblLanguage = new Label();
        cmbLanguage = new ComboBox();
        lblWordsHeading = new Label();
        lblSavedHeading = new Label();
        dgvWords = new DictionaryPreviewGrid();
        dgvSaved = new DataGridView();
        lblEnglish = new Label();
        txtEnglish = new TextBox();
        lblMongolian = new Label();
        txtMongolian = new TextBox();
        lblRussian = new Label();
        txtRussian = new TextBox();
        btnAdd = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        btnSave = new Button();
        btnAuthor = new Button();
        lblStatus = new Label();
        colId = new DataGridViewTextBoxColumn();
        colEnglish = new DataGridViewTextBoxColumn();
        colMongolian = new DataGridViewTextBoxColumn();
        colRussian = new DataGridViewTextBoxColumn();
        colSaved = new DataGridViewTextBoxColumn();
        DataGridViewCellStyle wordHeader = new DataGridViewCellStyle();
        DataGridViewCellStyle savedHeader = new DataGridViewCellStyle();
        ((System.ComponentModel.ISupportInitialize)dgvWords).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvSaved).BeginInit();
        SuspendLayout();
        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(20, 24);
        lblSearch.Name = "lblSearch";
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Хайх";
        // txtSearch
        txtSearch.Location = new Point(80, 20);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(600, 25);
        txtSearch.TabIndex = 1;
        txtSearch.TextChanged += SearchChanged;
        // lblLanguage
        lblLanguage.AutoSize = true;
        lblLanguage.Location = new Point(700, 24);
        lblLanguage.Name = "lblLanguage";
        lblLanguage.TabIndex = 2;
        lblLanguage.Text = "Хэл";
        // cmbLanguage
        cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLanguage.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
        cmbLanguage.SelectedIndex = 0;
        cmbLanguage.Location = new Point(748, 20);
        cmbLanguage.Name = "cmbLanguage";
        cmbLanguage.Size = new Size(132, 25);
        cmbLanguage.TabIndex = 3;
        cmbLanguage.SelectedIndexChanged += SearchChanged;
        // lblWordsHeading
        lblWordsHeading.AutoSize = true;
        lblWordsHeading.Location = new Point(20, 69);
        lblWordsHeading.Name = "lblWordsHeading";
        lblWordsHeading.TabIndex = 4;
        lblWordsHeading.Text = "toli.db - words";
        // lblSavedHeading
        lblSavedHeading.AutoSize = true;
        lblSavedHeading.Location = new Point(662, 69);
        lblSavedHeading.Name = "lblSavedHeading";
        lblSavedHeading.TabIndex = 5;
        lblSavedHeading.Text = "saved.db - saved_words";
        // dgvWords
        dgvWords.AllowUserToAddRows = false;
        dgvWords.AllowUserToDeleteRows = false;
        dgvWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvWords.BackgroundColor = Color.White;
        dgvWords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        wordHeader.BackColor = Color.FromArgb(231, 239, 248);
        dgvWords.ColumnHeadersDefaultCellStyle = wordHeader;
        dgvWords.Columns.AddRange(new DataGridViewColumn[] { colId, colEnglish, colMongolian, colRussian });
        dgvWords.EnableHeadersVisualStyles = false;
        dgvWords.GridColor = Color.Gainsboro;
        dgvWords.MultiSelect = false;
        dgvWords.ReadOnly = true;
        dgvWords.RowHeadersVisible = false;
        dgvWords.RowTemplate.Height = 26;
        dgvWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvWords.Location = new Point(20, 94);
        dgvWords.Name = "dgvWords";
        dgvWords.Size = new Size(620, 310);
        dgvWords.TabIndex = 6;
        dgvWords.SelectionChanged += SelectWord;
        // dgvSaved
        dgvSaved.AllowUserToAddRows = false;
        dgvSaved.AllowUserToDeleteRows = false;
        dgvSaved.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSaved.BackgroundColor = Color.White;
        dgvSaved.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        savedHeader.BackColor = Color.FromArgb(218, 239, 215);
        dgvSaved.ColumnHeadersDefaultCellStyle = savedHeader;
        dgvSaved.Columns.AddRange(new DataGridViewColumn[] { colSaved });
        dgvSaved.EnableHeadersVisualStyles = false;
        dgvSaved.GridColor = Color.Gainsboro;
        dgvSaved.MultiSelect = false;
        dgvSaved.ReadOnly = true;
        dgvSaved.RowHeadersVisible = false;
        dgvSaved.RowTemplate.Height = 26;
        dgvSaved.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSaved.Location = new Point(662, 94);
        dgvSaved.Name = "dgvSaved";
        dgvSaved.Size = new Size(218, 310);
        dgvSaved.TabIndex = 7;
        dgvSaved.SelectionChanged += SelectWord;
        // lblEnglish
        lblEnglish.AutoSize = true;
        lblEnglish.Location = new Point(20, 430);
        lblEnglish.Name = "lblEnglish";
        lblEnglish.TabIndex = 8;
        lblEnglish.Text = "Англи";
        // txtEnglish
        txtEnglish.Location = new Point(80, 426);
        txtEnglish.Name = "txtEnglish";
        txtEnglish.Size = new Size(205, 25);
        txtEnglish.TabIndex = 9;
        // lblMongolian
        lblMongolian.AutoSize = true;
        lblMongolian.Location = new Point(308, 430);
        lblMongolian.Name = "lblMongolian";
        lblMongolian.TabIndex = 10;
        lblMongolian.Text = "Монгол";
        // txtMongolian
        txtMongolian.Location = new Point(377, 426);
        txtMongolian.Name = "txtMongolian";
        txtMongolian.Size = new Size(205, 25);
        txtMongolian.TabIndex = 11;
        // lblRussian
        lblRussian.AutoSize = true;
        lblRussian.Location = new Point(607, 430);
        lblRussian.Name = "lblRussian";
        lblRussian.TabIndex = 12;
        lblRussian.Text = "Орос";
        // txtRussian
        txtRussian.Location = new Point(665, 426);
        txtRussian.Name = "txtRussian";
        txtRussian.Size = new Size(215, 25);
        txtRussian.TabIndex = 13;
        // btnAdd
        btnAdd.BackColor = Color.WhiteSmoke;
        btnAdd.FlatAppearance.BorderColor = Color.Silver;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Location = new Point(20, 475);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(116, 34);
        btnAdd.TabIndex = 14;
        btnAdd.Text = "+ Нэмэх";
        btnAdd.Click += AddWord;
        // btnEdit
        btnEdit.BackColor = Color.WhiteSmoke;
        btnEdit.FlatAppearance.BorderColor = Color.Silver;
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Location = new Point(148, 475);
        btnEdit.Name = "btnEdit";
        btnEdit.Size = new Size(116, 34);
        btnEdit.TabIndex = 15;
        btnEdit.Text = "Засах";
        btnEdit.Click += EditWord;
        // btnDelete
        btnDelete.BackColor = Color.WhiteSmoke;
        btnDelete.FlatAppearance.BorderColor = Color.Silver;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Location = new Point(276, 475);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(116, 34);
        btnDelete.TabIndex = 16;
        btnDelete.Text = "Устгах";
        btnDelete.Click += DeleteWord;
        // btnClear
        btnClear.BackColor = Color.WhiteSmoke;
        btnClear.FlatAppearance.BorderColor = Color.Silver;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Location = new Point(404, 475);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(116, 34);
        btnClear.TabIndex = 17;
        btnClear.Text = "Цэвэрлэх";
        btnClear.Click += ClearInput;
        // btnSave
        btnSave.BackColor = Color.FromArgb(218, 239, 215);
        btnSave.FlatAppearance.BorderColor = Color.Silver;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Location = new Point(532, 475);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(116, 34);
        btnSave.TabIndex = 18;
        btnSave.Text = "Санах";
        btnSave.Click += ToggleSaved;
        // btnAuthor
        btnAuthor.BackColor = Color.WhiteSmoke;
        btnAuthor.FlatAppearance.BorderColor = Color.Silver;
        btnAuthor.FlatStyle = FlatStyle.Flat;
        btnAuthor.UseVisualStyleBackColor = false;
        btnAuthor.Location = new Point(660, 475);
        btnAuthor.Name = "btnAuthor";
        btnAuthor.Size = new Size(124, 34);
        btnAuthor.TabIndex = 19;
        btnAuthor.Text = "B.Tuguldur";
        btnAuthor.Click += ShowAuthor;
        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(20, 523);
        lblStatus.Name = "lblStatus";
        lblStatus.TabIndex = 20;
        lblStatus.Text = "Нийт: 10 үг · Харагдаж буй: 10 · Санасан: 0";
        colId.HeaderText = "№";
        colId.Name = "WordId";
        colId.ReadOnly = true;
        colId.FillWeight = 28F;
        colEnglish.HeaderText = "Англи";
        colEnglish.Name = "English";
        colEnglish.ReadOnly = true;
        colMongolian.HeaderText = "Монгол";
        colMongolian.Name = "Mongolian";
        colMongolian.ReadOnly = true;
        colRussian.HeaderText = "Орос";
        colRussian.Name = "Russian";
        colRussian.ReadOnly = true;
        colSaved.HeaderText = "Санасан үгс";
        colSaved.Name = "SavedWord";
        colSaved.ReadOnly = true;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(900, 555);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Гурван хэлний толь бичиг";
        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblLanguage);
        Controls.Add(cmbLanguage);
        Controls.Add(lblWordsHeading);
        Controls.Add(lblSavedHeading);
        Controls.Add(dgvWords);
        Controls.Add(dgvSaved);
        Controls.Add(lblEnglish);
        Controls.Add(txtEnglish);
        Controls.Add(lblMongolian);
        Controls.Add(txtMongolian);
        Controls.Add(lblRussian);
        Controls.Add(txtRussian);
        Controls.Add(btnAdd);
        Controls.Add(btnEdit);
        Controls.Add(btnDelete);
        Controls.Add(btnClear);
        Controls.Add(btnSave);
        Controls.Add(btnAuthor);
        Controls.Add(lblStatus);
        ((System.ComponentModel.ISupportInitialize)dgvWords).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvSaved).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSearch;
    private TextBox txtSearch;
    private Label lblLanguage;
    private ComboBox cmbLanguage;
    private Label lblWordsHeading;
    private Label lblSavedHeading;
    private DictionaryPreviewGrid dgvWords;
    private DataGridView dgvSaved;
    private Label lblEnglish;
    private TextBox txtEnglish;
    private Label lblMongolian;
    private TextBox txtMongolian;
    private Label lblRussian;
    private TextBox txtRussian;
    private Button btnAdd;
    private Button btnEdit;
    private Button btnDelete;
    private Button btnClear;
    private Button btnSave;
    private Button btnAuthor;
    private Label lblStatus;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colEnglish;
    private DataGridViewTextBoxColumn colMongolian;
    private DataGridViewTextBoxColumn colRussian;
    private DataGridViewTextBoxColumn colSaved;
}
