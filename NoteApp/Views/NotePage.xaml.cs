using System;
using System.IO;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace NoteApp.Views
{
    [QueryProperty(nameof(ItemId), nameof(ItemId))]
    public partial class NotePage : ContentPage
    {
        private string? _itemId;
        public string? ItemId
        {
            get => _itemId;
            set
            {
                _itemId = value;
                if (!string.IsNullOrEmpty(_itemId))
                    LoadNote(_itemId);
            }
        }

        public NotePage()
        {
            InitializeComponent();

            string appDataPath = FileSystem.AppDataDirectory;
            string randomFileName = $"{Path.GetRandomFileName()}.notes.txt";
            LoadNote(Path.Combine(appDataPath, randomFileName));
        }

        private void LoadNote(string fileName)
        {
            var noteModel = new Models.NoteApp
            {
                Filename = fileName
            };

            if (File.Exists(fileName))
            {
                noteModel.Date = File.GetCreationTime(fileName);
                noteModel.Text = File.ReadAllText(fileName);
            }

            BindingContext = noteModel;
        }

        private async void SaveButtonClicked(object sender, EventArgs e)
        {
            if (BindingContext is Models.NoteApp note)
            {
                File.WriteAllText(note.Filename, note.Text);
                await Shell.Current.GoToAsync("..");
            }
        }

        private async void DeleteButtonClicked(object sender, EventArgs e)
        {
            if (BindingContext is Models.NoteApp note)
            {
                if (File.Exists(note.Filename))
                    File.Delete(note.Filename);

                await Shell.Current.GoToAsync("..");
            }
        }
    }
}
