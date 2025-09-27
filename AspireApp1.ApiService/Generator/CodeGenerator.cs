using Scriban;

namespace AspireApp1.ApiService.Generator;

public static class CodeGenerator
{
    public static void GenerateEntity(string outputPath, string namespaceName, string tableName, List<object> columns)
    {
        var template = File.ReadAllBytes("./Templates/EntityTemplate.scriban");
        var templatePars = Template.Parse(System.Text.Encoding.UTF8.GetString(template));
        var result = templatePars.Render(new { Namespace = namespaceName, TableName = tableName, Columns = columns });
        var filePath = Path.Combine(outputPath, $"{tableName}.cs");
        File.WriteAllText(filePath, result);
    }
}
