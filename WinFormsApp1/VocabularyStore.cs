using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace WinFormsApp1
{
    internal sealed class VocabularyStore(string filePath)
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        private string? lastReadJson;

        public string FilePath { get; } = filePath;

        public List<VocabularyWord>? Load()
        {
            lastReadJson = ReadJson();
            if (lastReadJson is null)
            {
                return null;
            }

            var words = JsonSerializer.Deserialize<List<VocabularyWord>>(lastReadJson, JsonOptions);
            if (words is null || words.Any(word => word is null
                || string.IsNullOrWhiteSpace(word.Korean) || string.IsNullOrWhiteSpace(word.Mongolian)))
            {
                throw new JsonException("Үг бүр солонгос үг болон монгол утгатай байх ёстой.");
            }

            return words;
        }

        public void Save(IReadOnlyList<VocabularyWord> words)
        {
            string directory = Path.GetDirectoryName(FilePath)!;
            Directory.CreateDirectory(directory);

            // Keep the version check and file replacement under the same lock.
            using var writeLock = new FileStream(FilePath + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
            if (!string.Equals(ReadJson(), lastReadJson, StringComparison.Ordinal))
            {
                throw new IOException("Файл өөрчлөгдсөн байна. Аппыг дахин нээгээд өөрчлөлтөө оруулна уу.");
            }

            string json = JsonSerializer.Serialize(words, JsonOptions);
            string temporaryPath = Path.Combine(directory, Path.GetRandomFileName());
            try
            {
                File.WriteAllText(temporaryPath, json);
                if (lastReadJson is null)
                {
                    File.Move(temporaryPath, FilePath);
                }
                else
                {
                    File.Replace(temporaryPath, FilePath, null);
                }

                lastReadJson = json;
            }
            finally
            {
                TryDeleteTemporaryFile(temporaryPath);
            }
        }

        private string? ReadJson()
        {
            try
            {
                return File.ReadAllText(FilePath);
            }
            catch (FileNotFoundException)
            {
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
        }

        private static void TryDeleteTemporaryFile(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (IOException)
            {
                // Preserve the original save error if cleanup also fails.
            }
            catch (UnauthorizedAccessException)
            {
                // Preserve the original save error if cleanup also fails.
            }
        }
    }
}
