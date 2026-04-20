using System.Linq;

namespace CofreSenhas;

public partial class Form1 : Form
{
    private readonly PasswordVaultStore _vaultStore = new();
    private List<PasswordEntry> _entries = [];
    private Guid? _selectedEntryId;

    public Form1()
    {
        InitializeComponent();
        LoadEntries();
    }

    private void LoadEntries()
    {
        try
        {
            _entries = _vaultStore.Load();
            RefreshGrid();
            SetStatus("Cofre carregado.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Nao foi possivel carregar o cofre.\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Falha ao carregar o cofre.");
        }
    }

    private void RefreshGrid(Guid? selectEntryId = null)
    {
        dgvPasswords.Rows.Clear();
        var filter = txtFilter.Text.Trim();

        foreach (var entry in _entries
                     .Where(item => MatchesFilter(item, filter))
                     .OrderBy(item => item.Service, StringComparer.CurrentCultureIgnoreCase)
                     .ThenBy(item => item.Username, StringComparer.CurrentCultureIgnoreCase))
        {
            var rowIndex = dgvPasswords.Rows.Add(entry.Service, entry.Username, "Clique para copiar");
            var row = dgvPasswords.Rows[rowIndex];
            row.Tag = entry;

            if (selectEntryId == entry.Id)
            {
                row.Selected = true;
            }
        }

        lblResults.Text = dgvPasswords.Rows.Count == 1
            ? "1 registro"
            : $"{dgvPasswords.Rows.Count} registros";
    }

    private static bool MatchesFilter(PasswordEntry entry, string filter)
    {
        if (string.IsNullOrWhiteSpace(filter))
        {
            return true;
        }

        return entry.Service.Contains(filter, StringComparison.CurrentCultureIgnoreCase)
            || entry.Username.Contains(filter, StringComparison.CurrentCultureIgnoreCase);
    }

    private void LoadEntryIntoEditor(PasswordEntry entry)
    {
        _selectedEntryId = entry.Id;
        txtService.Text = entry.Service;
        txtUsername.Text = entry.Username;
        txtPassword.Text = entry.Password;
        SetStatus($"Registro selecionado: {entry.Service}.");
    }

    private void ClearEditor(string statusMessage = "Campos limpos.")
    {
        _selectedEntryId = null;
        txtService.Clear();
        txtUsername.Clear();
        txtPassword.Clear();
        dgvPasswords.ClearSelection();
        txtService.Focus();
        SetStatus(statusMessage);
    }

    private void SaveCurrentEntry()
    {
        var service = txtService.Text.Trim();
        var username = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(service))
        {
            MessageBox.Show("Informe o servico.", "Validacao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtService.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Informe a senha.", "Validacao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        PasswordEntry entry;
        var isNew = _selectedEntryId is null;

        if (isNew)
        {
            entry = new PasswordEntry
            {
                Service = service,
                Username = username,
                Password = password
            };

            _entries.Add(entry);
        }
        else
        {
            entry = _entries.First(item => item.Id == _selectedEntryId);
            entry.Service = service;
            entry.Username = username;
            entry.Password = password;
        }

        if (!PersistEntries())
        {
            return;
        }

        RefreshGrid(entry.Id);
        LoadEntryIntoEditor(entry);
        SetStatus(isNew ? "Registro salvo." : "Registro atualizado.");
    }

    private void DeleteCurrentEntry()
    {
        if (_selectedEntryId is null)
        {
            MessageBox.Show("Selecione um registro para excluir.", "Excluir", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var entry = _entries.FirstOrDefault(item => item.Id == _selectedEntryId);
        if (entry is null)
        {
            ClearEditor();
            return;
        }

        var confirmResult = MessageBox.Show(
            $"Excluir a senha de {entry.Service}?",
            "Confirmar exclusao",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirmResult != DialogResult.Yes)
        {
            return;
        }

        _entries.RemoveAll(item => item.Id == entry.Id);

        if (!PersistEntries())
        {
            return;
        }

        RefreshGrid();
        ClearEditor("Registro excluido.");
    }

    private bool PersistEntries()
    {
        try
        {
            _vaultStore.Save(_entries);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Nao foi possivel salvar o cofre.\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Falha ao salvar o cofre.");
            return false;
        }
    }

    private void CopyEntryPassword(PasswordEntry entry)
    {
        try
        {
            Clipboard.SetText(entry.Password);
            SetStatus($"Senha de {entry.Service} copiada para a area de transferencia.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Nao foi possivel copiar a senha.\n\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("Falha ao copiar senha.");
        }
    }

    private void SetStatus(string message)
    {
        lblStatus.Text = message;
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        SaveCurrentEntry();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearEditor();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        DeleteCurrentEntry();
    }

    private void txtFilter_TextChanged(object sender, EventArgs e)
    {
        RefreshGrid(_selectedEntryId);
    }

    private void btnClearFilter_Click(object sender, EventArgs e)
    {
        txtFilter.Clear();
        txtFilter.Focus();
    }

    private void dgvPasswords_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        if (dgvPasswords.Rows[e.RowIndex].Tag is PasswordEntry entry)
        {
            LoadEntryIntoEditor(entry);
        }
    }

    private void dgvPasswords_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colCopy.Index)
        {
            return;
        }

        if (dgvPasswords.Rows[e.RowIndex].Tag is PasswordEntry entry)
        {
            CopyEntryPassword(entry);
        }
    }
}
