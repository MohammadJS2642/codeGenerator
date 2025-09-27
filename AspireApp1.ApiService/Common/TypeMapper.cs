namespace AspireApp1.ApiService.Common;

public static class TypeMapper
{
    public static string MapToCSharpType(string sqlType, bool isNullable)
    {
        string csharpType = sqlType.ToLower() switch
        {
            "int" => "int",
            "bigint" => "long",
            "smallint" => "short",
            "tinyint" => "byte",
            "bit" => "bool",
            "float" => "double",
            "real" => "float",
            "decimal" => "decimal",
            "numeric" => "decimal",
            "money" => "decimal",
            "smallmoney" => "decimal",
            "char" => "string",
            "varchar" => "string",
            "text" => "string",
            "nchar" => "string",
            "nvarchar" => "string",
            "ntext" => "string",
            "date" => "DateTime",
            "datetime" => "DateTime",
            "datetime2" => "DateTime",
            "smalldatetime" => "DateTime",
            "time" => "TimeSpan",
            "datetimeoffset" => "DateTimeOffset",
            "timestamp" => "byte[]",
            "uniqueidentifier" => "Guid",
            _ => "object"
        };
        return isNullable && csharpType != "string" && csharpType != "byte[]" ? csharpType + "?" : csharpType;
    }
}
