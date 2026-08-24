namespace UrlShortner.Utils
{
    public class Base62Encoder
    {
        private const string Characters =
        "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string Encode(long number)
        {
            if (number < 0)
                throw new ArgumentOutOfRangeException(nameof(number));

            if (number == 0)
                return Characters[0].ToString();

            var result = new Stack<char>();

            while (number > 0)
            {
                var remainder = (int)(number % 62);

                result.Push(Characters[remainder]);

                number /= 62;
            }

            return new string(result.ToArray());
        }
    }
}
