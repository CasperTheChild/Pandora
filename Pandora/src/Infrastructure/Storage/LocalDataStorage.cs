using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Pandora.src.Infrastructure.Storage;

public class LocalDataStorage
{
    public async Task SaveAsync<T>(string path, T data)
    {
        try
        {
            using (var stream = File.OpenWrite(path))
            {
                using (var writer = new StreamWriter(stream))
                {
                    string json = JsonSerializer
                        .Serialize(data);

                    await writer.WriteAsync(json);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex} was catched!");
        }

        return;
    }

    public async Task<T?> LoadAsync<T>(string path)
    {
        try
        {
            using (var stream = File.OpenRead(path))
            {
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
