namespace server.Domain.Policies
{
    public static class RatingMath
    {
        /// <summary>Minimum number of ratings for a novel to appear in "top rated".</summary>
        public const int TopRatedMinimumCount = 3;

        /// <summary>Average rounded to one decimal place (half away from zero); null when there are no ratings.</summary>
        public static double? RoundAverage(double? average, int count) =>
            count == 0 || average is null ? null : Math.Round(average.Value, 1, MidpointRounding.AwayFromZero);
    }
}
