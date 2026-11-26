namespace tumakov
{
    public class AChipher : ICipher
    {
        public string Encode(string text)
        {
            string result = string.Empty;

            foreach (char letter in text)
            {
                if (letter >=  'А' && letter <= 'Я')
                {
                    if (letter == 'Я')
                        result += 'А';
                    else
                        result += (char)(letter + 1);
                }

                else if (letter >= 'а' && letter <= 'я')
                {
                    if (letter == 'я')
                        result += 'а';
                    else
                        result += (char)(letter + 1);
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
                        result += (char)(letter - 1);
                }

                else if (letter >= 'а' && letter <= 'я')
                {
                    if (letter == 'а')
                        result += 'я';
                    else
                        result += (char)(letter - 1);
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
