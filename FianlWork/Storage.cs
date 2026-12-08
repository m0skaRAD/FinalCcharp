using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.IO;

namespace FinalWork
{
    internal class Storage
    {
        private List<NoteItem> notes = new List<NoteItem>();
        private Logger logger = new Logger();

        #region Add&Delete
        public void AddNote(NoteItem note)
        {
            if (note == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Failed to add a note: empty input";
                logger.MakeALog(log1);
                return;
            }
            notes.Add(note);
            string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{note.GetId()} ('{note.GetTitle()}') was added";
            logger.MakeALog(log);
        }
        public void DeleteNote(NoteItem note)
        {
            if (note == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Failed to delete a note: empty input";
                logger.MakeALog(log1);
                return;
            }
            if (!(notes.Contains(note)))
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Failed to delete a note: note was not found";
                logger.MakeALog(log1);
                return;
            }
            string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{note.GetId()} ('{note.GetTitle()}') was deleted";
            notes.Remove(note);
            logger.MakeALog(log);
        }
        public void DeleteNote(long ID)
        {
            NoteItem? note = notes.Find(n => n != null && n.GetId() == ID);
            if (note == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Failed to delete a note: note was not found";
                logger.MakeALog(log1);
                return;
            }
            string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{note.GetId()} ('{note.GetTitle()}') was deleted";
            notes.Remove(note);
            logger.MakeALog(log);
        }
        public void DeleteNote(string Title)
        {
            if (Title == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Failed to delete a note: empty input";
                logger.MakeALog(log1);
                return;
            }
            NoteItem? note = notes.Find(n => n != null && n.GetTitle().Trim().ToLower() == Title.Trim().ToLower());
            if (note == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Failed to delete a note: note was not found";
                logger.MakeALog(log1);
                return;
            }
            string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{note.GetId()} ('{note.GetTitle()}') was deleted";
            notes.Remove(note);
            logger.MakeALog(log);
        }

        #endregion

        #region completeGet
        public NoteItem? GetNote(NoteItem note)
        {
            if (note == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note was not found: empty input";
                logger.MakeALog(log1);
                return null;
            }
            if (!notes.Contains(note))
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{note.GetId()} ('{note.GetTitle()}') was not found";
                logger.MakeALog(log1);
                return null;
            }
            return note;
        }
        public NoteItem? GetNote(long ID)
        {
            NoteItem? note = notes.Find(n => n != null && n.GetId() == ID);
            if (note == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{ID} was not found";
                logger.MakeALog(log1);
                return null;
            }
            return note;
        }
        public NoteItem? GetNote(string Title)
        {
            NoteItem? note = notes.Find(n => n != null && n.GetTitle() == Title);
            if (note == null)
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note ('{Title}') was not found";
                logger.MakeALog(log1);
                return null;
            }
            return note;
        }
        #endregion

        public List<NoteItem> GetAllNotes()
        {
            return new List<NoteItem>(notes);
        }

        #region partlyGet

        public List<NoteItem>? PartlyGet(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note was not found: empty input";
                logger.MakeALog(log1);
                return null;
            }
            string NormalText = text.Trim().ToLower();
            List<NoteItem> foundNotes = notes.FindAll(n =>
            ((n.GetText() ?? string.Empty).ToLower().Trim().Contains(NormalText) ||
            (n.GetTitle() ?? string.Empty).ToLower().Trim().Contains(NormalText) ||
            ((n.GetTags()?.Exists(b => (b ?? string.Empty).Trim().ToLower().Contains(NormalText)) ?? false))
            ));
            return foundNotes;
        }

        #endregion

        #region fileWork

        public void SaveToFile(string filePath = "save.json")
        {
            var option = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(notes, option);
            File.WriteAllText(filePath, json);
            string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Saved {notes.Count} notes to '{filePath}'";
            logger.MakeALog(log1);
        }
        public void LoadFromFile(string filePath = "save.json")
        {
            if (!(File.Exists(filePath)))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Save file was not found. Empty list was created";
                logger.MakeALog(log);
                notes = new List<NoteItem>();
                return;

            }
            string json = File.ReadAllText(filePath);
            List<NoteItem>? loadedNotes = JsonSerializer.Deserialize<List<NoteItem>>(json);
            notes = loadedNotes ?? new List<NoteItem>();
            string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Loaded {notes.Count} notes from '{filePath}'";
            logger.MakeALog(log1);
        }

        #endregion
    }
}
