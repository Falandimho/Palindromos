Console.WriteLine("Digite um palindromo");

String word = Console.ReadLine();

char[] wordList = word.ToCharArray();
int last = wordList.Length-1;
int count = 0;
List<char> contrario = new List<char>();

if (wordList.Length > 2)
{
    for (int i = wordList.Length - 1; i >= 0; i--)
    {
        contrario.Add(wordList[i]);
    }

    for (int i = 0; i < wordList.Length; i++)
    {
        if (wordList[i] == contrario[i])
        {
            count++;
        }
    }

    if (count == wordList.Length)
    {
        Console.WriteLine("é um palindromo");
        Console.WriteLine(wordList);
    }
}