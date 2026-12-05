using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace UsersDirectoryApp;

public partial class MainWindow : Window
{
    private readonly UserApiService _apiService = new();
    private readonly ObservableCollection<UserModel> _users = new();

    private readonly Button _loadButton;
    private readonly TextBlock _countText;
    private readonly ListBox _usersListBox;
    private readonly TextBlock _nameValueText;
    private readonly TextBlock _emailValueText;
    private readonly TextBlock _cityValueText;
    private readonly TextBlock _statusText;

    public MainWindow()
    {
        Title = "Довідник користувачів (REST API + JSON)";
        Width = 640;
        Height = 460;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        var rootGrid = new Grid
        {
            RowDefinitions = new RowDefinitions("Auto, Auto, *, Auto"),
            Margin = new Thickness(20)
        };

        // Заголовок
        var header = new TextBlock
        {
            Text = "Довідник користувачів",
            FontSize = 20,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(0, 0, 0, 12)
        };
        Grid.SetRow(header, 0);

        // Кнопка завантаження та лічильник
        var topPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 15,
            Margin = new Thickness(0, 0, 0, 12)
        };
        Grid.SetRow(topPanel, 1);

        _loadButton = new Button
        {
            Content = "Завантажити користувачів",
            Padding = new Thickness(16, 8),
            FontWeight = FontWeight.SemiBold,
            Background = Brush.Parse("#D6EAF8")
        };
        _loadButton.Click += OnLoadUsersClick;

        _countText = new TextBlock
        {
            Text = "Отримано користувачів: 0",
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeight.SemiBold
        };

        topPanel.Children.Add(_loadButton);
        topPanel.Children.Add(_countText);

        // Основна область: зліва список, справа картка вибраного користувача
        var contentGrid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("1.1*, 1.2*"),
            Margin = new Thickness(0, 0, 0, 12)
        };
        Grid.SetRow(contentGrid, 2);

        _usersListBox = new ListBox
        {
            ItemsSource = _users,
            BorderBrush = Brush.Parse("#BDC3C7"),
            BorderThickness = new Thickness(1),
            Margin = new Thickness(0, 0, 15, 0)
        };
        _usersListBox.SelectionChanged += OnUserSelected;
        Grid.SetColumn(_usersListBox, 0);

        // Картка деталей вибраного користувача
        var detailsBorder = new Border
        {
            BorderBrush = Brush.Parse("#BDC3C7"),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Padding = new Thickness(16),
            Background = Brush.Parse("#F8F9F9")
        };
        Grid.SetColumn(detailsBorder, 1);

        var detailsPanel = new StackPanel { Spacing = 10 };

        detailsPanel.Children.Add(new TextBlock
        {
            Text = "Вибраний користувач:",
            FontSize = 16,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(0, 0, 0, 4)
        });

        _nameValueText = new TextBlock { Text = "Ім’я: —", FontSize = 14, TextWrapping = TextWrapping.Wrap };
        _emailValueText = new TextBlock { Text = "Email: —", FontSize = 14, TextWrapping = TextWrapping.Wrap };
        _cityValueText = new TextBlock { Text = "Місто: —", FontSize = 14, TextWrapping = TextWrapping.Wrap };

        detailsPanel.Children.Add(_nameValueText);
        detailsPanel.Children.Add(_emailValueText);
        detailsPanel.Children.Add(_cityValueText);

        detailsBorder.Child = detailsPanel;

        contentGrid.Children.Add(_usersListBox);
        contentGrid.Children.Add(detailsBorder);

        // Рядок стану внизу
        _statusText = new TextBlock
        {
            Text = "Статус: Очікування завантаження даних...",
            FontSize = 13,
            FontWeight = FontWeight.SemiBold,
            Foreground = Brushes.DimGray
        };
        Grid.SetRow(_statusText, 3);

        rootGrid.Children.Add(header);
        rootGrid.Children.Add(topPanel);
        rootGrid.Children.Add(contentGrid);
        rootGrid.Children.Add(_statusText);

        Content = rootGrid;
    }

    private async void OnLoadUsersClick(object? sender, RoutedEventArgs e)
    {
        _loadButton.IsEnabled = false;
        _statusText.Text = "Статус: Завантаження даних із сервера...";
        _statusText.Foreground = Brushes.DarkBlue;

        try
        {
            var loadedUsers = await _apiService.FetchUsersAsync();

            _users.Clear();
            foreach (var user in loadedUsers)
            {
                _users.Add(user);
            }

            _countText.Text = $"Отримано користувачів: {_users.Count}";
            _statusText.Text = "Статус: Дані успішно завантажено.";
            _statusText.Foreground = Brushes.DarkGreen;

            if (_users.Count > 0)
            {
                _usersListBox.SelectedIndex = 0;
            }
        }
        catch (HttpRequestException ex)
        {
            _statusText.Text = $"Помилка мережі або сервера: {ex.Message}";
            _statusText.Foreground = Brushes.Red;
        }
        catch (JsonException)
        {
            _statusText.Text = "Помилка: Отримано некоректний формат JSON від сервера.";
            _statusText.Foreground = Brushes.Red;
        }
        catch (Exception ex)
        {
            _statusText.Text = $"Непередбачена помилка: {ex.Message}";
            _statusText.Foreground = Brushes.Red;
        }
        finally
        {
            _loadButton.IsEnabled = true;
        }
    }

    private void OnUserSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (_usersListBox.SelectedItem is UserModel selectedUser)
        {
            _nameValueText.Text = $"Ім’я: {selectedUser.Name}";
            _emailValueText.Text = $"Email: {selectedUser.Email}";
            _cityValueText.Text = $"Місто: {selectedUser.Address?.City ?? "Не вказано"}";
        }
        else
        {
            _nameValueText.Text = "Ім’я: —";
            _emailValueText.Text = "Email: —";
            _cityValueText.Text = "Місто: —";
        }
    }
}
