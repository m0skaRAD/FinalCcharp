using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using System.Text.Json.Serialization;


namespace FinalWork
{
    internal class NoteItem
    {
        [JsonInclude]
        readonly long _ID;
        [JsonInclude]
        private string _Title;
        [JsonInclude]
        private string _Text;
        [JsonInclude]
        private string _Status;
        [JsonInclude]
        readonly DateTime _Date;
        [JsonInclude]
        private List<string> _Tags;
        [JsonInclude]
        private int _MaxTagsAmount = 5;
        [JsonInclude]
        private Logger logger = new Logger();


        public NoteItem()
        {
            _ID = 0;
            _Title = string.Empty;
            _Text = string.Empty;
            _Status = string.Empty;
            _Date = DateTime.Now;
            _Tags = new List<string>();
        }
        public NoteItem(string Title, string Text, string Status, List<string> Tags)
        {
            _ID = long.Parse($"{DateTime.Now.Year}{Random.Shared.Next(100000, 999999)}");
            _Title = Title;
            _Text = Text;
            _Status = Status;
            _Date = DateTime.Now;
            _Tags = Tags;
            string tagsLine = _Tags.Count > 0 ? string.Join(", ", _Tags) : "none";
            string log = $"{_Date:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{_ID} ('{_Title}') created | Status: {_Status} | Tags: {tagsLine}";
            logger.MakeALog(log);
        }
        [JsonConstructor]
        public NoteItem(long _ID, string _Title, string _Text, string _Status, DateTime _Date, List<string> _Tags)
        {
            this._ID = _ID;
            this._Title = _Title ?? string.Empty;
            this._Text = _Text ?? string.Empty;
            this._Status = _Status ?? string.Empty;
            this._Date = _Date;
            this._Tags = _Tags ?? new List<string>();
        }

        public void ChangeStatus(string Status)
        {
            if (!string.IsNullOrWhiteSpace(Status))
            {
                _Status = Status;
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{_ID} ('{_Title}') status changed: {_Status}";
                logger.MakeALog(log);
            }
            else
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to change status: empty input";
                logger.MakeALog(log);
            }
        }
        public void ChangeText(string Text)
        {
            if (!string.IsNullOrWhiteSpace(Text))
            {
                _Text = Text;
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{_ID} ('{_Title}') text changed: {_Text}";
                logger.MakeALog(log);
            }
            else
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to change text: empty input";
                logger.MakeALog(log);
            }
        }
        public void ChangeTitle(string Title)
        {
            if (!string.IsNullOrWhiteSpace(Title))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{_ID} ('{_Title}') title changed: {Title}";
                logger.MakeALog(log);
                _Title = Title;
            }
            else
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to change title: empty input";
                logger.MakeALog(log);
            }
        }
        public void AddTag(string Tag)
        {
            if (string.IsNullOrWhiteSpace(Tag))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to add a tag: empty input";
                logger.MakeALog(log);
                return;
            }
            string TagToAdd = string.Empty;
            TagToAdd = Tag.Trim().ToLower();

            if (!(_Tags.Count < _MaxTagsAmount))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to add a tag: tags amount overflow";
                logger.MakeALog(log);
                return;
            }
            if (_Tags.Contains(TagToAdd, StringComparer.OrdinalIgnoreCase))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to add a tag: tag is already exists";
                logger.MakeALog(log);
                return;
            }
            _Tags.Add(TagToAdd);
            string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{_ID} ('{_Title}') tag added: {TagToAdd}";
            logger.MakeALog(log1);

        }
        public void DeleteTag(string Tag)
        {
            if (string.IsNullOrWhiteSpace(Tag))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to delete a tag: empty input";
                logger.MakeALog(log);
                return;
            }
            string TagToClean = string.Empty;
            TagToClean = Tag.Trim().ToLower();
            if (!(_Tags.Count > 0))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to delete a tag: empty tag list";
                logger.MakeALog(log);
                return;
            }
            if (!(_Tags.Contains(TagToClean, StringComparer.OrdinalIgnoreCase)))
            {
                string log = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [ERROR] Note #{_ID} ('{_Title}') failed to delete a tag: couldn't find a {TagToClean}";
                logger.MakeALog(log);
                return;
            }
            _Tags.Remove(TagToClean);
            string log1 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [INFO] Note #{_ID} ('{_Title}') tag deleted: {TagToClean}";
            logger.MakeALog(log1);
        }

        public long GetId()
        {
            return _ID;
        }
        public string GetTitle()
        {
            return _Title;
        }
        public string GetText()
        {
            return _Text;
        }
        public string GetStatus()
        {
            return _Status;
        }
        public DateTime GetDate()
        {
            return _Date;
        }
        public List<string> GetTags()
        {
            return _Tags;
        }

    }
}
