
using System;

// Publisher
class YouTubeChannel
{
    public string ChannelName { get; set; }

    // Event using Delegate
    public event Action<string> VideoUploaded;

    public YouTubeChannel(string name)
    {
        ChannelName = name;
    }

    // Method to upload video
    public void UploadVideo(string videoTitle)
    {
        Console.WriteLine("\nNew Video Uploaded: " + videoTitle);

        // Raise the event
        VideoUploaded?.Invoke(
            ChannelName + ": New video uploaded - " + videoTitle
        );
    }
}

// Subscriber
class Subscriber
{
    public string Name { get; set; }

    public Subscriber(string name)
    {
        Name = name;
    }

    // Event handler method
    public void ReceiveNotification(string message)
    {
        Console.WriteLine(
            Name + " received notification: " + message
        );
    }
}

class Program
{
    static void Main()
    {
        // Create publisher
        YouTubeChannel channel =
            new YouTubeChannel("Tech Channel");

        // Create subscribers
        Subscriber s1 = new Subscriber("Rahul");
        Subscriber s2 = new Subscriber("Amit");
        Subscriber s3 = new Subscriber("Priya");

        // Subscribe to event
        channel.VideoUploaded += s1.ReceiveNotification;
        channel.VideoUploaded += s2.ReceiveNotification;
        channel.VideoUploaded += s3.ReceiveNotification;

        // Upload first video
        channel.UploadVideo("Learn C# Events and Delegates");

        // Unsubscribe Amit
        channel.VideoUploaded -= s2.ReceiveNotification;

        // Upload second video
        channel.UploadVideo("Learn Observer Pattern");
    }
}
