using ConsoleApp52;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp52.Program;

namespace ConsoleApp52
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Repository<Quest> questRepository = new Repository<Quest>();

            questRepository.OnItemAdded += OnQuestLoaded;

            questRepository.OnItemSelected += OnQuestSelected;

            await QuestLoader.LoadQuestsFromFileAsync("quests.txt", questRepository);

            Console.WriteLine();


            ActiveQuestFilter activeFilter = new ActiveQuestFilter();

            var activeQuests = questRepository.Filter(activeFilter);

            Console.WriteLine("Активные квесты:");

            foreach (Quest quest in activeQuests)
            {
                Console.WriteLine($"Активный квест: {quest}");
            }

            Console.WriteLine();

            Console.WriteLine("Дорогие квесты:");

            ExpensiveQuestFilter expensiveFilter = new ExpensiveQuestFilter();
            var expensiveQuests = questRepository.Filter(expensiveFilter);

            foreach (Quest quest in expensiveQuests)
            {
                Console.WriteLine($"Дорогой квест: {quest}");
            }

            Console.WriteLine();
        }

        static void OnQuestLoaded(Quest quest)
        {
            Console.WriteLine($"Загружен квест: {quest}");
        }

        static void OnQuestSelected(Quest quest)
        {
            Console.WriteLine($"Выбран квест: {quest}");
        }

    }
}



