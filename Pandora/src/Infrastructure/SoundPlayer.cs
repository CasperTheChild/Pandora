using System.IO;
using System.Windows.Media;

namespace Pandora.src.Infrastructure;

public class SoundPlayer
{
    private MediaPlayer player = new();

    public void AssignAudioPath(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException(path);

        player.Open(new Uri(path));
    }

    public void RunPlayer()
    {
        if (!player.HasAudio)
            throw new Exception("Audio isn't loaded yet!");

        player.Play();
    }

    public void StopPlayer()
    {
        player.Stop();
    }
}
