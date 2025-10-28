namespace LAP.Contracts.Interfaces
{
    public interface IDataItem
    {
        int Id { get; set; }
        string DisplayName { get; }
        bool IsSelected { get; }
    }
}
