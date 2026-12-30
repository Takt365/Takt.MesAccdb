// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Accdb.Views
// 文件名称：TaktAccdbDownloadView.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：生产数据下载页代码隐藏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.Specialized;
using System.ComponentModel;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Takt.Models.Options;
using Takt.Accdb.ViewModels;
using Takt.Accdb.Controls;
using Takt.Accdb.Localization;
using Takt.Accdb.Services;
using Takt.Models.Common;
using Takt.Models.Helpers;

namespace Takt.Accdb.Views;

/// <summary>
/// 生产数据下载页。
/// </summary>
public sealed partial class TaktAccdbDownloadView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktAccdbDownloadViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktAccdbDownloadView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定视图模型。
    /// </summary>
    /// <param name="viewModel">
    /// 生产数据页视图模型。
    /// </param>
    public void Attach(TaktAccdbDownloadViewModel viewModel)
    {
        if (ViewModel is not null)
            ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
        ViewModel = viewModel;
        DataContext = viewModel;
        ViewModel.ExecutionLogs.PageItems.CollectionChanged -= OnExecutionLogsChanged;
        ViewModel.ExecutionLogs.PageItems.CollectionChanged += OnExecutionLogsChanged;
        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        SyncScheduleButton();
    }

    /// <summary>
    /// 定时开关变化后同步按钮图标与样式。
    /// </summary>
    /// <param name="sender">
    /// 视图模型。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    /// <remarks>
    /// 定时用 Clock 与绿色样式，停止用 Stop 与红色样式。
    /// </remarks>
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TaktAccdbDownloadViewModel.IsScheduleOn) or nameof(TaktAccdbDownloadViewModel.ScheduleButtonText))
            SyncScheduleButton();
    }

    /// <summary>
    /// 按定时开关刷新定时按钮图标与颜色。
    /// </summary>
    /// <remarks>
    /// 未开启使用 ScheduleButtonStyle，已开启使用 ScheduleStopButtonStyle。
    /// </remarks>
    private void SyncScheduleButton()
    {
        var scheduleOn = ViewModel.IsScheduleOn;
        icoSchedule.Symbol = scheduleOn ? Symbol.Stop : Symbol.Clock;
        var styleKey = scheduleOn ? "ScheduleStopButtonStyle" : "ScheduleButtonStyle";
        btnSchedule.Style = (Style)Application.Current.Resources[styleKey];
    }

    /// <summary>
    /// 执行日志新增后滚动到最后一行。
    /// </summary>
    /// <param name="sender">
    /// 当前页日志集合。
    /// </param>
    /// <param name="e">
    /// 集合变更。
    /// </param>
    private void OnExecutionLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (ViewModel.ExecutionLogs.PageItems.Count == 0)
            return;
        if (!CanScrollExecutionLog())
            return;

        var item = ViewModel.ExecutionLogs.PageItems[^1];
        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () => ScrollExecutionLogIntoView(item));
    }

    /// <summary>
    /// 把指定执行日志行滚进可见区域。
    /// </summary>
    /// <param name="item">
    /// 当前页最后一行日志。
    /// </param>
    /// <remarks>
    /// 集合刚 Reset 或刚追加时立刻 ScrollIntoView，DataGrid 行模板会抛出 Invalid row index。
    /// 延后到布局完成后再滚动，滚动失败只记调试日志，不影响手工执行。
    /// </remarks>
    private void ScrollExecutionLogIntoView(string item)
    {
        try
        {
            if (!CanScrollExecutionLog())
                return;
            if (ViewModel.ExecutionLogs.PageItems.Count == 0)
                return;
            if (!ViewModel.ExecutionLogs.PageItems.Contains(item))
                return;
            ucExecutionLogTable.Grid.ScrollIntoView(item, null);
        }
        catch (Exception ex)
        {
            Serilog.Log.Debug(ex, "执行日志滚动到末行失败");
        }
    }

    /// <summary>
    /// 执行日志表当前是否可以滚动。
    /// </summary>
    /// <returns>
    /// 页面可见且表格已完成布局时为 true。
    /// </returns>
    /// <remarks>
    /// 系统设置页测试 FTP 时，定时任务页处于折叠状态。
    /// 此时对零尺寸表格 ScrollIntoView 会触发 Measure 失败。
    /// </remarks>
    private bool CanScrollExecutionLog()
    {
        if (Visibility != Visibility.Visible || !IsLoaded)
            return false;
        var grid = ucExecutionLogTable.Grid;
        return grid is not null
            && grid.Visibility == Visibility.Visible
            && grid.IsLoaded
            && grid.ActualWidth > 0
            && grid.ActualHeight > 0;
    }

    /// <summary>
    /// 打开定时任务设置或停止当前定时。
    /// </summary>
    /// <param name="sender">
    /// 定时按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    /// <remarks>
    /// 设置对话框主按钮 OkButtonStyle，关闭按钮 CloseButtonStyle。时间加减 RepeatUpButtonStyle / RepeatDownButtonStyle。
    /// </remarks>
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
            Header = TaktLocalizer.T("ui.text.settings.message"),
            MaxColumns = 4,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        modeButtons.Items.Add(TaktLocalizer.T("ui.text.once.message"));
        modeButtons.Items.Add(TaktLocalizer.T("ui.text.everyday.message"));
        modeButtons.Items.Add(TaktLocalizer.T("ui.text.weekly.message"));
        modeButtons.Items.Add(TaktLocalizer.T("ui.text.monthly.message"));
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
            DateFormat = TaktCultureFormat.WinUiDateFormat,
            PlaceholderText = "ui.text.selectdate.message",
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
        ApplyControlStyle(upButton, "RepeatUpButtonStyle");
        ApplyControlStyle(downButton, "RepeatDownButtonStyle");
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
            Text = "ui.text.start.message",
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
        var weekNames = new[] { "ui.text.sunday.message", "ui.text.monday.message", "ui.text.tuesday.message", "ui.text.wednesday.message", "ui.text.thursday.message", "ui.text.friday.message", "ui.text.saturday.message" };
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
        weekPanel.Children.Add(new TextBlock { Text = "ui.text.weekly.message" });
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
        var monthLabel = new TextBlock { Text = "ui.text.monthly.message", VerticalAlignment = VerticalAlignment.Center };
        var dayLabel = new TextBlock { Text = "ui.text.day.message", VerticalAlignment = VerticalAlignment.Center };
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
                0 => "ui.text.executeonceatthespecifieddateandtime.message",
                2 => "ui.text.executedontheselectedweekdayandstarttime.message",
                3 => "ui.text.executedonthespecifieddateandstarttimeof.message",
                _ => "ui.text.executeatstarttimeeverydaystartingfromstartdate.message"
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

        var commands = TaktDialogCommandBar.Create("ui.text.ok.message", "ui.text.ok.hint", "ui.text.cancel.label", TaktLocalizer.DiscardAndCloseHint("ui.text.scheduledtasks.menu"));
        var dialog = new ContentDialog
        {
            Title = "ui.text.scheduledtasks.menu",
            Content = TaktDialogCommandBar.Wrap(panel, commands),
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        commands.Bind(dialog);
        await TaktContentDialogHelper.ShowAsync(dialog);
        if (commands.Result != ContentDialogResult.Primary)
            return;
        if (datePicker.Date is null)
        {
            ViewModel.ShowScheduleMessage("ui.text.pleaseselectastartdate.required");
            return;
        }
        if (!TryParseTime(timeBox.Text, out timeValue))
        {
            ViewModel.ShowScheduleMessage("ui.text.pleaseenterthevalidtimeintheformathhmmss.required");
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

    /// <summary>
    /// 弹出手工压缩年月并压缩一次。
    /// </summary>
    /// <param name="sender">
    /// 压缩按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    /// <remarks>
    /// 主按钮 CompressButtonStyle，关闭按钮 CloseButtonStyle。
    /// </remarks>
    private async void OnCompressClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanCompress)
            return;

        var defaultMonth = DateTime.Now.AddMonths(-1);
        var yearBox = new ComboBox
        {
            Header = "ui.text.year.message",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            MinWidth = 120
        };
        for (var y = DateTime.Now.Year; y >= DateTime.Now.Year - 10; y--)
            yearBox.Items.Add(y);
        yearBox.SelectedItem = defaultMonth.Year;

        var monthBox = new ComboBox
        {
            Header = "ui.text.month.message",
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
            Text = "ui.text.onlycompresstheselectedmonthandgeneratey.message",
            TextWrapping = TextWrapping.WrapWholeWords,
            Foreground = (Microsoft.UI.Xaml.Media.Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
        });

        var commands = TaktDialogCommandBar.Create("ui.text.compression.label", "ui.text.compression.hint", "ui.text.cancel.label", TaktLocalizer.DiscardAndCloseHint("ui.text.compression.label"));
        var dialog = new ContentDialog
        {
            Title = "ui.text.manualcompression.message",
            Content = TaktDialogCommandBar.Wrap(panel, commands),
            XamlRoot = XamlRoot
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        commands.Bind(dialog);
        await TaktContentDialogHelper.ShowAsync(dialog);
        if (commands.Result != ContentDialogResult.Primary)
            return;
        if (yearBox.SelectedItem is not int year || monthBox.SelectedItem is not int month)
        {
            ViewModel.ShowScheduleMessage("ui.text.pleaseselectayearandmonth.required");
            return;
        }

        await ViewModel.RunCompressManualAsync(year, month);
    }

    /// <summary>
    /// 给控件套用资源样式。
    /// </summary>
    /// <param name="control">
    /// 目标控件。
    /// </param>
    /// <param name="styleKey">
    /// 样式资源键。
    /// </param>
    /// <remarks>
    /// 资源缺失时保留控件默认外观。
    /// </remarks>
    private static void ApplyControlStyle(FrameworkElement control, string styleKey)
    {
        if (Application.Current?.Resources.TryGetValue(styleKey, out var styleObj) == true
            && styleObj is Style style)
            control.Style = style;
    }

    /// <summary>
    /// 将时间格式化为 HH:mm:ss。
    /// </summary>
    /// <param name="time">
    /// 时间。
    /// </param>
    /// <returns>
    /// 格式化文本。
    /// </returns>
    private static string FormatTime(TimeSpan time)
        => $"{time.Hours:00}:{time.Minutes:00}:{time.Seconds:00}";

    /// <summary>
    /// 解析 HH:mm:ss 时间。
    /// </summary>
    /// <param name="text">
    /// 输入文本。
    /// </param>
    /// <param name="time">
    /// 解析成功时的时间。
    /// </param>
    /// <returns>
    /// 解析成功则为 true。
    /// </returns>
    private static bool TryParseTime(string text, out TimeSpan time)
    {
        time = default;
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return false;
        if (!TaktDateHelper.TryParseClock(text.Trim(), out time)
            && !TimeSpan.TryParse(text.Trim(), out time))
            return false;
        return time >= TimeSpan.Zero && time < TimeSpan.FromDays(1);
    }

    /// <summary>
    /// 按光标位置判断时、分、秒段。
    /// </summary>
    /// <param name="caret">
    /// 光标位置。
    /// </param>
    /// <returns>
    /// 0=时，1=分，2=秒。
    /// </returns>
    private static int SegmentFromCaret(int caret)
    {
        if (caret <= 2)
            return 0;
        if (caret <= 5)
            return 1;
        return 2;
    }

    /// <summary>
    /// 选中时间文本中的指定段。
    /// </summary>
    /// <param name="timeBox">
    /// 时间输入框。
    /// </param>
    /// <param name="segment">
    /// 0=时，1=分，2=秒。
    /// </param>
    private static void SelectTimeSegment(TextBox timeBox, int segment)
    {
        timeBox.Select(segment * 3, 2);
    }
}
