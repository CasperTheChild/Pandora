using Microsoft.Win32;
using Pandora.src.Infrastructure;
using Pandora.src.Infrastructure.Persistence;
using Pandora.src.Infrastructure.Storage;
using System.IO;
using System.Media;
using System.Windows;

namespace Pandora;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow 
    : Window
{
    public MainWindow()
    {
        CheckAppDataDirectory();

        InitializeComponent();
    }

    private void CheckAppDataDirectory()
    {
        if (!Directory.Exists(AppDataPath.Root))
        {
            Directory.CreateDirectory(AppDataPath.Root);
        }

        if (!Directory.Exists(AppDataPath.DataPath))
        {
            Directory.CreateDirectory(AppDataPath.DataPath);
        }

        if (!Directory.Exists(AppDataPath.MediaDirPath))
        {
            Directory.CreateDirectory(AppDataPath.MediaDirPath);
        }

        if (!Directory.Exists(AppDataPath.AudioDirPath))
        {
            Directory.CreateDirectory(AppDataPath.AudioDirPath);
        }

        if (!Directory.Exists(AppDataPath.SettingsDirPath))
        {
            Directory.CreateDirectory(AppDataPath.SettingsDirPath);
        }

        if (!File.Exists(AppDataPath.SettingsPath))
        {
            using (File.Create(AppDataPath.SettingsPath)) { };
        }

        if (!File.Exists(AppDataPath.MediaListPath))
        {
            using (File.Create(AppDataPath.MediaListPath)) { };
        }

        // create the first base medialist
    }

    private string runPath;
    private MediaOrchestrator player = new();

    public void SelectAudioFile(object sender, RoutedEventArgs e)
    {
        var dialogue = new OpenFileDialog();

        if (dialogue.ShowDialog() == true)
        {
            string filepath = dialogue.FileName;

            // filter
            //var extension = System.IO.Path.GetExtension(filepath);

            // create a copy of the file in data
            string filename = dialogue.FileName.Split('\\')[^1];
            FileManager.CopyAudioFile(filepath, filename);

            runPath = Path.Combine(AppDataPath.AudioDirPath, filename);

            // register it
            MessageBox.Show(filepath);
        }
    }

    public void RunAudioFile(object sender, RoutedEventArgs e)
    {
        player.AssignAudioPath(runPath);

        //MessageBox.Show(runPath);
        player.RunPlayer();
    }
}