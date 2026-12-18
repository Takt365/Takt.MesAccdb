using System.Collections.Specialized;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Takt.Models.Options;
using Takt.Wpf.Helpers;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktEcnDownloadView : UserControl
{
    public TaktEcnDownloadViewModel ViewModel { get; private set; } = null!;

    public TaktEcnDownloadView()
    {
        InitializeComponent();
    }

    public void Attach(TaktEcnDownloadViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
        ViewModel.ExecutionLogs.CollectionChanged -= OnExecutionLogsChanged;
        ViewModel.ExecutionLogs.CollectionChanged += OnExecutionLogsChanged;
    }

    private void OnExecutionLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (ExecutionLogList.Items.Count == 0)
            return;
        ExecutionLogList.ScrollIntoView(ExecutionLogList.Items[^1]);
    }

    private async void OnScheduleClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanToggleSchedule)
            return;

        if (ViewModel.IsScheduleOn)
        {
            ViewModel.StopSchedule();
            return;
        }

        TaktTaskOptions current;
        if (!ViewModel.TryLoadSavedTask(out current))
            current = ViewModel.CreateFirstTimeTask();

        var startDate = current.Date.Date;
        var startAt = new DateTimeOffset(DateTime.SpecifyKind(startDate, DateTimeKind.Local));

        var modeButtons = new RadioButtons
        {
            Header = "设置",
            MaxColumns = 4,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        modeButtons.Items.Add("一次");
        modeButtons.Items.Add("每天");
        modeButtons.Items.Add("每周");
        modeButtons.Items.Add("每月");
        modeButtons.SelectedIndex = current.Mode switch
        {
            TaktTaskOptions.ModeOnce => 0,
            TaktTaskOptions.ModeWeekly => 2,
            TaktTaskOptions.ModeMonthly => 3,
            _ => 1
        };

        var datePicker = new CalendarDatePicker
        {
            Date = startAt,
            DateFormat = "{year.full}/{month.integer(2)}/{day.integer(2)}",
            PlaceholderText = "选择日期",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 180
        };

        var timeValue = current.Time;
        var timeBox = new TextBox
        {
            Text = FormatTime(timeValue),
            IsReadOnly = false,
            MaxLength = 8,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch
        };
        var timeSegment = 0;
        SelectTimeSegment(timeBox, timeSegment);

        void ApplyTimeText()
        {
            timeBox.Text = FormatTime(timeValue);
            SelectTimeSegment(timeBox, timeSegment);
        }

        void AdjustTime(int delta)
        {
            timeValue = timeSegment switch
            {
                1 => new TimeSpan(timeValue.Hours, (timeValue.Minutes + delta + 60) % 60, timeValue.Seconds),
                2 => new TimeSpan(timeValue.Hours, timeValue.Minutes, (timeValue.Seconds + delta + 60) % 60),
                _ => new TimeSpan((timeValue.Hours + delta + 24) % 24, timeValue.Minutes, timeValue.Seconds)
            };
            ApplyTimeText();
        }

        timeBox.GotFocus += (_, _) => SelectTimeSegment(timeBox, timeSegment);
        timeBox.PointerReleased += (_, _) =>
        {
            timeSegment = SegmentFromCaret(timeBox.SelectionStart);
            SelectTimeSegment(timeBox, timeSegment);
        };
        timeBox.KeyDown += (_, args) =>
        {
            if (args.Key == Windows.System.VirtualKey.Left)
            {
                timeSegment = Math.Max(0, timeSegment - 1);
                SelectTimeSegment(timeBox, timeSegment);
                args.Handled = true;
            }
            else if (args.Key == Windows.System.VirtualKey.Right)
            {
                timeSegment = Math.Min(2, timeSegment + 1);
                SelectTimeSegment(timeBox, timeSegment);
                args.Handled = true;
            }
            else if (args.Key == Windows.System.VirtualKey.Up)
            {
                AdjustTime(1);
                args.Handled = true;
            }
            else if (args.Key == Windows.System.VirtualKey.Down)
            {
                AdjustTime(-1);
                args.Handled = true;
            }
        };
        timeBox.LostFocus += (_, _) =>
        {
            if (TryParseTime(timeBox.Text, out var parsed))
                timeValue = parsed;
            ApplyTimeText();
        };

        var upButton = new RepeatButton
        {
            Content = "▴",
            Width = 20,
            Height = 16,
            Padding = new Thickness(0),
            FontSize = 10
        };
        var downButton = new RepeatButton
        {
            Content = "▾",
            Width = 20,
            Height = 16,
            Padding = new Thickness(0),
            FontSize = 10
        };
        upButton.Click += (_, _) => AdjustTime(1);
        downButton.Click += (_, _) => AdjustTime(-1);

        var spinPanel = new StackPanel { Width = 20 };
        spinPanel.Children.Add(upButton);
        spinPanel.Children.Add(downButton);

        var timeEditor = new Grid { Height = 32 };
        timeEditor.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        timeEditor.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(20) });
        Grid.SetColumn(spinPanel, 1);
        timeEditor.Children.Add(timeBox);
        timeEditor.Children.Add(spinPanel);

        var startRow = new Grid { ColumnSpacing = 12, Margin = new Thickness(0, 4, 0, 0) };
        startRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(56) });
        startRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        startRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
        var startLabel = new TextBlock
        {
            Text = "开始",
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetColumn(datePicker, 1);
        Grid.SetColumn(timeEditor, 2);
        startRow.Children.Add(startLabel);
        startRow.Children.Add(datePicker);
        startRow.Children.Add(timeEditor);

        var weekDays = current.ParseWeekDays();
        if (weekDays.Length == 0)
            weekDays = [(int)startDate.DayOfWeek];

        var weekBoxes = new CheckBox[7];
        var weekOrder = new[] { 1, 2, 3, 4, 5, 6, 0 };
        var weekNames = new[] { "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六" };
        var weekGrid = new Grid { ColumnSpacing = 8, RowSpacing = 4 };
        for (var c = 0; c < 4; c++)
            weekGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        weekGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        weekGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        for (var i = 0; i < weekOrder.Length; i++)
        {
            var day = weekOrder[i];
            weekBoxes[day] = new CheckBox
            {
                Content = weekNames[day],
                IsChecked = weekDays.Contains(day),
                MinWidth = 0
            };
            Grid.SetRow(weekBoxes[day], i / 4);
            Grid.SetColumn(weekBoxes[day], i % 4);
            weekGrid.Children.Add(weekBoxes[day]);
        }

        var weekPanel = new StackPanel { Spacing = 8, Margin = new Thickness(56, 0, 0, 0) };
        weekPanel.Children.Add(new TextBlock { Text = "每周" });
        weekPanel.Children.Add(weekGrid);

        var monthDayBox = new ComboBox
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            MinWidth = 80,
            Width = 80
        };
        for (var day = 1; day <= 31; day++)
            monthDayBox.Items.Add(day);
        var selectedMonthDay = current.MonthDay is >= 1 and <= 31 ? current.MonthDay : startDate.Day;
        monthDayBox.SelectedItem = selectedMonthDay;

        var monthRow = new Grid { ColumnSpacing = 12, Margin = new Thickness(56, 0, 0, 0) };
        monthRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        monthRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        monthRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var monthLabel = new TextBlock { Text = "每月", VerticalAlignment = VerticalAlignment.Center };
        var dayLabel = new TextBlock { Text = "日", VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(monthDayBox, 1);
        Grid.SetColumn(dayLabel, 2);
        monthRow.Children.Add(monthLabel);
        monthRow.Children.Add(monthDayBox);
        monthRow.Children.Add(dayLabel);

        var recurHint = new TextBlock
        {
            Margin = new Thickness(56, 0, 0, 0),
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        };

        void ApplyModeVisibility()
        {
            weekPanel.Visibility = modeButtons.SelectedIndex == 2 ? Visibility.Visible : Visibility.Collapsed;
            monthRow.Visibility = modeButtons.SelectedIndex == 3 ? Visibility.Visible : Visibility.Collapsed;
            recurHint.Text = modeButtons.SelectedIndex switch
            {
                0 => "在指定日期和时间执行一次。",
                2 => "在选定的星期、开始时间执行。",
                3 => "在每月指定日期、开始时间执行。",
                _ => "从开始日期起，每天在开始时间执行。"
            };
        }

        modeButtons.SelectionChanged += (_, _) => ApplyModeVisibility();
        ApplyModeVisibility();

        var panel = new StackPanel { Spacing = 12, Width = 460 };
        panel.Children.Add(modeButtons);
        panel.Children.Add(startRow);
        panel.Children.Add(recurHint);
        panel.Children.Add(weekPanel);
        panel.Children.Add(monthRow);

        var dialog = new ContentDialog
        {
            Title = "定时任务",
            Content = panel,
            PrimaryButtonText = "确定",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        var result = await dialog.ShowAsync();
        if (result != ContentDialogResult.Primary)
            return;
        if (datePicker.Date is null)
        {
            ViewModel.ShowScheduleMessage("请选择开始日期。");
            return;
        }
        if (!TryParseTime(timeBox.Text, out timeValue))
        {
            ViewModel.ShowScheduleMessage("请输入有效时间，格式 HH:mm:ss。");
            return;
        }

        var mode = modeButtons.SelectedIndex switch
        {
            0 => TaktTaskOptions.ModeOnce,
            2 => TaktTaskOptions.ModeWeekly,
            3 => TaktTaskOptions.ModeMonthly,
            _ => TaktTaskOptions.ModeDaily
        };
        var selectedDays = weekBoxes
            .Select((box, index) => box.IsChecked == true ? index : -1)
            .Where(index => index >= 0)
            .ToArray();
        var monthDay = monthDayBox.SelectedItem is int dayValue ? dayValue : datePicker.Date.Value.Day;

        ViewModel.StartSchedule(new TaktTaskOptions
        {
            Mode = mode,
            Date = datePicker.Date.Value.LocalDateTime.Date,
            Time = timeValue,
            WeekDays = string.Join(",", selectedDays),
            MonthDay = monthDay
        });
    }

    private async void OnCompressClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanManualOrTest)
            return;

        var defaultMonth = DateTime.Now.AddMonths(-1);
        var yearBox = new ComboBox
        {
            Header = "年",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 120
        };
        for (var y = DateTime.Now.Year; y >= DateTime.Now.Year - 10; y--)
            yearBox.Items.Add(y);
        yearBox.SelectedItem = defaultMonth.Year;

        var monthBox = new ComboBox
        {
            Header = "月",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 100
        };
        for (var m = 1; m <= 12; m++)
            monthBox.Items.Add(m);
        monthBox.SelectedItem = defaultMonth.Month;

        var row = new Grid { ColumnSpacing = 12 };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(monthBox, 1);
        row.Children.Add(yearBox);
        row.Children.Add(monthBox);

        var panel = new StackPanel { Spacing = 12, Width = 320 };
        panel.Children.Add(row);
        panel.Children.Add(new TextBlock
        {
            Text = "只压缩所选月份，生成 yyyyMM_manual.zip；已存在则加序号，不覆盖。",
            TextWrapping = TextWrapping.WrapWholeWords,
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        });

        var dialog = new ContentDialog
        {
            Title = "手工压缩",
            Content = panel,
            PrimaryButtonText = "压缩",
            CloseButtonText = "取消",
            DefaultButton = ContentDialogButton.Primary,
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        var result = await dialog.ShowAsync();
        if (result != ContentDialogResult.Primary)
            return;
        if (yearBox.SelectedItem is not int year || monthBox.SelectedItem is not int month)
        {
            ViewModel.ShowScheduleMessage("请选择年月。");
            return;
        }

        await ViewModel.RunCompressManualAsync(year, month);
    }

    private static string FormatTime(TimeSpan time)
        => $"{time.Hours:00}:{time.Minutes:00}:{time.Seconds:00}";

    private static bool TryParseTime(string text, out TimeSpan time)
    {
        time = default;
        if (string.IsNullOrWhiteSpace(text))
            return false;
        if (!TimeSpan.TryParseExact(text.Trim(), @"hh\:mm\:ss", null, out time)
            && !TimeSpan.TryParse(text.Trim(), out time))
            return false;
        return time >= TimeSpan.Zero && time < TimeSpan.FromDays(1);
    }

    private static int SegmentFromCaret(int caret)
    {
        if (caret <= 2)
            return 0;
        if (caret <= 5)
            return 1;
        return 2;
    }

    private static void SelectTimeSegment(TextBox timeBox, int segment)
    {
        timeBox.Select(segment * 3, 2);
    }
}
