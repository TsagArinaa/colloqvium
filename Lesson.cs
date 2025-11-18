using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace colloqvium
{
    public enum WeekDays
    {
        Понедельник,
        Вторник,
        Среда,
        Четверг,
        Пятница,
        Суббота
    }
    internal class Lesson
    {
        private static int counter = 0;
        private static Random rnd = new Random();
        private static List<Lesson> allLessons = new List<Lesson>();

        public string Label { get; set; }
        public int Number { get; set; }
        public int WeekNumber { get; set; }
        public WeekDays WeekDay { get; set; }
        public string GroupNumber { get; set; }
        public Lesson()
        {
            string label = ((char)('A' + counter)).ToString();
            string[] groups = { "11", "12", "13" };

            while (true)
            {
                Label = label;
                Number = rnd.Next(1, 7);
                WeekNumber = rnd.Next(0, 3);
                WeekDay = (WeekDays)rnd.Next(0, 6);
                GroupNumber = groups[rnd.Next(0, 3)];

                bool isDuplicate = false;
                foreach (var lesson in allLessons)
                {
                    if (lesson.Number == Number &&
                        lesson.WeekNumber == WeekNumber &&
                        lesson.WeekDay == WeekDay &&
                        lesson.GroupNumber == GroupNumber)
                    {
                        isDuplicate = true;
                        break;
                    }
                }

                if (!isDuplicate) break;
            }

            allLessons.Add(this);
            counter++;
        }
        public Lesson(string label, int number, int weekNumber, WeekDays weekDay, string groupNumber)
        {
            Label = label;
            Number = number;
            WeekNumber = weekNumber;
            WeekDay = weekDay;
            GroupNumber = groupNumber;
            allLessons.Add(this);
        }

        public override string ToString()
        {
            string weekInfo = "";
            if (WeekNumber == 0) weekInfo = "каждую неделю";
            else if (WeekNumber == 1) weekInfo = "первая неделя";
            else if (WeekNumber == 2) weekInfo = "вторая неделя";

            return $"{Label}, {Number} пара {WeekDay}, {GroupNumber} группа, {weekInfo}";
        }
    }
}

