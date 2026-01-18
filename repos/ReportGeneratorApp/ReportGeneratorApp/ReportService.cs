using ReportGeneratorApp;

public class ReportService
{
    private readonly Dictionary<string, IReportGenerator> _generators;

    public ReportService(IEnumerable<IReportGenerator> generators)
    {
        if (generators == null) throw new ArgumentNullException(nameof(generators));

        _generators = generators.ToDictionary(
            g => g.ReportType,
            g => g
        );
    }

    public string GenerateReport(string reportType)
    {
        if (_generators.TryGetValue(reportType, out var generator))
        {
            return generator.Generate();
        }

        var availableTypes = string.Join(", ", _generators.Keys.OrderBy(k => k));
        throw new ArgumentException($"Тип отчета '{reportType}' не поддерживается. Доступные: {availableTypes}");
    }
}