namespace _20_Demo_Observer
{
    public delegate void MyHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            Publisher publisher = new Publisher();
            Subscriber subscriberA = new Subscriber();
            Subscriber subscriberB = new Subscriber();

            publisher.NotifyChange += new MyHandler(subscriberA.SMSServices);
            publisher.NotifyChange += new MyHandler(subscriberB.EmailServices);

            WeatherStation obj = new WeatherStation();
            if (obj.Alert())
            {
                publisher.RaiseNotification();
            }

        }
        public class WeatherStation
        {
            public bool Alert()
            {
                return true;
            }
        }
        public class Publisher
        {
            public event MyHandler NotifyChange;

            public void RaiseNotification()
            {
                NotifyChange();
            }


        }
        public class Subscriber
        {
            public object EMailSevice { get; internal set; }

            public void SMSServices()
            {
                Console.WriteLine("SMS sent Beacuse of Changing data");
            }
            public void EmailServices()
            {
                Console.WriteLine("Email Sent because of changing data ");
            }
            public void WhatsAppSerivces()
            {
                Console.WriteLine("WhatsApp app message sent because od changing data");
            }
        }
    }
}