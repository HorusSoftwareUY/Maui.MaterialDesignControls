using HorusStudio.Maui.MaterialDesignControls.Sample.Benchmarks;
using HorusStudio.Maui.MaterialDesignControls.Sample.ViewModels;

namespace HorusStudio.Maui.MaterialDesignControls.Sample.Pages;

public partial class BenchmarkListPage : BaseContentPage<BenchmarkListViewModel>
{
    private bool _richRows = true;

    public BenchmarkListPage(BenchmarkListViewModel viewModel) : base(viewModel)
    {
        InitializeComponent();
        ApplyRowTemplate();
    }

    private BenchmarkListViewModel Vm => BindingContext as BenchmarkListViewModel;

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Arrive with data: run the benchmark once, so the page is never shown
        // as an empty list. Re-entering the page keeps whatever was loaded.
        if (Vm is { IsLoading: false, Items.Count: 0 } vm)
        {
            vm.LoadItemsCommand.Execute(null);

            if (BenchAutoRun.IsList && !_autoRunStarted)
            {
                _autoRunStarted = true;
                Dispatcher.Dispatch(() => AutoRunWarmAsync(vm));
            }
        }
    }

    private bool _autoRunStarted;

    /// <summary>
    /// BENCH_AUTORUN=list: press "Run benchmark" the same number of times as the
    /// manual protocol. Waits on CanRun (the button's own IsEnabled) through
    /// PropertyChanged, so nothing polls while a run is being timed.
    /// </summary>
    private async void AutoRunWarmAsync(BenchmarkListViewModel vm)
    {
        for (var i = 0; i < BenchAutoRun.ListWarmRuns; i++)
        {
            do
            {
                await WhenCanRunAsync(vm);
                await Task.Delay(BenchAutoRun.HumanPause);
            } while (!vm.CanRun);

            vm.LoadItemsCommand.Execute(null);
        }
        Console.WriteLine("LISTBENCH autorun done");
    }

    private static Task WhenCanRunAsync(BenchmarkListViewModel vm)
    {
        if (vm.CanRun)
            return Task.CompletedTask;

        var tcs = new TaskCompletionSource();
        void OnChanged(object? s, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(BenchmarkListViewModel.CanRun) && vm.CanRun)
            {
                vm.PropertyChanged -= OnChanged;
                tcs.TrySetResult();
            }
        }
        vm.PropertyChanged += OnChanged;
        return tcs.Task;
    }

    private void OnToggleRowsClicked(object sender, EventArgs e)
    {
        _richRows = !_richRows;
        ApplyRowTemplate();
    }

    private void ApplyRowTemplate()
    {
        var key = _richRows ? "RichRowTemplate" : "SimpleRowTemplate";
        if (Resources.TryGetValue(key, out var template) && template is DataTemplate dataTemplate)
            CollectionViewRef.ItemTemplate = dataTemplate;

        RowsToggleButton.Text = _richRows ? "Rows: rich" : "Rows: simple";
    }
}
