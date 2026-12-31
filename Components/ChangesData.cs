/*
 * Author: Nikolay Dvurechensky
 * Site: https://dvurechensky.pro/
 * Gmail: dvurechenskysoft@gmail.com
 * Last Updated: 31 декабря 2026 13:30:27
 * Version: 1.0.278
 */

namespace LizeriumFindChanges.Components
{
    /// <summary>
    /// Структура данных сравнения
    /// </summary>
    public class ChangesData
    {
        public List<FileChange> Files { get; set; } = new List<FileChange>();

        public override string ToString()
        {
            var AddedIsDir = Files.Where(f => f.Type == ChangeType.Added && f.IsDirectory).ToArray();
            var Added = Files.Where(f => f.Type == ChangeType.Added && !f.IsDirectory).ToArray();
            var DeletedIsDir = Files.Where(f => f.Type == ChangeType.Deleted && f.IsDirectory).ToArray();
            var Deleted = Files.Where(f => f.Type == ChangeType.Deleted && !f.IsDirectory).ToArray();
            var ChangedIsDir = Files.Where(f => f.Type == ChangeType.Changed && f.IsDirectory).ToArray();
            var Changed = Files.Where(f => f.Type == ChangeType.Changed && !f.IsDirectory).ToArray();
            var RetranslateIsDir = Files.Where(f => f.Type == ChangeType.Retranslate && f.IsDirectory).ToArray();
            var Retranslate = Files.Where(f => f.Type == ChangeType.Retranslate && !f.IsDirectory).ToArray();
            var UnchangedIsDir = Files.Where(f => f.Type == ChangeType.Unchanged && f.IsDirectory).ToArray();
            var Unchanged = Files.Where(f => f.Type == ChangeType.Unchanged && !f.IsDirectory).ToArray();

            var res = System.Text.Json.JsonSerializer.Serialize(new
            {
                AddedDirectory = AddedIsDir.Select(f => f.Path),
                AddedFiles = Added.Select(f => f.Path),
                DeletedDirectory = DeletedIsDir.Select(f => f.Path),
                DeletedFiles = Deleted.Select(f => f.Path),
                ChangedDirectory = ChangedIsDir.Select(f => f.Path),
                ChangedFiles = Changed.Select(f => f.Path),
                RetranslateDirectory = RetranslateIsDir.Select(f => f.Path),
                RetranslateFiles = Retranslate.Select(f => f.Path),
            });
            return res;
        }
    }
}
