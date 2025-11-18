using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace colloqvium
{
    internal class Schedule
    {
            public string Name { get; set; }
            public List<Lesson> listLesson { get; set; }

            public Schedule(string name)
            {
                Name = name;
                listLesson = new List<Lesson>();
            }

            public void Add(Lesson lesson)
            {
                listLesson.Add(lesson);
            }

            public void Sort()
            {
                for (int i = 0; i < listLesson.Count - 1; i++)
                {
                    for (int j = i + 1; j < listLesson.Count; j++)
                    {
                        if (NeedToSwap(listLesson[i], listLesson[j]))
                        {
                            Lesson temp = listLesson[i];
                            listLesson[i] = listLesson[j];
                            listLesson[j] = temp;
                        }
                    }
                }
            }

            public void Sort(Func<Lesson, Lesson, int> compareMethod)
            {
                for (int i = 0; i < listLesson.Count - 1; i++)
                {
                    for (int j = i + 1; j < listLesson.Count; j++)
                    {
                        if (compareMethod(listLesson[i], listLesson[j]) > 0)
                        {
                            Lesson temp = listLesson[i];
                            listLesson[i] = listLesson[j];
                            listLesson[j] = temp;
                        }
                    }
                }
            }

            private bool NeedToSwap(Lesson lesson1, Lesson lesson2)
            {
                if (lesson1.WeekDay > lesson2.WeekDay)
                    return true;
                if (lesson1.WeekDay < lesson2.WeekDay)
                    return false;

                return lesson1.Number > lesson2.Number;
            }

            public override string ToString()
            {
                string result = "";
                for (int i = 0; i < listLesson.Count; i++)
                {
                    result += $"{i + 1}. {listLesson[i]}\n";
                }
                return result;
            }
    }
}
