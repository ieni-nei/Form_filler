using Form_filler.Models;
using System;
using System.Linq;

namespace Form_filler
{
    public class MorphologyService : IMorphologyService
    {
        private static readonly char[] _spaceSeparator = { ' ' };

        public string GetGreeting(char gender)
        {
            return gender switch
            {
                'M' => "Шановний",
                'F' => "Шановна",
                _ => "Шановний(а)"
            };
        }

        public string GetVocativeName(Person person)
        {
            if (person == null) return string.Empty;

            string vocativeFirstName = InflectFirstNameToVocative(person.FirstName, person.Gender);

            if (string.IsNullOrWhiteSpace(person.Patronymic))
                return vocativeFirstName;

            string vocativePatronymic = InflectPatronymicToVocative(person.Patronymic, person.Gender);

            return $"{vocativeFirstName} {vocativePatronymic}";
        }

        public string GetGenitivePosition(string position)
        {
            if (string.IsNullOrWhiteSpace(position)) return position;

            var words = position.Split(_spaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < words.Length; i++)
            {
                words[i] = InflectWordToGenitive(words[i]);
            }

            return string.Join(" ", words);
        }

        private static string InflectFirstNameToVocative(string name, char gender)
        {
            if (string.IsNullOrWhiteSpace(name)) return name;

            string lowerName = name.ToLower();
            string root = name.Substring(0, name.Length - 1);

            if (gender == 'M')
            {
                if (lowerName.EndsWith('й')) return root + "ю";
                if (lowerName.EndsWith('о')) return root + "е";
                if (lowerName.EndsWith('а')) return root + "о";

                char lastChar = lowerName.Last();
                if ("бвгджзклмнпрстфхцчшщ".Contains(lastChar))
                {
                    if (lastChar == 'г' || lastChar == 'к' || lastChar == 'х')
                        return name + "у";
                    return name + "е";
                }
            }
            else if (gender == 'F')
            {
                if (lowerName.EndsWith('а')) return root + "о";
                if (lowerName.EndsWith("ія")) return root + "іє";
                if (lowerName.EndsWith('я')) return root + "ю";
            }

            return name;
        }

        private static string InflectPatronymicToVocative(string patronymic, char gender)
        {
            if (string.IsNullOrWhiteSpace(patronymic)) return patronymic;

            string root = patronymic.Substring(0, patronymic.Length - 1);

            if (gender == 'M' && patronymic.EndsWith('ч')) return patronymic + "у";
            if (gender == 'F' && patronymic.EndsWith('а')) return root + "о";

            return patronymic;
        }

        private static string InflectWordToGenitive(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return word;

            string lowerWord = word.ToLower();
            string root = word.Substring(0, word.Length - 1);
            string root2 = word.Length > 2 ? word.Substring(0, word.Length - 2) : word;

            if (lowerWord.EndsWith("ий")) return root2 + "ого";

            char lastChar = lowerWord.Last();
            if ("бвгджзклмнпрстфхцчшщ".Contains(lastChar)) return word + "а";

            if (lowerWord.EndsWith('а')) return root + "и";

            return word;
        }
    }
}