namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES.ValoracionService
{
    public class RatingSummaryDetails
    {
        public int TotalRatings { get; private set; }
        public double AverageRating { get; private set; }

        public RatingSummaryDetails(int totalRatings, double averageRating)
        {
            TotalRatings = totalRatings;
            AverageRating = averageRating;
        }
    }
}