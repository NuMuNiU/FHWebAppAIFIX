namespace HRMApp.Models
{
    public class Alert
    {
        public string Message { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }

        public Alert(string type, string message)
        {
            Message = message;
            Type = type;
            if (type == "warning")
            {
                Color = "red";
            }
            if (type == "success")
            {
                Color = "green";
            }
            if (type == "danger")
            {
                Color = "red";
            }

        }
    }
}