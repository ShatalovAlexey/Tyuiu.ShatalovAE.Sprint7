namespace Tyuiu.ShatalovAE.Sprint7.Project.V14.Lib
{
    public class Route
    {
        public string TransportType { get; set; } = "";
        public string Number { get; set; } = "";
        public DateTime IntroducedOn { get; set; }
        public string StartStop { get; set; } = "";
        public string EndStop { get; set; } = "";
        public int TravelMinutes { get; set; }
        public string Note { get; set; } = "";
    }
}
