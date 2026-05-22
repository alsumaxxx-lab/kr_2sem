using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp52
{
    internal class QuestLoader
    {
        private static readonly string[] DefaultQuests = new string[]
        {
            "Find Sword;Active;100",
            "Defeat Boss;Locked;500",
            "Talk to NPC;Completed;50",
            "Collect Herbs;Active;30",
            "Open Gate;Locked;200",
            "Save Village;Active;300",
            "Find Secret Room;Completed;150",
            "Kill Dragon;Locked;1000"
        };

        public static async Task LoadQuestsFromFileAsync(string filePath, Repository<Quest> repository)
        {
            Console.WriteLine("Загрузка квестов из файла quests.txt");

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("Файл quests.txt не найден. Создаём файл с квестами по умолчанию...");
                    await CreateDefaultQuestsFileAsync(filePath);
                    Console.WriteLine("Файл успешно создан!");
                }

                string[] lines = await Task.Run(() => File.ReadAllLines(filePath));

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] parts = line.Split(';');

                    if (parts.Length == 3)
                    {
                        string name = parts[0].Trim();
                        string status = parts[1].Trim();
                        int reward = int.Parse(parts[2].Trim());

                        Quest quest = new Quest(name, status, reward);
                        repository.AddItem(quest);
                    }
                }

                Console.WriteLine("Загрузка завершена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при загрузке файла: {ex.Message}");
            }
        }

        private static async Task CreateDefaultQuestsFileAsync(string filePath)
        {
            await Task.Run(() => File.WriteAllLines(filePath, DefaultQuests));
        }

    
    }
}




