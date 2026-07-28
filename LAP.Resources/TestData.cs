using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;

namespace LAP.Resources;

public static class TestData
{
    public const string AllPatientsFile = "AllPatients";
    public const string SampleDataFile = "SampleData";
    public const string ResearchAnalysisFile = "LaboratoryResearch";
    public const string DeviceDataFile = "DeviceData";
    public const string ResearchResultsFile = "ResearchResults";
    public const string ProcessDataFile = "ProcessData";
    public const string ReportSectionsFile = "ReportSections";
    public const string WarehouseProductionFile = "WarehouseProduction";
    public const string WarehouseProcurementFile = "WarehouseProcurement";

    public const string TestDirectory = "TestData";
    public const string DatabaseFile = "TestData.db";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    public static string GetDatabasePath()
    {
        return Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            TestDirectory,
            DatabaseFile);
    }

    public static Task LoadFromFileAsync<T>(
        ObservableCollection<T> collection)
        where T : class
    {
        return LoadFromFileAsync(collection, ProcessDataFile);
    }

    public static async Task LoadFromFileAsync<T>(
        ObservableCollection<T> collection,
        string dataSet)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(collection);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataSet);

        try
        {
            await using var context = CreateContext();
            await EnsureDatabaseCreatedAsync(context);

            List<string> payloads = await context.Records
                .AsNoTracking()
                .Where(record => record.DataSet == dataSet)
                .OrderBy(record => record.Position)
                .Select(record => record.Payload)
                .ToListAsync();

            collection.Clear();

            foreach (string payload in payloads)
            {
                T? item = JsonSerializer.Deserialize<T>(
                    payload,
                    SerializerOptions);

                if (item is not null)
                {
                    collection.Add(item);
                }
            }
        }
        catch (Exception e)
        {
            ShowDatabaseError(e);
            throw;
        }
    }

    public static async Task SaveAsync<T>(
        IEnumerable<T> data,
        string dataSet)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataSet);

        try
        {
            await using var context = CreateContext();
            await EnsureDatabaseCreatedAsync(context);

            List<TestDataRecord> existingRecords = await context.Records
                .Where(record => record.DataSet == dataSet)
                .ToListAsync();

            context.Records.RemoveRange(existingRecords);

            int position = 0;
            foreach (T item in data)
            {
                context.Records.Add(new TestDataRecord
                {
                    DataSet = dataSet,
                    Position = position++,
                    Payload = JsonSerializer.Serialize(item, SerializerOptions)
                });
            }

            await context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            ShowDatabaseError(e);
            throw;
        }
    }

    private static TestDataContext CreateContext()
    {
        string databasePath = GetDatabasePath();
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
        return new TestDataContext(databasePath);
    }

    private static async Task EnsureDatabaseCreatedAsync(
        TestDataContext context)
    {
        bool databaseWasCreated = await context.Database.EnsureCreatedAsync();

        if (databaseWasCreated)
        {
            context.Records.AddRange(TestDataSeed.CreateRecords());
            await context.SaveChangesAsync();
        }
    }

    private static void ShowDatabaseError(Exception exception)
    {
        MessageBox.Show(
            $"{Dictionary.Deserialization_error}:\n{exception.Message}",
            Dictionary.Error,
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }
}
