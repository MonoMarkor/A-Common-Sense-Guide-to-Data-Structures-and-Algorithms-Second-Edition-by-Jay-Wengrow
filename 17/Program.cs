using System.Collections;

public class Program
{

    static void Main(string[] args)
    {
        Trie dictionary = new Trie();
        dictionary.Insert("ace");
        dictionary.Insert("act");
        dictionary.Insert("bad");
        dictionary.Insert("bake");
        dictionary.Insert("batter");
        dictionary.Insert("cab");
        dictionary.Insert("catnap");
        dictionary.Insert("catnip");

        // Console.WriteLine(dictionary.Search("cat")?.children);
        // Console.WriteLine(dictionary.AutoComplete("cat").Count());
        // dictionary.Traverse();
        List<string> words = dictionary.AutoCorrect("cxydefedw");
        // List<string> words = dictionary.AutoComplete("cat");
        Console.WriteLine(words.Count());
        foreach(string word in words)
        {
            Console.WriteLine(word);
        }
    }   

    class TrieNode
    {
        public Hashtable children;

        public TrieNode()
        {
            children = new Hashtable();
        }
    }

    class Trie
    {
        public TrieNode root;

        public Trie()
        {
            root = new TrieNode();
        }

        public TrieNode? Search(string word)
        {
            TrieNode currentNode = root;

            foreach (char c in word)
            {
                if(currentNode.children.Contains(c))
                {
                    currentNode = (TrieNode)currentNode.children[c]!;
                }
                else
                {
                    return null;
                }
            }

            return currentNode;            
        }

        public void Insert(string word)
        {
            TrieNode currentNode = root;

            foreach (char c in word)
            {
                if(currentNode.children.Contains(c))
                {
                    currentNode = (TrieNode)currentNode.children[c]!;
                }
                else
                {
                    TrieNode newNode = new TrieNode();
                    currentNode.children[c] = newNode;
                    currentNode = newNode;
                }
            }

            currentNode.children['*'] = null;            
        }

        public List<string> CollectAllWords(TrieNode? node = null, string word = "", List<string>? words = null)
        {
            TrieNode currentNode = node ?? root;
            words ??= new List<string>();

            foreach (DictionaryEntry entry in currentNode.children)
            {
                char key = (char)entry.Key;
                TrieNode? childNode = (TrieNode?)entry.Value;

                if (key == '*')
                {
                    words.Add(word);
                }
                else
                {
                    CollectAllWords(childNode, word + key, words);
                }
            }

            return words;
        }

        public List<string> AutoComplete(string prefix)
        {
            TrieNode? currentNode = Search(prefix);
            if(currentNode == null)
            {
                return new List<string>();
            }
            return CollectAllWords(currentNode, prefix);
        }

        public List<string> AutoCorrect(string prefix)
        {
            while(prefix.Length > 0)
            {
                TrieNode? currentNode = Search(prefix);
                if (currentNode == null)
                {
                    prefix = prefix[0..(prefix.Length - 1)];
                }
                else
                {
                    return CollectAllWords(currentNode, prefix);
                } 
            }
            return new List<string>();
        }

        public void Traverse(TrieNode? node = null)
        {
            TrieNode currentNode = node ?? root;

            foreach (DictionaryEntry entry in currentNode.children)
            {
                char key = (char)entry.Key;
                TrieNode? childNode = (TrieNode?)entry.Value;

                Console.WriteLine(key);
                if (childNode != null)
                {
                    Traverse(childNode);
                }
            }
        }
    }

    

    
}