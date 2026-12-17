using Microsoft.Win32;
using Pandora.src.Application;
using Pandora.src.Domain;
using Pandora.src.Infrastructure;
using Pandora.src.Infrastructure.Persistence;
using Pandora.src.Infrastructure.Storage;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows;

namespace Pandora;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow 
    : Window
{
    private MediaManager mediaManager;

    private MediaOrchestrator mediaOrchestrator = new();

    private string FilePath { get; set; } = string.Empty;
    private string FileName { get; set; } = string.Empty;

    private string RunPath { get; set; } = string.Empty;

    public MainWindow()
    {
        CheckAppDataDirectory();

        InitializeComponent();
    }

    async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        mediaManager = await MediaManager.CreateAsync();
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

        if (!File.Exists(AppDataPath.MediaLibraryPath))
        {
            using (File.Create(AppDataPath.MediaLibraryPath)) { };
        }

        // create the first base medialist
    }

    //public void InputFileName(object sender, RoutedEventArgs e)
    //{

    //}

    public void SelectAudioFile(object sender, RoutedEventArgs e)
    {
        var dialogue = new OpenFileDialog();

        if (dialogue.ShowDialog() == true)
        {
            FilePath = dialogue.FileName;

            // filter

            MessageBox.Show(FilePath);
        }
    }

    public async void FinishInputtingFile(object sender, RoutedEventArgs e)
    {
        FileName = txtName.Text;
        
        //string filename = FilePath.Split('\\')[^1];
        //FileManager.CopyAudioFile(FilePath, FileName); commented for testing

        RunPath = Path.Combine(AppDataPath.AudioDirPath, FileName);

        var mediaItem = new MediaItem(
            MediaItemId.Generate(),
            FileName,
            RunPath,
            true,
            new Configuration());

        await mediaManager.AddMediaItem(mediaItem);
    }


    public void RunAudioFile(object sender, RoutedEventArgs e)
    {
        mediaOrchestrator.AssignAudioPath(RunPath);

        mediaOrchestrator.RunPlayer();
    }
}

//C:\Users\user\AppData\Local\Pandora\Pandora\Data\Media\Audio