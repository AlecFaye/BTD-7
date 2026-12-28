namespace Assets.Game.UI
{
    public readonly struct TooltipContent
    {
        public readonly string Title;
        public readonly string Details;
        public readonly string Price;
        public readonly bool IsPriceWarning;

        public TooltipContent(string title, string details, string price, bool isPriceWarning)
        {
            Title = title;
            Details = details;
            Price = price;
            IsPriceWarning = isPriceWarning;
        }
    }
}
