namespace SabreTools.IO.Compression.RVZPack
{
    /// <summary>
    /// File entry with start and end byte offsets on disc
    /// </summary>
    public struct FileEntry
    {
        /// <summary>
        /// Indicates if the entry respresents a directory
        /// </summary>
        public bool IsDirectory { get; set; }

        /// <summary>
        /// Starting data offset for the entry
        /// </summary>
        public long FileStart { get; set; }

        /// <summary>
        /// Ending data offset for the entry
        /// </summary>
        public long FileEnd { get; set; }
    }
}
