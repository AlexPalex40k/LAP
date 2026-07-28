namespace LAP.Resources;

internal sealed class TestDataRecord
{
    public long Id { get; set; }

    public required string DataSet { get; set; }

    public int Position { get; set; }

    public required string Payload { get; set; }
}