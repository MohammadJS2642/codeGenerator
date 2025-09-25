namespace AspireApp1.ApiService.Models;

public static class SqlTypeMapper
{
    public static string MapToCSharpType(string sqlType)
    {
        return sqlType switch
        {
            "int" => "int",
            "bigint" => "long",
            "bit" => "bool",
            "nvarchar" or "varchar" or "text" => "string",
            "datetime" or "smalldatetime" or "date" => "DateTime",
            "decimal" or "numeric" => "decimal",
            "float" => "double",
            "uniqueidentifier" => "Guid",
            _ => "string"//fallback
        };
    }
}
