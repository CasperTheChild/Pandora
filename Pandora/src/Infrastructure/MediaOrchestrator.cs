using System.IO;
using System.Windows.Media;

namespace Pandora.src.Infrastructure;

public class MediaOrchestrator
{
    private MediaPlayer player = new();

    public MediaOrchestrator() { }

    public void AssignAudioPath(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException(path);

        player.Open(new Uri(path));
    }

    public void RunPlayer()
    {
        player.Play();
    }

    public void StopPlayer()
    {
        player.Stop();
    }
}
