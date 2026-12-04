using System.IO;

namespace Scripts.Features.PhotoComposition.Modules
{
    public sealed class ThumbnailWriter
    {
        public void Write(string path, byte[] png)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var temporaryPath = path + ".tmp";
            try
            {
                File.WriteAllBytes(temporaryPath, png);
                if (File.Exists(path))
                    File.Replace(temporaryPath, path, null);
                else
                    File.Move(temporaryPath, path);
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
