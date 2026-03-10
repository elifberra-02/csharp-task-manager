using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static List<TaskItem> tasks = new List<TaskItem>();

    static void SaveTasks()
    {
        string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText("tasks.json", json);
    }

    static void LoadTasks()
    {
        if (File.Exists("tasks.json"))
        {
            string json = File.ReadAllText("tasks.json");
            tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
    }

    static void Main()
    {
        LoadTasks();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("SMART TASK MANAGER");
            Console.WriteLine("------------------");
            Console.WriteLine("1 - Yeni görev ekle");
            Console.WriteLine("2 - Görevleri listele");
            Console.WriteLine("3 - Görevi tamamlandı olarak işaretle");
            Console.WriteLine("4 - Görev sil");
            Console.WriteLine("5 - Çıkış");

            Console.Write("Seçiminizi girin: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Görev başlığı girin: ");
                string title = Console.ReadLine();

                Console.Write("Görev açıklaması girin: ");
                string description = Console.ReadLine();

                Console.Write("Görev önceliği girin (Low / Medium / High): ");
                string priority = Console.ReadLine();

                Console.Write("Son tarih girin (örn: 20/03/2026): ");
                string deadline = Console.ReadLine();

                TaskItem newTask = new TaskItem(title, description, priority, deadline);
                tasks.Add(newTask);
                SaveTasks();

                Console.WriteLine("Görev başarıyla eklendi!");
            }
            else if (choice == "2")
            {
                Console.WriteLine("Görev Listesi:");

                if (tasks.Count == 0)
                {
                    Console.WriteLine("Henüz görev yok.");
                }
                else
                {
                    for (int i = 0; i < tasks.Count; i++)
                    {
                        string status = tasks[i].IsCompleted ? "[X]" : "[ ]";
                        Console.WriteLine($"{i + 1}. {status} [{tasks[i].Priority}] {tasks[i].Title} - {tasks[i].Description} (Due: {tasks[i].Deadline})");
                    }
                }
            }
            else if (choice == "3")
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("Tamamlanacak görev yok.");
                }
                else
                {
                    Console.WriteLine("Tamamlanacak görevin numarasını girin:");

                    for (int i = 0; i < tasks.Count; i++)
                    {
                        string status = tasks[i].IsCompleted ? "[X]" : "[ ]";
                        Console.WriteLine($"{i + 1}. {status} [{tasks[i].Priority}] {tasks[i].Title}");
                    }

                    string input = Console.ReadLine();
                    int taskNumber;

                    if (int.TryParse(input, out taskNumber))
                    {
                        if (taskNumber > 0 && taskNumber <= tasks.Count)
                        {
                            tasks[taskNumber - 1].IsCompleted = true;
                            SaveTasks();
                            Console.WriteLine("Görev tamamlandı olarak işaretlendi!");
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz görev numarası.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Lütfen geçerli bir sayı girin.");
                    }
                }
            }
            else if (choice == "4")
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("Silinecek görev yok.");
                }
                else
                {
                    Console.WriteLine("Silmek istediğiniz görevin numarasını girin:");

                    for (int i = 0; i < tasks.Count; i++)
                    {
                        string status = tasks[i].IsCompleted ? "[X]" : "[ ]";
                        Console.WriteLine($"{i + 1}. {status} [{tasks[i].Priority}] {tasks[i].Title}");
                    }

                    string input = Console.ReadLine();
                    int taskNumber;

                    if (int.TryParse(input, out taskNumber))
                    {
                        if (taskNumber > 0 && taskNumber <= tasks.Count)
                        {
                            tasks.RemoveAt(taskNumber - 1);
                            SaveTasks();
                            Console.WriteLine("Görev silindi.");
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz görev numarası.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Lütfen geçerli bir sayı girin.");
                    }
                }
            }
            else if (choice == "5")
            {
                Console.WriteLine("Programdan çıkılıyor...");
                break;
            }
            else
            {
                Console.WriteLine("Geçersiz seçim yaptınız.");
            }
        }
    }
}