using System;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;

namespace mod_5.practice
{

    // Уровни логирования
    public enum LogLevel
    {
        INFO = 1,
        WARNING = 2,
        ERROR = 3
    }

    // Класс для хранения конфигурации
    public class LoggerConfig
    {
        public string LogFilePath { get; set; }
        public LogLevel LogLevel { get; set; }
    }

    public class Logger
    {
        private static Logger _instance;

        private string _logFilePath;
        private LogLevel _currentLogLevel;

        private Logger()
        {
            LoadConfig("loggerconfig.json");
        }

        public static Logger GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Logger();
            }

            return _instance;
        }

        private void LoadConfig(string path)
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                LoggerConfig config =
                    JsonSerializer.Deserialize<LoggerConfig>(json);

                _logFilePath = config.LogFilePath;
                _currentLogLevel = config.LogLevel;
            }
            else
            {
                _logFilePath = "app.log";
                _currentLogLevel = LogLevel.INFO;
            }
        }

        public void SetLogLevel(LogLevel level)
        {
            _currentLogLevel = level;
        }

        public void Log(string message, LogLevel level)
        {
            if (level >= _currentLogLevel)
            {
                string text =
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    + " [" + level + "] "
                    + message;

                File.AppendAllText(_logFilePath, text + Environment.NewLine);

                Console.WriteLine(text);
            }
        }
    }
    public class LogReader
    {
        private string _path;

        public LogReader(string path)
        {
            _path = path;
        }

        public void ReadLogs(LogLevel minLevel)
        {
            if (!File.Exists(_path))
            {
                Console.WriteLine("Файл логов не найден");
                return;
            }

            var lines = File.ReadAllLines(_path);

            foreach (var line in lines)
            {
                if (line.Contains("[" + minLevel.ToString()))
                {
                    Console.WriteLine(line);
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Logger logger = Logger.GetInstance();

            logger.Log("Программа запущена", LogLevel.INFO);
            logger.Log("Предупреждение системы", LogLevel.WARNING);
            logger.Log("Произошла ошибка", LogLevel.ERROR);

            Console.WriteLine("\nМеняем уровень логирования на WARNING\n");
            logger.SetLogLevel(LogLevel.WARNING);

            logger.Log("Это INFO не запишется", LogLevel.INFO);
            logger.Log("Это WARNING запишется", LogLevel.WARNING);

            Console.WriteLine("\nЧитаем только ERROR:\n");

            LogReader reader = new LogReader("app.log");
            reader.ReadLogs(LogLevel.ERROR);
        }
    }



    //2
    public interface IReportBuilder
    {
        void SetHeader(string header);
        void SetContent(string content);
        void SetFooter(string footer);
        void AddSection(string sectionName, string sectionContent);
        Report GetReport();
    }

    public class Report
    {
        public string Header { get; set; }
        public string Content { get; set; }
        public string Footer { get; set; } = " ";
        public List<string> Sections { get; }

        public Report()
        {
            Sections = new List<string>();
        }

        public void Export()
        {
            Console.WriteLine(Header);
            Console.WriteLine(Content);
            Console.WriteLine(Footer);
            foreach (var section in Sections)
            {
                Console.WriteLine(section);
            }
        }

        public override string ToString()
        {
            return $"Report: {Header}\n{Content}\n{Footer}\nSections: {string.Join("\n", Sections)}";
        }
    }


    public class TextReportBuilder : IReportBuilder
    {
        private Report _report { get; set; }

        public TextReportBuilder()
        {
            _report = new Report();
        }

        public void SetHeader(string header)
        {
            _report.Header = header;
        }

        public void SetContent(string content)
        {
            _report.Content = content;
        }

        public void SetFooter(string footer)
        {
            _report.Footer = footer;
        }

        public void AddSection(string sectionName, string sectionContent)
        {
            _report.Sections.Add($"{sectionName}: {sectionContent}");
        }

        public Report GetReport()
        {
            return _report;
        }
    }

    public class HtmlReportBuilder : IReportBuilder
    {
        private Report _report { get; set; }

        public HtmlReportBuilder()
        {
            _report = new Report();
        }

        public void SetHeader(string header)
        {
            _report.Header = $"<h1>{header}</h1>";
        }

        public void SetContent(string content)
        {
            _report.Content = $"<p>{content}</p>";
        }

        public void SetFooter(string footer)
        {
            _report.Footer = $"<footer>{footer}</footer>";
        }

        public void AddSection(string sectionName, string sectionContent)
        {
            _report.Sections.Add($"<h2>{sectionName}</h2><p>{sectionContent}</p>");
        }

        public Report GetReport()
        {
            return _report;
        }
    }

    public class PdfReportBuilder : IReportBuilder
    {
        private Report _report { get; set; }

        public PdfReportBuilder()
        {
            _report = new Report();
        }

        public void SetHeader(string header)
        {
            _report.Header = $"PDF Header: {header}";
        }

        public void SetContent(string content)
        {
            _report.Content = $"PDF Content: {content}";
        }

        public void SetFooter(string footer)
        {
            _report.Footer = $"PDF Footer: {footer}";
        }

        public void AddSection(string sectionName, string sectionContent)
        {
            _report.Sections.Add($"PDF Section - {sectionName}: {sectionContent}");
        }

        public Report GetReport()
        {
            return _report;
        }
    }
    public class ReportDirector
    {
        public void ConstructReport(IReportBuilder builder)
        {
            builder.SetHeader("Monthly Sales Report");
            builder.SetContent("This report contains the sales data for the month.");
            builder.AddSection("Section 1", "Sales data for product A.");
            builder.AddSection("Section 2", "Sales data for product B.");
            builder.SetFooter("End of Report");
        }
    }
    //3 


    namespace ExamplePrototype
    {

        public class Weapon : ICloneable
        {
            public string Name { get; set; }
            public int Damage { get; set; }

            public object Clone()
            {
                return new Weapon
                {
                    Name = this.Name,
                    Damage = this.Damage
                };
            }
        }


        public class Armor : ICloneable
        {
            public string Name { get; set; }
            public int Defense { get; set; }

            public object Clone()
            {
                return new Armor
                {
                    Name = this.Name,
                    Defense = this.Defense
                };
            }
        }


        public class Skill : ICloneable
        {
            public string Name { get; set; }
            public int Power { get; set; }

            public object Clone()
            {
                return new Skill
                {
                    Name = this.Name,
                    Power = this.Power
                };
            }
        }


        public class Character : ICloneable
        {

            public int Health { get; set; }
            public int Strength { get; set; }
            public int Agility { get; set; }
            public int Intelligence { get; set; }


            public Weapon Weapon { get; set; }
            public Armor Armor { get; set; }


            public List<Skill> Skills { get; set; } = new List<Skill>();


            public object Clone()
            {
                Character cloned = new Character
                {
                    Health = this.Health,
                    Strength = this.Strength,
                    Agility = this.Agility,
                    Intelligence = this.Intelligence,

                    Weapon = (Weapon)this.Weapon.Clone(),
                    Armor = (Armor)this.Armor.Clone()
                };


                foreach (var skill in this.Skills)
                {
                    cloned.Skills.Add((Skill)skill.Clone());
                }

                return cloned;
            }

            public void ShowInfo()
            {
                Console.WriteLine("ПЕРСОНАЖ");
                Console.WriteLine("HP: " + Health);
                Console.WriteLine("STR: " + Strength);
                Console.WriteLine("AGI: " + Agility);
                Console.WriteLine("INT: " + Intelligence);
                Console.WriteLine("Оружие: " + Weapon.Name + " (Урон: " + Weapon.Damage + ")");
                Console.WriteLine("Броня: " + Armor.Name + " (Защита: " + Armor.Defense + ")");
                Console.WriteLine("Способности:");
                foreach (var skill in Skills)
                {
                    Console.WriteLine("- " + skill.Name + " (Сила: " + skill.Power + ")");
                }
                Console.WriteLine();
            }
        }


        class Program
        {
            static void Main(string[] args)
            {

                Character warriorTemplate = new Character
                {
                    Health = 150,
                    Strength = 20,
                    Agility = 10,
                    Intelligence = 5,
                    Weapon = new Weapon { Name = "Меч", Damage = 30 },
                    Armor = new Armor { Name = "Стальная броня", Defense = 25 }
                };

                warriorTemplate.Skills.Add(new Skill { Name = "Удар щитом", Power = 15 });
                warriorTemplate.Skills.Add(new Skill { Name = "Мощный удар", Power = 25 });

                Console.WriteLine("Оригинальный персонаж:");
                warriorTemplate.ShowInfo();


                Character clonedWarrior = (Character)warriorTemplate.Clone();


                clonedWarrior.Health = 200;
                clonedWarrior.Weapon.Name = "Огненный меч";
                clonedWarrior.Skills[0].Name = "Оглушающий удар";

                Console.WriteLine("Клон после изменений:");
                clonedWarrior.ShowInfo();

                Console.WriteLine("Проверяем оригинал (он не должен измениться):");
                warriorTemplate.ShowInfo();

                Console.ReadLine();
            }
        }
    }
}