namespace Razor_08.Helpers
{
    public class PaggingModel
    {
        public int currentPages {  get; set; }
        public int countPages {  get; set; }
        public Func<int?, string> generateUrl {  get; set; }
    }
}
