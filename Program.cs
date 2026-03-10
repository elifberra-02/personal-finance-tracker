using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

class Program
{
    static List<Expense> expenses = new List<Expense>();
    static int nextId = 1;

    static void Main()
    {
        LoadFromFile();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("PERSONAL FINANCE TRACKER");
            Console.WriteLine("------------------------");
            Console.WriteLine("1 - Harcama Ekle");
            Console.WriteLine("2 - Harcamaları Listele");
            Console.WriteLine("3 - Aylık Rapor");
            Console.WriteLine("4 - Verileri Kaydet");
            Console.WriteLine("5 - Harcama sil");
            Console.WriteLine("6-Kategori Raporu");
            Console.WriteLine("7-Çıkış");
            Console.Write("Seçiminiz: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                AddExpense();
            }
            else if (choice == "2")
            {
                ListExpenses();
            }
            else if (choice == "3")
            {
                ShowMonthlyReport();
            }
            else if (choice == "4")
            {
                SaveToFile();
            }
            else if (choice == "5")
            {
                DeleteExpense();
            }
            else if ( choice == "6")
            {
                ShowCategoryReport();
            }
            else if( choice=="7")
            {
                Console.WriteLine("Programdan çıkılıyor...");
                break;
            }
        }
    }

    static void AddExpense()
    {
        Console.Write("Kategori: ");
        string category = Console.ReadLine();

        Console.Write("Tutar: ");
        decimal amount = Convert.ToDecimal(Console.ReadLine());

        Console.Write("Tarih (yyyy-MM-dd): ");
        DateTime date = Convert.ToDateTime(Console.ReadLine());

        Console.Write("Not: ");
        string note = Console.ReadLine();

        Expense newExpense = new Expense
        {
            Id = nextId,
            Category = category,
            Amount = amount,
            Date = date,
            Note = note
        };

        expenses.Add(newExpense);
        nextId++;

        Console.WriteLine("Harcama başarıyla eklendi.");
    }

    static void ListExpenses()
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("Henüz eklenmiş harcama yok.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("TÜM HARCAMALAR");
        Console.WriteLine("--------------");

        foreach (Expense expense in expenses)
        {
            Console.WriteLine($"ID: {expense.Id}");
            Console.WriteLine($"Kategori: {expense.Category}");
            Console.WriteLine($"Tutar: {expense.Amount} TL");
            Console.WriteLine($"Tarih: {expense.Date:yyyy-MM-dd}");
            Console.WriteLine($"Not: {expense.Note}");
            Console.WriteLine("----------------------");
        }
    }

    static void ShowMonthlyReport()
    {
        Console.Write("Ay girin (1-12): ");
        int month = Convert.ToInt32(Console.ReadLine());

        Console.Write("Yıl girin: ");
        int year = Convert.ToInt32(Console.ReadLine());

        Console.Write("Aylık bütçe limiti girin: ");
        decimal budget = Convert.ToDecimal(Console.ReadLine());

        decimal total = 0;

        foreach (Expense expense in expenses)
        {
            if (expense.Date.Month == month && expense.Date.Year == year)
            {
                total += expense.Amount;
            }
        }

        Console.WriteLine($"{month}/{year} için toplam harcama: {total} TL");

        if (total > budget)
        {
            Console.WriteLine("UYARI: Bütçe aşıldı!");
            Console.WriteLine($"Aşılan miktar: {total - budget} TL");
        }
        else
        {
            Console.WriteLine("Bütçe aşılmadı.");
            Console.WriteLine($"Kalan bütçe: {budget - total} TL");
        }
    }

    static void SaveToFile()
    {
        string json = JsonSerializer.Serialize(expenses, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "expenses.json");
        File.WriteAllText(filePath, json);

        Console.WriteLine("Veriler JSON dosyasına kaydedildi.");
        Console.WriteLine($"Dosya yolu: {filePath}");
    }

    static void LoadFromFile()
    {
        string filePath = Path.Combine(Directory.GetCurrentDirectory(), "expenses.json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);

            expenses = JsonSerializer.Deserialize<List<Expense>>(json);

            if (expenses == null)
            {
                expenses = new List<Expense>();
            }

            if (expenses.Count > 0)
            {
                nextId = expenses[expenses.Count - 1].Id + 1;
            }

            Console.WriteLine("Veriler JSON dosyasından yüklendi.");
        }
    }
    static void DeleteExpense()
{
    if (expenses.Count == 0)
    {
        Console.WriteLine("Silinecek harcama yok.");
        return;
    }

    Console.Write("Silmek istediğiniz harcamanın ID değerini girin: ");
    int id = Convert.ToInt32(Console.ReadLine());

    Expense expenseToDelete = null;

    foreach (Expense expense in expenses)
    {
        if (expense.Id == id)
        {
            expenseToDelete = expense;
            break;
        }
    }

    if (expenseToDelete != null)
    {
        expenses.Remove(expenseToDelete);
        Console.WriteLine("Harcama silindi.");
    }
    else
    {
        Console.WriteLine("Bu ID'ye sahip harcama bulunamadı.");
    }
}
    static void ShowCategoryReport()
{
    if (expenses.Count == 0)
    {
        Console.WriteLine("Raporlanacak harcama yok.");
        return;
    }

    Console.WriteLine();
    Console.WriteLine("KATEGORİ BAZLI RAPOR");
    Console.WriteLine("--------------------");

    var categoryTotals = expenses
        .GroupBy(e => e.Category)
        .Select(group => new
        {
            Category = group.Key,
            Total = group.Sum(e => e.Amount)
        });

    foreach (var item in categoryTotals)
    {
        Console.WriteLine($"{item.Category}: {item.Total} TL");
    }
}
}