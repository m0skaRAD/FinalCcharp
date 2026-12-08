using System;
using System.Collections.Generic;

namespace FinalWork
{
    internal class Program
    {
        private static void PrintAllNotes()
        {
            List<NoteItem> notes = _storage.GetAllNotes();
            Console.WriteLine($"=== НОТАТКИ ({notes.Count}) ===");

            if (notes.Count == 0)
            {
                Console.WriteLine("Список порожній\r\n\n");
                return;
            }

            for (int i = 0; i < notes.Count; i++)
            {
                NoteItem n = notes[i];
                List<string> tags = n.GetTags();
                string tagsLine = tags.Count > 0 ? string.Join(", ", tags) : "нет";

                Console.WriteLine($"[{i + 1}] #{n.GetId()} | {n.GetTitle()} | Статус: {n.GetStatus()} | {n.GetDate():yyyy-MM-dd HH:mm}");
                Console.WriteLine($"    Теги: {tagsLine}");
                Console.WriteLine($"    Текст: {n.GetText()}");
                Console.WriteLine("------------------------------------------------------------");
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("1 - Створити нотатку");
            Console.WriteLine("2 - Змінити статус");
            Console.WriteLine("3 - Змінити текст");
            Console.WriteLine("4 - Додати тег");
            Console.WriteLine("5 - Прибрати тег");
            Console.WriteLine("6 - Пошук");
            Console.WriteLine("7 - Видалити нотатку");
            Console.WriteLine("8 - Зберегти у файл");
            Console.WriteLine("0 - Зберегти и вийти");
        }

        private static NoteItem? PickNoteById()
        {
            Console.Write("Введіть ID нотатки: ");
            string? input = Console.ReadLine()?.Trim();
            if (!long.TryParse(input, out long id))
            {
                Console.WriteLine("Некоректний ID.");
                Pause();
                return null;
            }

            NoteItem? note = _storage.GetNote(id);
            if (note == null)
            {
                Console.WriteLine("Нотатка не знайдена.");
                Pause();
            }
            return note;
        }

        private static void CreateNote()
        {
            Console.Write("Заголовок: ");
            string title = Console.ReadLine() ?? string.Empty;

            Console.Write("Текст: ");
            string text = Console.ReadLine() ?? string.Empty;

            Console.Write("Статус (за замовчуванням 'Нова'): ");
            string status = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(status))
            {
                status = "Нова";
            }

            Console.Write("Теги через кому (або порожно): ");
            string rawTags = Console.ReadLine() ?? string.Empty;
            List<string> tags = new List<string>();

            if (!string.IsNullOrWhiteSpace(rawTags))
            {
                string[] parts = rawTags.Split(',');
                for (int i = 0; i < parts.Length; i++)
                {
                    string clean = parts[i].Trim().ToLower();
                    if (!string.IsNullOrWhiteSpace(clean) && tags.Count < 5 && !tags.Contains(clean))
                    {
                        tags.Add(clean);
                    }
                }
            }

            NoteItem note = new NoteItem(title.Trim(), text.Trim(), status, tags);
            _storage.AddNote(note);
            _storage.SaveToFile();
        }

        private static void ChangeStatus()
        {
            NoteItem? note = PickNoteById();
            if (note == null)
            {
                return;
            }

            Console.Write("Новий статус: ");
            string status = Console.ReadLine() ?? string.Empty;
            note.ChangeStatus(status.Trim());
            _storage.SaveToFile();
        }

        private static void ChangeText()
        {
            NoteItem? note = PickNoteById();
            if (note == null) {
                return;
            }

            Console.Write("Новий текст: ");
            string text = Console.ReadLine() ?? string.Empty;
            note.ChangeText(text.Trim());
            _storage.SaveToFile();
        }

        private static void AddTag()
        {
            NoteItem? note = PickNoteById();
            if (note == null) {
                return;
            } 

            Console.Write("Тег для додавання: ");
            string tag = Console.ReadLine() ?? string.Empty;
            note.AddTag(tag);
            _storage.SaveToFile();
        }

        private static void DeleteTagFlow()
        {
            NoteItem? note = PickNoteById();
            if (note == null) 
            { 
                return; 
            }

            Console.Write("Тег для видалення: ");
            string tag = Console.ReadLine() ?? string.Empty;
            note.DeleteTag(tag);
            _storage.SaveToFile();
        }

        private static void Search()
        {
            Console.Write("Строка пошуку: ");
            string query = Console.ReadLine() ?? string.Empty;
            List<NoteItem>? found = _storage.PartlyGet(query);

            Console.Clear();
            Console.WriteLine("=== РЕЗУЛЬТАТИ ПОШУКУ ===");
            if (found == null || found.Count == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
            }
            else
            {
                for (int i = 0; i < found.Count; i++)
                {
                    NoteItem n = found[i];
                    Console.WriteLine($"#{n.GetId()} | {n.GetTitle()} [{n.GetStatus()}] — {n.GetText()}");
                }
            }
            Pause();
        }

        private static void DeleteNote()
        {
            NoteItem? note = PickNoteById();
            if (note == null) 
            {
                return;
            }
            

            _storage.DeleteNote(note.GetId());
            _storage.SaveToFile();
        }

        private static void Pause()
        {
            Console.Write("\nНатисніть Enter для продовження...");
            Console.ReadLine();
        }
        private static readonly Storage _storage = new Storage();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            _storage.LoadFromFile();

            bool running = true;
            while (running)
            {
                Console.Clear();
                PrintAllNotes();
                PrintMenu();

                Console.Write("\nВибір: ");
                string? choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        CreateNote();
                        break;
                    case "2":
                        ChangeStatus();
                        break;
                    case "3":
                        ChangeText();
                        break;
                    case "4":
                        AddTag();
                        break;
                    case "5":
                        DeleteTagFlow();
                        break;
                    case "6":
                        Search();
                        break;
                    case "7":
                        DeleteNote();
                        break;
                    case "8":
                        _storage.SaveToFile();
                        Console.WriteLine("Збережено.");
                        Pause();
                        break;
                    case "0":
                        _storage.SaveToFile();
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невідома команда.");
                        Pause();
                        break;
                }
            }
        }
    }
}