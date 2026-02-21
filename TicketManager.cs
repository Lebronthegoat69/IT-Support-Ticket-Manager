using System;
using System.Collections.Generic;
using System.IO;

public class TicketManager
{
    private List<Ticket> _tickets = new List<Ticket>();

    public void AddTicket(Ticket t)
    {
        _tickets.Add(t);
    }

    public void RemoveTicket(string id)
    {
        Ticket found = FindTicket(id);
        if (found != null)
        {
            _tickets.Remove(found);
            Console.WriteLine("Ticket removed.");
        }
        else
        {
            Console.WriteLine("Ticket not found.");
        }
    }

    public Ticket FindTicket(string id)
    {
        return _tickets.Find(t => t.Id == id);
    }

    public void DisplayAllTickets()
    {
        if (_tickets.Count == 0)
        {
            Console.WriteLine("No tickets available.");
            return;
        }

        foreach (var ticket in _tickets)
        {
            Console.WriteLine(ticket.GetSummary());
        }
    }

    public int GetOpenCount()
    {
        return _tickets.FindAll(t => t.Status == "Open").Count;
    }

    public void SaveTickets(string path)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.WriteLine("Id,Description,Priority,Status,DateCreated");

                foreach (var ticket in _tickets)
                {
                    writer.WriteLine($"{ticket.Id},{ticket.Description},{ticket.Priority},{ticket.Status},{ticket.DateCreated}");
                }
            }

            Console.WriteLine("Tickets saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving file: {ex.Message}");
        }
    }

    public void LoadTickets(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                Console.WriteLine("File not found.");
                return;
            }

            _tickets.Clear();

            using (StreamReader reader = new StreamReader(path))
            {
                string header = reader.ReadLine(); // Skip header

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] parts = line.Split(',');

                    if (parts.Length != 5)
                    {
                        Console.WriteLine($"Skipped line: Invalid format.");
                        continue;
                    }

                    try
                    {
                        Ticket t = new Ticket
                        {
                            Id = parts[0],
                            Description = parts[1],
                            Priority = parts[2],
                            Status = parts[3],
                            DateCreated = DateTime.Parse(parts[4])
                        };

                        _tickets.Add(t);
                    }
                    catch
                    {
                        Console.WriteLine($"Skipped line: Data conversion error.");
                    }
                }
            }

            Console.WriteLine("Tickets loaded successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading file: {ex.Message}");
        }
    }
}