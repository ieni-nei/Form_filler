using System;
using System.IO;
using System.Threading.Tasks;
using Xceed.Document.NET;
using Xceed.Words.NET;
using Form_filler.Models;

namespace Form_filler
{
    public class WordDocumentGenerator : IDocumentGenerator
    {
        private readonly IMorphologyService _morphologyService;

        public WordDocumentGenerator(IMorphologyService morphologyService)
        {
            _morphologyService = morphologyService;
        }

        public async Task<string> GenerateDocumentAsync(Person person, Template template, string outputDirectory)
        {
            if (!File.Exists(template.TemplateFileName))
            {
                throw new FileNotFoundException($"Шаблон {template.TemplateFileName} не знайдено.");
            }

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string cleanTemplateName = template.TemplateName.Replace(" ", "_");
            string outputFileName = $"{cleanTemplateName}_{person.LastName}_{person.FirstName}.docx";
            string outputFilePath = Path.Combine(outputDirectory, outputFileName);

            await Task.Run(() =>
            {
                using (var document = DocX.Load(template.TemplateFileName))
                {
                    // 1. Замінюємо базові поля за допомогою нашого нового допоміжного методу
                    ReplacePlaceholder(document, "{FirstName}", person.FirstName);
                    ReplacePlaceholder(document, "{LastName}", person.LastName);
                    ReplacePlaceholder(document, "{Patronymic}", person.Patronymic);
                    ReplacePlaceholder(document, "{FullName}", person.FullName);
                    ReplacePlaceholder(document, "{Position}", person.Position);
                    ReplacePlaceholder(document, "{Organization}", person.Organization);
                    ReplacePlaceholder(document, "{Email}", person.Email);
                    ReplacePlaceholder(document, "{Phone}", person.PhoneNumber);
                    ReplacePlaceholder(document, "{Date}", DateTime.Now.ToString("dd.MM.yyyy"));

                    // 2. Замінюємо поля, які потребують відмінювання
                    ReplacePlaceholder(document, "{Greeting}", _morphologyService.GetGreeting(person.Gender));
                    ReplacePlaceholder(document, "{VocativeName}", _morphologyService.GetVocativeName(person));
                    ReplacePlaceholder(document, "{Position_Genitive}", _morphologyService.GetGenitivePosition(person.Position));

                    document.SaveAs(outputFilePath);
                }
            });

            return outputFilePath;
        }

        // Цей метод використовує новий синтаксис DocX і позбавляє нас від попереджень
        private void ReplacePlaceholder(Document document, string placeholder, string newValue)
        {
            var options = new StringReplaceTextOptions
            {
                SearchValue = placeholder,
                NewValue = newValue ?? string.Empty
            };

            document.ReplaceText(options);
        }
    }
}