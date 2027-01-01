using System.IO;

namespace SabreTools.Matching
{
    /// <summary>
    /// File path matching criteria
    /// </summary>
    /// <param name="needle">String representing the search</param>
    /// <param name="matchCase">True to match exact casing, false otherwise</param>
    public class FilePathMatch(string needle, bool matchCase = false)
        : PathMatch($"{Path.DirectorySeparatorChar}{needle}", matchCase, true)
    {
    }
}
