namespace BookBot.Stats
{
    public static class Stats
    {
        public static int CountWords(string content)
        {
            string[] wordLst = content.Split(' ');
            return wordLst.Length;
        }

        public static Dictionary<char, int> CountCharacters(string content)
        {
            Dictionary<char, int> characters = new Dictionary<char, int>();

            foreach (char c in content)
            {
                var toCheck = char.ToLower(c);
                //if(!Char.IsWhiteSpace(c))
                //{
                    if (characters.ContainsKey(toCheck))
                    {
                        characters[toCheck] += 1;
                    } else
                    {
                        characters[toCheck] = 1;
                    }
                //}
            }
            
            return characters;
        }
    }
}