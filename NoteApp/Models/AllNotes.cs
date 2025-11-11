using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoteApp.Models
{
    internal class AllNotes
    {
        public ObservableCollection<NoteApp> NoteApp { get; set; } = new ObservableCollection<NoteApp>();
        public AllNotes() => LoadNotes();
        public void LoadNotes()
        {
            NoteApp.Clear();

            // Get the folder where the notes are stored.
            string appDataPath = FileSystem.AppDataDirectory;

            // Use LINQ extensions to load the *.notes.txt files.
            IEnumerable<NoteApp> notes = Directory
                .EnumerateFiles(appDataPath, "*.notes.txt")
                // Each file name is used to create a new Note
                .Select(filename => new NoteApp()
                {
                    Filename = filename,
                    Text = File.ReadAllText(filename),
                    Date = File.GetLastWriteTime(filename)
                })
                // With the final collection of notes, order them by date
                .OrderBy(note => note.Date);

            // Add each note into the ObservableCollection
            foreach (NoteApp note in notes)
                NoteApp.Add(note);
        }
    }
}
