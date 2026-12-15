using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using HouseholdBudget.Application.UseCases;

namespace HouseholdBudget.Desktop;

public partial class MainWindow : Window
{
    private readonly CreateEntryCommand createEntry = null!;
    private readonly DeleteEntryCommand deleteEntry = null!;
    private readonly UpdateEntryCommand updateEntry = null!;
    private readonly SetBudgetCommand setBudget = null!;
    private readonly GetMonthQuery getMonth = null!;
    private readonly CancellationTokenSource lifetime = new();
    private readonly CultureInfo culture = CultureInfo.GetCultureInfo("en-GB");
    private readonly CultureInfo language = CultureInfo.GetCultureInfo("pt-BR");
    private DateOnly month = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private Guid? editingId;
    private Guid? pendingDeleteId;

    public MainWindow() => InitializeComponent();

    public MainWindow(CreateEntryCommand createEntry, UpdateEntryCommand updateEntry,
        DeleteEntryCommand deleteEntry, SetBudgetCommand setBudget, GetMonthQuery getMonth) : this()
    {
        this.createEntry = createEntry;
        this.deleteEntry = deleteEntry;
        this.updateEntry = updateEntry;
        this.setBudget = setBudget;
        this.getMonth = getMonth;
        Closed += (_, _) => { lifetime.Cancel(); lifetime.Dispose(); };
        StartInput.SelectedDate = DateTimeOffset.Now;
        Opened += async (_, _) => await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        var result = await getMonth.Handle(new GetMonthInput(month.Year, month.Month), lifetime.Token);
        if (result.IsError) { StatusText.Text = result.FirstError.Description; return; }
        var summary = result.Value;
        var items = summary.Entries.Select(x => new EntryRow(x, culture, month)).ToArray();
        EntriesList.ItemsSource = items;
        EmptyText.IsVisible = items.Length == 0;
        MonthLabel.Text = language.TextInfo.ToTitleCase(month.ToString("MMMM yyyy", language));
        BalanceText.Text = summary.Balance.ToString("C", culture);
        IncomeText.Text = summary.Income.ToString("C", culture);
        ExpenseText.Text = summary.Expenses.ToString("C", culture);
        RemainingText.Text = summary.BudgetRemaining.ToString("C", culture);
        decimal budget = summary.Budget;
        BudgetText.Text = $"{summary.Expenses.ToString("C", culture)} de {budget.ToString("C", culture)} utilizados";
        BudgetInput.Text = budget.ToString("N2", culture);
        ExpenseProgress.Value = summary.Income > 0 ? (double)Math.Clamp(summary.Expenses / summary.Income * 100, 0, 100) : 0;
    }

    private async void PreviousMonth_Click(object? sender, RoutedEventArgs e) => await ChangeMonthAsync(-1);
    private async void NextMonth_Click(object? sender, RoutedEventArgs e) => await ChangeMonthAsync(1);
    private async Task ChangeMonthAsync(int delta)
    {
        try { month = month.AddMonths(delta); pendingDeleteId = null; StatusText.Text = ""; await RefreshAsync(); }
        catch (ArgumentOutOfRangeException) { StatusText.Text = "Não há mais meses nessa direção."; }
    }

    private void New_Click(object? sender, RoutedEventArgs e)
    {
        editingId = null;
        EditorTitle.Text = "Novo lançamento";
        DescriptionInput.Text = CategoryInput.Text = AmountInput.Text = "";
        KindInput.SelectedIndex = 0;
        FrequencyInput.SelectedIndex = 0;
        InstallmentsInput.Value = 1;
        StartInput.SelectedDate = new DateTimeOffset(month.ToDateTime(TimeOnly.MinValue));
        Editor.IsVisible = true;
        StatusText.Text = "";
        Editor.BringIntoView();
    }

    private void Edit_Click(object? sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is not EntryRow row) { StatusText.Text = "Selecione um lançamento para editar."; return; }
        var entry = row.Entry;
        editingId = entry.Id;
        EditorTitle.Text = "Editar série";
        DescriptionInput.Text = entry.Description;
        CategoryInput.Text = entry.Category;
        AmountInput.Text = entry.Amount.ToString("N2", culture);
        KindInput.SelectedIndex = entry.IsIncome ? 1 : 0;
        FrequencyInput.SelectedIndex = (int)entry.Frequency;
        InstallmentsInput.Value = entry.Installments;
        StartInput.SelectedDate = new DateTimeOffset(entry.Start.ToDateTime(TimeOnly.MinValue));
        Editor.IsVisible = true;
        StatusText.Text = "";
        Editor.BringIntoView();
    }

    private async void Delete_Click(object? sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is not EntryRow row) { StatusText.Text = "Selecione um lançamento para excluir."; return; }
        if (pendingDeleteId != row.Entry.Id)
        {
            pendingDeleteId = row.Entry.Id;
            StatusText.Text = $"Clique em Excluir novamente para apagar toda a série «{row.Description}».";
            StatusText.BringIntoView();
            return;
        }
        try
        {
            var result = await deleteEntry.Handle(new DeleteEntryInput(row.Entry.Id), lifetime.Token);
            if (result.IsError) { StatusText.Text = result.FirstError.Description; return; }
            pendingDeleteId = null; Editor.IsVisible = false; StatusText.Text = ""; await RefreshAsync();
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
        catch (Exception ex) { StatusText.Text = $"Não foi possível excluir: {ex.Message}"; }
    }

    private async void SaveEntry_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (!decimal.TryParse(AmountInput.Text, NumberStyles.Number, culture, out var amount))
                throw new ArgumentException("Informe um valor válido, por exemplo 125.50.");
            if (StartInput.SelectedDate is not { } date)
                throw new ArgumentException("Escolha a data inicial.");
            var frequency = (EntryFrequency)FrequencyInput.SelectedIndex;
            if (editingId is { } id)
            {
                var result = await updateEntry.Handle(new UpdateEntryInput(
                    id, DescriptionInput.Text ?? "", CategoryInput.Text ?? "", amount,
                    KindInput.SelectedIndex == 1, DateOnly.FromDateTime(date.DateTime),
                    frequency, (int)(InstallmentsInput.Value ?? 1)), lifetime.Token);
                if (result.IsError)
                {
                    StatusText.Text = $"Não foi possível salvar: {result.FirstError.Description}";
                    StatusText.BringIntoView();
                    return;
                }
            }
            else
            {
                var result = await createEntry.Handle(new CreateEntryInput(
                    DescriptionInput.Text ?? "", CategoryInput.Text ?? "", amount,
                    KindInput.SelectedIndex == 1, DateOnly.FromDateTime(date.DateTime),
                    frequency, (int)(InstallmentsInput.Value ?? 1)), lifetime.Token);
                if (result.IsError)
                {
                    StatusText.Text = $"Não foi possível salvar: {result.FirstError.Description}";
                    StatusText.BringIntoView();
                    return;
                }
            }
            Editor.IsVisible = false;
            StatusText.Text = "";
            await RefreshAsync();
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
        catch (Exception ex) { StatusText.Text = $"Não foi possível salvar: {ex.Message}"; StatusText.BringIntoView(); }
    }

    private async void SaveBudget_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            if (!decimal.TryParse(BudgetInput.Text, NumberStyles.Number, culture, out var budget))
                throw new ArgumentException("Informe um orçamento válido, por exemplo 2,000.00.");
            var result = await setBudget.Handle(new SetBudgetInput(month.Year, month.Month, budget), lifetime.Token);
            if (result.IsError)
            {
                StatusText.Text = $"Não foi possível salvar o orçamento: {result.FirstError.Description}";
                StatusText.BringIntoView();
                return;
            }
            StatusText.Text = "";
            await RefreshAsync();
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
        catch (Exception ex) { StatusText.Text = $"Não foi possível salvar o orçamento: {ex.Message}"; StatusText.BringIntoView(); }
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e) { Editor.IsVisible = false; StatusText.Text = ""; }
    private void Frequency_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (InstallmentsInput is not null) InstallmentsInput.IsEnabled = FrequencyInput.SelectedIndex == 2;
    }

    public sealed class EntryRow(MonthEntry entry, CultureInfo culture, DateOnly month)
    {
        public MonthEntry Entry { get; } = entry;
        public string Description => Entry.Description;
        public string Category => Entry.Category;
        public string Amount => (Entry.IsIncome ? "+ " : "− ") + Entry.Amount.ToString("C", culture);
        public string Frequency => Entry.Frequency switch
        {
            EntryFrequency.Recurring => "Recorrente",
            EntryFrequency.Installment => $"Parcela {(month.Year - Entry.Start.Year) * 12 + month.Month - Entry.Start.Month + 1} de {Entry.Installments}",
            _ => "Pontual"
        };
    }
}
