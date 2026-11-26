namespace tumakov
{
    internal class BCipher
    {
        public string Encode(string text)
        {
            string result = string.Empty;

            foreach (char letter in text)
            {
                if (letter >= 'А' && letter <= 'Я')
                {
                    if (letter == 'Я')
                        result += 'А';
                    else
                        result += (char)('Я' - (letter - 'А'));
                }
                else if (letter >= 'а' && letter <= 'я')
                {
                    if (letter == 'я')
                        result += 'а';
                    else
                        result += (char)('я' - (letter - 'а'));
                }
                else
                {
                    result += letter;
                }
            }
            return result;
        }
        public string Decode(string text)
        {
            string result = string.Empty;

            foreach (char letter in text)
            {
                if (letter >= 'А' && letter <= 'Я')
                {
                    if (letter == 'А')
                        result += 'Я';
                    else
                        result += (char)('Я' - (letter - 'А'));
                }
                else if (letter >= 'а' && letter <= 'я')
                {
                    if (letter == 'а')
                        result += 'я';
                    else
                        result += (char)('я' - (letter - 'а'));
                }
                else
                {
                    result += letter;
                }
            }
            return result;
        }
    }
}
