using Form_filler.Models;

namespace Form_filler
{
    public interface AppInterfaces
    {
        Task<List<Person>> GetAllPersonsAsync();
        Task<List<Template>> GetAllTemplatesAsync();
        Task SaveDocumentRecordAsync(GeneratedDocument document);
    }

    public interface IDocumentGenerator
    {
        Task<string> GenerateDocumentAsync(Person person, Template template, string outputDirectory);
    }

    public interface IMorphologyService
    {
        // Отримати правильне звертання ("Шановний", "Шановна")
        string GetGreeting(char gender);

        // Отримати ім'я та по батькові у кличному відмінку (Vocative)
        string GetVocativeName(Person person);

        // Отримати посаду в родовому відмінку (Genitive)
        string GetGenitivePosition(string position);
    }

    // Знайдіть IDatabaseManager і додайте туди цей рядок:
    public interface IDatabaseManager
    {
        Task<List<Person>> GetAllPersonsAsync();
        Task<List<Template>> GetAllTemplatesAsync();
        Task SaveDocumentRecordAsync(GeneratedDocument document);

        // ДОДАЙТЕ ЦЕЙ РЯДОК:
        Task<List<HistoryRecord>> GetHistoryAsync();
    }
}