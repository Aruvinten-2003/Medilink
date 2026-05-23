using System.Collections.ObjectModel;
using System.Windows.Input;
using MediLink.Commands;
using MediLink.Models;
using MediLink.Repositories;
using MediLink.Services;

namespace MediLink.ViewModels;

public class BillingViewModel : ViewModelBase
{
    private readonly InvoiceRepository? _invoiceRepository;
    private readonly BillingService? _billingService;
    private Invoice? _selectedInvoice;
    private string _searchText = string.Empty;
    private decimal _totalUnpaidAmount;

    public BillingViewModel()
    {
        Invoices = new ObservableCollection<Invoice>();
        LoadInvoicesCommand = new RelayCommand(async () => await LoadInvoicesAsync());
        MarkAsPaidCommand = new RelayCommand(async () => await MarkAsPaidAsync());
        CancelInvoiceCommand = new RelayCommand(async () => await CancelInvoiceAsync());
    }

    public BillingViewModel(InvoiceRepository invoiceRepository, BillingService billingService)
        : this()
    {
        _invoiceRepository = invoiceRepository;
        _billingService = billingService;
    }

    public ObservableCollection<Invoice> Invoices { get; }

    public Invoice? SelectedInvoice
    {
        get => _selectedInvoice;
        set => SetProperty(ref _selectedInvoice, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public decimal TotalUnpaidAmount
    {
        get => _totalUnpaidAmount;
        set => SetProperty(ref _totalUnpaidAmount, value);
    }

    public ICommand LoadInvoicesCommand { get; }

    public ICommand MarkAsPaidCommand { get; }

    public ICommand CancelInvoiceCommand { get; }

    public async Task LoadInvoicesAsync()
    {
        if (_invoiceRepository == null || _billingService == null)
        {
            return;
        }

        Invoices.Clear();
        var invoices = await _invoiceRepository.GetAllAsync();

        foreach (var invoice in invoices)
        {
            Invoices.Add(invoice);
        }

        TotalUnpaidAmount = await _billingService.GetTotalUnpaidAmountAsync();
    }

    private async Task MarkAsPaidAsync()
    {
        if (_billingService == null || SelectedInvoice == null)
        {
            return;
        }

        await _billingService.MarkAsPaidAsync(SelectedInvoice.Id);
        await LoadInvoicesAsync();
    }

    private async Task CancelInvoiceAsync()
    {
        if (_billingService == null || SelectedInvoice == null)
        {
            return;
        }

        await _billingService.CancelInvoiceAsync(SelectedInvoice.Id);
        await LoadInvoicesAsync();
    }
}


