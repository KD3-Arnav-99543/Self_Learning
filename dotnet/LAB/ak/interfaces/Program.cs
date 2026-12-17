
using System;
using System.Collections.Generic;

// Observer Interface
interface IObserver
{
    void Update(string message);
}

// Subject Interface
interface ISubject
{
    void Subscribe(IObserver observer);
    void Unsubscribe(IObserver observer);
    void NotifyObservers(string message);
}

// Concrete Subject
class YouTubeChannel : ISubject
{
    private List<IObserver> subscribers = new List<IObserver>();

    public string ChannelName { get; set; }

    public YouTubeChannel(string name)
    {
        ChannelName = name;
    }

    // Add subscriber
    public void Subscribe(IObserver observer)
    {
        subscribers.Add(observer);
        Console.WriteLine("Subscriber added.");
    }

    // Remove subscriber
    public void Unsubscribe(IObserver observer)
    {
        subscribers.Remove(observer);
        Console.WriteLine("Subscriber removed.");
    }

    // Notify all subscribers
    public void NotifyObservers(string message)
    {
        foreach (IObserver observer in subscribers)
        {
            observer.Update(ChannelName + ": " + message);
        }
    }

    // Upload video
    public void UploadVideo(string videoTitle)
    {
        Console.WriteLine("\nNew Video Uploaded: " + videoTitle);

        NotifyObservers("New video uploaded: " + videoTitle);
    }
}

// Concrete Observer
class Subscriber : IObserver
{
    public string Name { get; set; }

    public Subscriber(string name)
    {
        Name = name;
    }

    public void Update(string message)
    {
        Console.WriteLine(Name + " received notification: " + message);
    }
}

// Main Class
class Program
{
    static void Main()
    {
        // Create Subject
        YouTubeChannel channel = new YouTubeChannel("Tech Channel");

        // Create Observers
        Subscriber s1 = new Subscriber("Rahul");
        Subscriber s2 = new Subscriber("Amit");
        Subscriber s3 = new Subscriber("Priya");

        // Subscribe
        channel.Subscribe(s1);
        channel.Subscribe(s2);
        channel.Subscribe(s3);

        // Upload first video
        channel.UploadVideo("Learn C# Design Patterns");

        // Unsubscribe Amit
        channel.Unsubscribe(s2);

        // Upload second video
        channel.UploadVideo("Learn Observer Pattern");
    }
}
