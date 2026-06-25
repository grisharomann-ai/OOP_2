using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Music
{
    public partial class MainWindow : Window
    {
        private DB db;
        private List<Instruments> instruments;
        private Instruments selectedInstrument;

        public MainWindow()
        {
            InitializeComponent();
            db = new DB();
            instruments = new List<Instruments>();
            
            SetupTypeSwitching();
            LoadInstruments();
            AttachEvents();
            SetupColorPicker();
        }

        private void SetupTypeSwitching()
        {
            RbAnalog.IsCheckedChanged += (s, e) => { if (RbAnalog.IsChecked == true) SwitchToAnalogMode(); };
            RbDigital.IsCheckedChanged += (s, e) => { if (RbDigital.IsChecked == true) SwitchToDigitalMode(); };
        }

        private void SwitchToAnalogMode()
        {
            AnalogPanel.IsVisible = true;
            DigitalPanel.IsVisible = false;
            RbModYes.IsChecked = false;
            RbModNo.IsChecked = true;
            CmbFilter.SelectedIndex = 0;
        }

        private void SwitchToDigitalMode()
        {
            AnalogPanel.IsVisible = false;
            DigitalPanel.IsVisible = true;
            TxtCount.Text = "";
            TxtTuning.Text = "";
        }

        private void SetupColorPicker()
        {
            CmbColor.SelectionChanged += (s, e) =>
            {
                var selected = CmbColor.SelectedItem as ComboBoxItem;
                if (selected?.Content != null)
                {
                    string color = selected.Content.ToString();
                    switch (color)
                    {
                        case "Белый": Background = new SolidColorBrush(Colors.White); break;
                        case "Голубой": Background = new SolidColorBrush(Colors.LightBlue); break;
                        case "Зелёный": Background = new SolidColorBrush(Colors.Green); break;
                        case "Серый": Background = new SolidColorBrush(Colors.DarkGray); break;
                    }
                }
            };
        }

        private void AttachEvents()
        {
            BtnLoad.Click += (s, e) => LoadInstruments();
            BtnAdd.Click += (s, e) => AddInstrument();
            BtnUpdate.Click += (s, e) => UpdateInstrument();
            BtnDelete.Click += async (s, e) => await DeleteInstrumentAsync();
            BtnActions.Click += (s, e) => ShowInstrumentActions();
            InstrumentsList.SelectionChanged += OnSelectionChanged;

            TxtName.TextChanged += (s, e) => ErrorName.IsVisible = false;
            TxtBrand.TextChanged += (s, e) => ErrorBrand.IsVisible = false;
            TxtYear.TextChanged += (s, e) => ErrorYear.IsVisible = false;
            TxtType.TextChanged += (s, e) => ErrorType.IsVisible = false;
        }

        private void ShowResultDialog(string title, string message)
        {
            var dialog = new Window
            {
                Title = title,
                Width = 400,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var panel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 15 };
            panel.Children.Add(new TextBlock
            {
                Text = message,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 14
            });
            var btnClose = new Button
            {
                Content = "OK",
                Width = 100,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
            };
            btnClose.Click += (s, e) => dialog.Close();
            panel.Children.Add(btnClose);

            dialog.Content = panel;
            dialog.ShowDialog(this);
        }

        private void AddActionButton(StackPanel panel, string text, Func<string> action, string title)
        {
            var btn = new Button { Content = text, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch };
            btn.Click += (s, e) =>
            {
                string result = action();
                ShowResultDialog(title, result);
            };
            panel.Children.Add(btn);
        }

        private void ShowInstrumentActions()
        {
            if (selectedInstrument == null)
            {
                ShowMessage("Выберите инструмент!", true);
                return;
            }

            var dialog = new Window
            {
                Title = $"Действия: {selectedInstrument.Name}",
                Width = 400,
                Height = 520,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var panel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 8 };
            panel.Children.Add(new TextBlock { Text = selectedInstrument.Name, FontSize = 16, FontWeight = FontWeight.Bold });
            panel.Children.Add(new TextBlock { Text = selectedInstrument.InstrumentType, Foreground = Brushes.Gray });
            panel.Children.Add(new Separator());

            if (selectedInstrument is Analog analog)
            {
                AddActionButton(panel, "playSound (override)", () => analog.playSound(), "Звук");
                AddActionButton(panel, "GetSoundDescription(override)", () => analog.GetSoundDescription(), "Описание звука");
                AddActionButton(panel, "tune (базовый)", () => {
            string result = analog.tune();          // меняет Tuning на "Настроен"
            db.UpdateInstrument(analog);            // сохраняем в БД
            return result;
        }, "Настройка");
                AddActionButton(panel, "DisplayBaseInfo (базовый)", () => analog.DisplayBaseInfo(), "Информация");
                AddActionButton(panel, "Расстроить (собственный)", () => {
                string result = analog.tuneInstrument();
                    db.UpdateInstrument(analog); // ← СОХРАНЯЕМ ИЗМЕНЕНИЯ В БД
                    return result;
                }           , "Расстройка");
                AddActionButton(panel, "cleanInstrument (собственный)", () => analog.cleanInstrument(), "Чистка");
            }
            else if (selectedInstrument is Digital digital)
            {
                AddActionButton(panel, "playSound (override)", () => digital.playSound(), "Звук");
                AddActionButton(panel, "GetSoundDescription (override)", () => digital.GetSoundDescription(), "Описание звука");
                AddActionButton(panel, "tune (базовый)", () => digital.tune(), "Настройка");
                AddActionButton(panel, "DisplayBaseInfo (базовый)", () => digital.DisplayBaseInfo(), "Информация");
                AddActionButton(panel, "updateSoftware (собственный)", () => digital.updateSoftware(), "Обновление");
                AddActionButton(panel, "savePreset (собственный)", () => digital.savePreset(), "Пресет");
            }

            var btnClose = new Button { Content = "Закрыть", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, Margin = new Avalonia.Thickness(0, 10, 0, 0) };
            btnClose.Click += (s, e) => dialog.Close();
            panel.Children.Add(btnClose);

            dialog.Content = panel;
            dialog.ShowDialog(this);
        }

        private void ShowMessage(string message, bool isError = false)
        {
            if (isError)
            {
                ErrorMessage.Text = message;
                ErrorMessage.IsVisible = true;
                StatusBar.Text = message;
                StatusBar.Foreground = new SolidColorBrush(Colors.Red);
            }
            else
            {
                ErrorMessage.IsVisible = false;
                StatusBar.Text = message;
                StatusBar.Foreground = new SolidColorBrush(Colors.Green);
            }

            if (isError)
            {
                var timer = new System.Timers.Timer(3000);
                timer.Elapsed += (s, e) =>
                {
                    Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        ErrorMessage.IsVisible = false;
                        StatusBar.Foreground = new SolidColorBrush(Colors.Green);
                    });
                    timer.Dispose();
                };
                timer.Start();
            }
        }

        private bool ValidateFields(out string name, out string brand, out int year, out string type)
        {
            name = TxtName.Text?.Trim() ?? "";
            brand = TxtBrand.Text?.Trim() ?? "";
            type = TxtType.Text?.Trim() ?? "";
            year = 0;

            bool isValid = true;
            if (string.IsNullOrWhiteSpace(name))
            {
                ErrorName.Text = "Название обязательно";
                ErrorName.IsVisible = true;
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(brand))
            {
                ErrorBrand.Text = "Бренд обязателен";
                ErrorBrand.IsVisible = true;
                isValid = false;
            }
            if (!int.TryParse(TxtYear.Text, out year) || year < 1500 || year > DateTime.Now.Year + 5)
            {
                ErrorYear.Text = $"Год от 1500 до {DateTime.Now.Year + 5}";
                ErrorYear.IsVisible = true;
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(type))
            {
                ErrorType.Text = "Тип обязателен (струнный/клавишный/духовой/ударный)";
                ErrorType.IsVisible = true;
                isValid = false;
            }
            return isValid;
        }

        private void LoadInstruments()
        {
            try
            {
                instruments = db.GetAllInstruments();
                var items = new List<string>();
                foreach (var inst in instruments)
                {
                    items.Add($"{inst.Name} - {inst.Brand} ({inst.Year}) - {inst.InstrumentType}");
                }
                InstrumentsList.ItemsSource = items;
                ShowMessage($"Загружено: {instruments.Count} инструментов");
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка загрузки: {ex.Message}", true);
            }
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InstrumentsList.SelectedIndex >= 0 && InstrumentsList.SelectedIndex < instruments.Count)
            {
                selectedInstrument = instruments[InstrumentsList.SelectedIndex];

                TxtName.Text = selectedInstrument.Name;
                TxtBrand.Text = selectedInstrument.Brand;
                TxtYear.Text = selectedInstrument.Year.ToString();

                if (selectedInstrument is Analog analog)
                {
                    RbAnalog.IsChecked = true;
                    SwitchToAnalogMode();
                    TxtCount.Text = analog.Count.ToString();
                    TxtTuning.Text = analog.Tuning;
                    TxtType.Text = analog.Type;   // ← заполняем
                    LblInfo.Text = $"Аналоговый | Струн/клавиш: {analog.Count} | Строй: {analog.Tuning} | Тип: {analog.Type}";
                }
                else if (selectedInstrument is Digital digital)
                {
                    RbDigital.IsChecked = true;
                    SwitchToDigitalMode();
                    RbModYes.IsChecked = digital.HasModulation;
                    RbModNo.IsChecked = !digital.HasModulation;

                    for (int i = 0; i < CmbFilter.Items.Count; i++)
                    {
                        var item = CmbFilter.Items[i] as ComboBoxItem;
                        if (item?.Content?.ToString() == digital.Filter)
                        {
                            CmbFilter.SelectedIndex = i;
                            break;
                        }
                    }
                    TxtType.Text = digital.Type;   // ← заполняем
                    LblInfo.Text = $"Цифровой | Модуляция: {(digital.HasModulation ? "есть" : "нет")} | Фильтр: {digital.Filter} | Тип: {digital.Type}";
                }

                ErrorName.IsVisible = false;
                ErrorBrand.IsVisible = false;
                ErrorYear.IsVisible = false;
                ErrorType.IsVisible = false;
                ErrorMessage.IsVisible = false;
            }
        }

        private void AddInstrument()
        {
            if (!ValidateFields(out string name, out string brand, out int year, out string type))
                return;

            try
            {
                if (RbAnalog.IsChecked == true)
                {
                    string countText = TxtCount.Text?.Trim();
                    string tuning = TxtTuning.Text?.Trim();

                    bool hasCount = int.TryParse(countText, out int count);
                    bool hasTuning = !string.IsNullOrWhiteSpace(tuning);

                    Analog analog;
                    if (!hasCount && !hasTuning)
                        analog = new Analog(name, brand, year, type);
                    else if (!hasTuning)
                        analog = new Analog(name, brand, year, type, count);
                    else
                        analog = new Analog(name, brand, year, type, count, tuning);

                    int id = db.AddInstrument(analog);
                    analog.Id = id;
                    db.AddAnalogInstrument(id, analog);
                    StatusBar.Text = $"Добавлен аналоговый: {name}";
                }
                else
                {
                    bool hasModulation = RbModYes.IsChecked == true;
                    string filter = (CmbFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Нет";

                    Digital digital;
                    if (!hasModulation && filter == "Нет")
                        digital = new Digital(name, brand, year, type);
                    else if (filter == "Нет")
                        digital = new Digital(name, brand, year, type, hasModulation);
                    else
                        digital = new Digital(name, brand, year, type, hasModulation, filter);

                    int id = db.AddInstrument(digital);
                    digital.Id = id;
                    db.AddDigitalInstrument(id, digital);
                    StatusBar.Text = $"Добавлен цифровой: {name}";
                }

                ClearFields();
                ErrorMessage.IsVisible = false;
            }
            catch (Exception ex)
            {
                ErrorMessage.Text = $"Ошибка добавления: {ex.Message}";
                ErrorMessage.IsVisible = true;
            }
        }

        private void UpdateInstrument()
        {
            if (selectedInstrument == null)
            {
                ShowMessage("Выберите инструмент для обновления", true);
                return;
            }

            if (!ValidateFields(out string name, out string brand, out int year, out string type))
                return;

            try
            {
                selectedInstrument.Name = name;
                selectedInstrument.Brand = brand;
                selectedInstrument.Year = year;

                if (selectedInstrument is Analog analog && RbAnalog.IsChecked == true)
                {
                    analog.Type = type;
                    analog.Count = int.TryParse(TxtCount.Text, out int c) ? c : 0;
                    analog.Tuning = TxtTuning.Text?.Trim() ?? "Стандартный";
                }
                else if (selectedInstrument is Digital digital && RbDigital.IsChecked == true)
                {
                    digital.Type = type;
                    digital.HasModulation = RbModYes.IsChecked == true;
                    digital.Filter = (CmbFilter.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Нет";
                }
                else
                {
                    ShowMessage("Нельзя изменить тип инструмента! Удалите и создайте заново.", true);
                    return;
                }

                db.UpdateInstrument(selectedInstrument);
                ShowMessage($"Обновлён: {selectedInstrument.Name}");
                LoadInstruments();
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка обновления: {ex.Message}", true);
            }
        }

        private async Task DeleteInstrumentAsync()
        {
            if (selectedInstrument == null)
            {
                ShowMessage("Выберите инструмент для удаления", true);
                return;
            }

            bool confirmed = await ConfirmAsync($"Удалить {selectedInstrument.Name}?");
            if (!confirmed) return;

            try
            {
                db.DeleteInstrument(selectedInstrument.Id);
                ShowMessage($"Удалён: {selectedInstrument.Name}");
                LoadInstruments();
                ClearFields();
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка удаления: {ex.Message}", true);
            }
        }

        private async Task<bool> ConfirmAsync(string message)
        {
            var tcs = new TaskCompletionSource<bool>();
            var dialog = new Window
            {
                Title = "Подтверждение",
                Width = 300,
                Height = 150,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            var panel = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 15 };
            panel.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });
            var btnPanel = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 10, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
            var yes = new Button { Content = "Да", Width = 60 };
            var no = new Button { Content = "Нет", Width = 60 };
            yes.Click += (s, e) => { tcs.SetResult(true); dialog.Close(); };
            no.Click += (s, e) => { tcs.SetResult(false); dialog.Close(); };
            btnPanel.Children.Add(yes);
            btnPanel.Children.Add(no);
            panel.Children.Add(btnPanel);
            dialog.Content = panel;
            await dialog.ShowDialog(this);
            return await tcs.Task;
        }

        private void ClearFields()
        {
            TxtName.Text = "";
            TxtBrand.Text = "";
            TxtYear.Text = "";
            TxtCount.Text = "";
            TxtTuning.Text = "";
            TxtType.Text = "";
            RbModNo.IsChecked = true;
            CmbFilter.SelectedIndex = 0;
            LblInfo.Text = "";
            ErrorName.IsVisible = false;
            ErrorBrand.IsVisible = false;
            ErrorYear.IsVisible = false;
            ErrorType.IsVisible = false;
            ErrorMessage.IsVisible = false;
            selectedInstrument = null;
            RbAnalog.IsChecked = true;
            SwitchToAnalogMode();
        }
    }
}