namespace DMSFITUEF.Data
{
    public class TKBMoiGiangRowDto
    {
        public Dictionary<string, string?> Columns { get; set; } = new();

        public string? Get(params string[] columnNames)
        {
            foreach (var name in columnNames)
            {
                if (Columns.TryGetValue(name, out var value))
                    return value;
            }

            return null;
        }
    }
}
