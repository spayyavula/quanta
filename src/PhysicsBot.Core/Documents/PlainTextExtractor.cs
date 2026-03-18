using System.Text;

namespace PhysicsBot.Core.Documents;

public class PlainTextExtractor : ITextExtractor
{
    public string Extract(string filePath)
    {
        return File.ReadAllText(filePath, Encoding.UTF8);
    }
}
