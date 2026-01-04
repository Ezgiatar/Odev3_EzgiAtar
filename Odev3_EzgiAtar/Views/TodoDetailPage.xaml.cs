using Odev3_EzgiAtar.Models;
using Odev3_EzgiAtar.Services;

namespace Odev3_EzgiAtar.Views
{
    public partial class TodoDetailPage : ContentPage
    {
        private TodoService _service;
        private TodoItem? _existingItem; // Düzeltme: ? ekledik

        // Parametreyi nullable yaptýk
        public TodoDetailPage(TodoItem? item = null)
        {
            InitializeComponent();
            _service = new TodoService();
            _existingItem = item;

            if (_existingItem != null)
            {
                TitleEntry.Text = _existingItem.Title;
                DescEntry.Text = _existingItem.Description;
                DatePickerControl.Date = _existingItem.Date;
                TimePickerControl.Time = _existingItem.Date.TimeOfDay;
            }
        }

        private async void SaveButton_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleEntry.Text))
            {
                await DisplayAlert("Hata", "Lütfen bir baþlýk girin.", "Tamam");
                return;
            }

            DateTime selectedDate = DatePickerControl.Date;
            TimeSpan selectedTime = TimePickerControl.Time;
            DateTime finalDateTime = selectedDate + selectedTime;

            if (_existingItem == null)
            {
                var newItem = new TodoItem
                {
                    Title = TitleEntry.Text,
                    Description = DescEntry.Text,
                    Date = finalDateTime,
                    IsDone = false
                };
                await _service.AddTodoAsync(newItem);
            }
            else
            {
                _existingItem.Title = TitleEntry.Text;
                _existingItem.Description = DescEntry.Text;
                _existingItem.Date = finalDateTime;

                await _service.UpdateTodoAsync(_existingItem);
            }

            await Navigation.PopAsync();
        }
    }
}