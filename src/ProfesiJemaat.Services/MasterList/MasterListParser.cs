using System.Globalization;
using ClosedXML.Excel;
using ProfesiJemaat.Common.Phones;
using ProfesiJemaat.Common.Strings;
using ProfesiJemaat.Core.MasterList;

namespace ProfesiJemaat.Services.MasterList;

public static class MasterListParser
{
    public const string MissingName = "missing_name";
    public const string InvalidPhone = "invalid_phone";
    public const string DuplicatePhone = "duplicate_phone";

    private const int HeaderSearchRows = 5;
    private const string PhoneHeader = "no.contact";

    private static readonly string[] NameHeaders = ["nama lengkap"];
    private static readonly string[] SekpelHeaders = ["sekpel"];
    private static readonly string[] AgeHeaders = ["usia (saat ini)"];
    private static readonly string[] HobbyHeaders = ["hobby"];
    private static readonly string[] AddressHeaders = ["alamat tempat tinggal (lengkap)"];
    private static readonly string[] JobHeaders = ["pekerjaan"];
    private static readonly string[] HasBusinessHeaders = ["memiliki badan usaha"];
    private static readonly string[] BusinessNameHeaders = ["jika memiliki badan usaha, isi nama badan usaha"];
    private static readonly string[] BusinessFieldHeaders = ["badan usaha bergerak di bidang"];
    private static readonly string[] SkillsHeaders =
        ["keahlian, kompetensi, spesalisasi", "keahlian, kompetensi, spesialisasi"];

    private static readonly string[] Placeholders = ["-", "n/a", "0", "tidak", "tidak ada"];

    public static MasterListParseResult Parse(Stream xlsx)
    {
        XLWorkbook workbook;
        try
        {
            workbook = new XLWorkbook(xlsx);
        }
        catch (Exception exception)
        {
            throw new MasterListFormatException("The file is not a valid xlsx workbook.", exception);
        }

        using (workbook)
        {
            if (workbook.Worksheets.Count == 0)
            {
                throw new MasterListFormatException("The workbook has no sheets.");
            }

            return ParseSheet(workbook.Worksheet(1));
        }
    }

    private static MasterListParseResult ParseSheet(IXLWorksheet sheet)
    {
        var lastRow = sheet.LastRowUsed()?.RowNumber() ?? 0;
        var lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
        var columns = FindHeaderColumns(sheet, lastRow, lastColumn, out var headerRow);

        var phoneColumn = columns[PhoneHeader];
        var nameColumn = Find(columns, NameHeaders);
        var sekpelColumn = Find(columns, SekpelHeaders);
        var ageColumn = Find(columns, AgeHeaders);
        var hobbyColumn = Find(columns, HobbyHeaders);
        var addressColumn = Find(columns, AddressHeaders);
        var jobColumn = Find(columns, JobHeaders);
        var hasBusinessColumn = Find(columns, HasBusinessHeaders);
        var businessNameColumn = Find(columns, BusinessNameHeaders);
        var businessFieldColumn = Find(columns, BusinessFieldHeaders);
        var skillsColumn = Find(columns, SkillsHeaders);

        var rows = new List<MasterListRow>();
        var errors = new List<MasterListRowError>();
        var seenPhones = new HashSet<string>();

        for (var rowNumber = headerRow + 1; rowNumber <= lastRow; rowNumber++)
        {
            var name = ReadText(sheet, rowNumber, nameColumn);
            var phoneText = ReadText(sheet, rowNumber, phoneColumn);
            if (name is null && phoneText is null)
            {
                continue;
            }

            if (name is null)
            {
                errors.Add(new MasterListRowError(rowNumber, MissingName));
                continue;
            }

            if (!PhoneNumberNormalizer.TryNormalize(phoneText, out var phone))
            {
                errors.Add(new MasterListRowError(rowNumber, InvalidPhone));
                continue;
            }

            if (!seenPhones.Add(phone))
            {
                errors.Add(new MasterListRowError(rowNumber, DuplicatePhone));
                continue;
            }

            rows.Add(new MasterListRow(
                rowNumber,
                name,
                phone,
                ReadText(sheet, rowNumber, sekpelColumn),
                ReadText(sheet, rowNumber, ageColumn),
                ReadText(sheet, rowNumber, hobbyColumn),
                ReadText(sheet, rowNumber, addressColumn),
                ReadText(sheet, rowNumber, jobColumn),
                ParseYesNo(ReadText(sheet, rowNumber, hasBusinessColumn)),
                NullIfPlaceholder(ReadText(sheet, rowNumber, businessNameColumn)),
                NullIfPlaceholder(ReadText(sheet, rowNumber, businessFieldColumn)),
                ReadText(sheet, rowNumber, skillsColumn)));
        }

        return new MasterListParseResult(rows, errors);
    }

    private static Dictionary<string, int> FindHeaderColumns(
        IXLWorksheet sheet,
        int lastRow,
        int lastColumn,
        out int headerRow)
    {
        for (var rowNumber = 1; rowNumber <= Math.Min(HeaderSearchRows, lastRow); rowNumber++)
        {
            var columns = new Dictionary<string, int>();
            for (var column = 1; column <= lastColumn; column++)
            {
                var header = NormalizeHeader(sheet.Cell(rowNumber, column).GetString());
                if (header.Length > 0)
                {
                    columns.TryAdd(header, column);
                }
            }

            if (columns.ContainsKey(PhoneHeader))
            {
                headerRow = rowNumber;
                return columns;
            }
        }

        throw new MasterListFormatException("No 'No.Contact' header was found in the first rows of the first sheet.");
    }

    private static string NormalizeHeader(string text) =>
        string.Join(' ', text.ToLowerInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .TrimEnd(':')
            .TrimEnd();

    private static int? Find(Dictionary<string, int> columns, string[] headers)
    {
        foreach (var header in headers)
        {
            if (columns.TryGetValue(header, out var column))
            {
                return column;
            }
        }

        return null;
    }

    private static string? ReadText(IXLWorksheet sheet, int rowNumber, int? column)
    {
        if (column is null)
        {
            return null;
        }

        var cell = sheet.Cell(rowNumber, column.Value);
        if (cell.IsEmpty())
        {
            return null;
        }

        var text = cell.DataType == XLDataType.Number
            ? cell.GetDouble().ToString("0.###############", CultureInfo.InvariantCulture)
            : cell.GetString();
        return text.TrimToNull();
    }

    private static bool? ParseYesNo(string? text) => text?.ToLowerInvariant() switch
    {
        "ya" => true,
        "tidak" => false,
        _ => null,
    };

    private static string? NullIfPlaceholder(string? text) =>
        text is not null && Placeholders.Contains(text.ToLowerInvariant()) ? null : text;
}
