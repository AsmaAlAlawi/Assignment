using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MakeenSalalahDay02.MakeenSenario
{
    internal class ListApplication
    {
        private static int task;

        static void Main(string[] args)
        {
            /*Description:
            Create a task manager to handle personal tasks.
            Guidelines:
            - Use two arrays: tasks[], isCompleted[]
            - Menu:
            1 → Add Task
            2 → Delete Task
            3 → Mark Task as Completed
            4 → View Tasks
            5 → Clear Completed Tasks
            6 → Exit
            - When deleting, shift array elements left.
            - Display task status as Pending or Done.*/

            string[] tasks = new string[50];
            bool[] isCompleted = new bool[50];
            int taskCount = 0;

            switch (task)
            {
                case 1:
                    tasks = new string[50];
                    isCompleted = new bool[50];
                    taskCount = 0;
                    {
                        if (taskCount < tasks.Length)
                        {
                            Console.WriteLine("To-Do List Application");
                            Console.Write("Enter task description to add: ");
                            string description = Console.ReadLine();
                            tasks[taskCount] = description;
                            isCompleted[taskCount] = false;
                            taskCount++;
                            Console.WriteLine("Task added successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Task list is full. Cannot add more tasks.");
                            break;
                        }



                case 2:


                            if (taskCount == 0)
                            {
                                Console.WriteLine("No tasks to delete.");
                                return;
                            }
                            Console.Write("Enter the number of the task to delete: ");
                            if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber > 0 && taskNumber <= taskCount)
                            {
                                int toDelete = taskNumber - 1;

                                for (int i = toDelete; i < taskCount - 1; i++)
                                {
                                    tasks[i] = tasks[i + 1];
                                    isCompleted[i] = isCompleted[i + 1];
                                }
                                tasks[taskCount - 1] = null;
                                isCompleted[taskCount - 1] = false;
                                taskCount--;
                                Console.WriteLine("Task deleted successfully!");
                            }
                            else
                            {
                                Console.WriteLine("Invalid task number.");
                                break;
                            }
                        case 3:
                            if (taskCount == 0)
                            {
                                Console.WriteLine("No tasks to mark as completed.");
                                return;
                                break;
                            }
                        }
                    }
            }

        }
    }

}