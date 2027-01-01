using System.IO;
using System.Text;

namespace WindowsIsland
{
    // A file is written beside the real one and then moved over it, so a crash or a power cut never leaves half a file.
    static class SafeFile
    {
        public static void Write(string path, string text)
        {
            string temp = path + ".tmp";
            using (FileStream stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                byte[] bytes = new UTF8Encoding(false).GetBytes(text);
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true); // On the disk before it takes the old file's place
            }
            File.Move(temp, path, true);
        }
    }
}
