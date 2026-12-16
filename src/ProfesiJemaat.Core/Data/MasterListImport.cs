namespace ProfesiJemaat.Core.Data;

public sealed class MasterListImport
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DateTime ImportedAt { get; set; }
    public int Added { get; set; }
    public int Updated { get; set; }
    public int Deactivated { get; set; }
    public int ErrorCount { get; set; }
}
