using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private bool _isRunning;
    private bool _isWorkPhase = true;
    private bool _hasStartedPhase;
    private int _workMinutes = 25;
    private int _breakMinutes = 5;
    private int _remainingSeconds = 25 * 60;
    private int _cycles;
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateDisplay();
        }

        if (_remainingSeconds > 0)
        {
            return;
        }

        if (_isWorkPhase)
        {
            _cycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _isWorkPhase = false;
            _hasStartedPhase = true;
            _remainingSeconds = GetBreakSeconds();
            UpdateDisplay();
        }
        else
        {
            _timer.Stop();
            _isRunning = false;
            _isWorkPhase = true;
            _hasStartedPhase = false;
            _remainingSeconds = GetWorkSeconds();
            StartPauseButton.Content = "Start";
            UpdateDisplay();
        }
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
            return;
        }

        if (!_hasStartedPhase)
        {
            SyncDurationsFromInputs();
            _remainingSeconds = _isWorkPhase ? GetWorkSeconds() : GetBreakSeconds();
            _hasStartedPhase = true;
        }

        _timer.Start();
        _isRunning = true;
        StartPauseButton.Content = "Pauza";
        UpdateDisplay();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _hasStartedPhase = false;
        SyncDurationsFromInputs();
        _remainingSeconds = GetWorkSeconds();
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void OnDurationTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (WorkMinutesBox is null || BreakMinutesBox is null || ValidationText is null ||
            PhaseText is null || TimerText is null || CyclesText is null)
        {
            return;
        }

        SyncDurationsFromInputs();

        if (!_isRunning && !_hasStartedPhase)
        {
            _remainingSeconds = _isWorkPhase ? GetWorkSeconds() : GetBreakSeconds();
            UpdateDisplay();
        }
    }

    private void SyncDurationsFromInputs()
    {
        bool workValid = TryParsePositiveMinutes(WorkMinutesBox.Text, out int parsedWork);
        if (workValid)
        {
            _workMinutes = parsedWork;
        }

        bool breakValid = TryParsePositiveMinutes(BreakMinutesBox.Text, out int parsedBreak);
        if (breakValid)
        {
            _breakMinutes = parsedBreak;
        }

        if (!workValid || !breakValid)
        {
            ValidationText.Text = "Podaj dodatnią liczbę całkowitą minut.";
            ValidationText.IsVisible = true;
        }
        else
        {
            ValidationText.Text = string.Empty;
            ValidationText.IsVisible = false;
        }
    }

    private static bool TryParsePositiveMinutes(string? text, out int minutes)
    {
        return int.TryParse(text?.Trim(), out minutes) && minutes > 0;
    }

    private int GetWorkSeconds() => _workMinutes * 60;

    private int GetBreakSeconds() => _breakMinutes * 60;

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;

        PhaseText.Text = _isWorkPhase ? "Praca" : "Przerwa";
        TimerText.Text = $"{minutes:00}:{seconds:00}";
        CyclesText.Text = $"Ukończone cykle: {_cycles}";
    }
}
