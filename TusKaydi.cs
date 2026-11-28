namespace YMH219_KeyEventLogger
{
    public class TusKaydi
    {
        public DateTime Zaman { get; set; }
        public string TusAdi { get; set; } = "";
        public string OlayTuru { get; set; } = "";

        public override string ToString()
        {
            return $"{Zaman:HH:mm:ss.fff}   {OlayTuru,-8}   {TusAdi}";
        }
    }
}