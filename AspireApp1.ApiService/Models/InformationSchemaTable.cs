namespace AspireApp1.ApiService.Models;

public class InformationSchemaTable
{
    public string? TABLE_SCHEMA { get; set; }
    public string? TABLE_NAME { get; set; }
    public string? TABLE_TYPE { get; set; }
    public IList<InformationSchemaColumn>? InformationSchemaColumns { get; set; }
}

public class InformationSchemaColumn
{
    public string? COLUMN_NAME { get; set; }
    public string? TABLE_SCHEMA { get; set; }
    public string? TABLE_NAME { get; set; }
    public int? ORDINAL_POSITION { get; set; }
    public string? IS_NULLABLE { get; set; }
    public string? DATA_TYPE { get; set; }
    public int? CHARACTER_MAXIMUM_LENGTH { get; set; }
}
