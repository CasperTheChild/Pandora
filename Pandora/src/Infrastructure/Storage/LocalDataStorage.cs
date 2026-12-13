using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pandora.src.Infrastructure.Storage;

public static class LocalDataStorage
{
    public static async Task SaveAsync<T>(string path, T data)
    {
        try
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                string json = JsonSerializer
                    .Serialize(data);

                await sw.WriteLineAsync(json);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex} was catched!");
        }

        return;
    }

    public static async Task<T?>? LoadAsync<T>(string path)
    {
        try {
            using (StreamReader sr = new StreamReader(path))
            {
                string json = sr.ReadToEnd();

                FileStream stream = File.OpenRead(json);
                T? item = await JsonSerializer
                    .DeserializeAsync<T>(stream);

                return item;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex} was catched!");
        }

        return default(T?);
    }

    static Task DeleteAsync(string path)
    {
        throw new NotImplementedException();
    }

    static Task<bool> Exists(string path)
    {
        throw new NotImplementedException();
    }
}
