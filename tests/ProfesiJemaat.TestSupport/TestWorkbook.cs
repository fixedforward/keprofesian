using ClosedXML.Excel;

namespace ProfesiJemaat.TestSupport;

public static class TestWorkbook
{
    public const string PhoneHeader = "No.Contact";

    public static IReadOnlyList<string> DefaultHeaders { get; } =
    [
        "No",
        "Sekpel",
        "Nama Lengkap:",
        PhoneHeader,
        "Hobby:",
        "Usia (saat ini):",
        "Alamat Tempat Tinggal (Lengkap):",
        "Pekerjaan:",
        "Memiliki Badan Usaha:",
        "Jika memiliki Badan Usaha, isi Nama Badan Usaha:",
        "Badan Usaha  bergerak di bidang:",
        "Keahlian, kompetensi, spesalisasi:",
    ];

    public static MemoryStream Build(params object?[][] personRows) =>
        BuildWithHeaders(DefaultHeaders, personRows);

    public static MemoryStream BuildWithHeaders(IReadOnlyList<string> headers, params object?[][] personRows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet("Form Responses 1");
        sheet.Cell(1, 1).Value = "DATABASE TEST 2026 - FAKE CHURCH";
        WriteRow(sheet, 2, headers.Cast<object?>().ToArray());
        for (var i = 0; i < personRows.Length; i++)
        {
            WriteRow(sheet, 3 + i, personRows[i]);
        }

        var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;
        return stream;
    }

    public static object?[] Row(
        string? name,
        object? phone,
        object? sekpel = null,
        object? age = null,
        string? hobby = null,
        string? address = null,
        string? job = null,
        string? hasBusiness = null,
        object? businessName = null,
        object? businessField = null,
        string? skills = null) =>
        [null, sekpel, name, phone, hobby, age, address, job, hasBusiness, businessName, businessField, skills];

    private static void WriteRow(IXLWorksheet sheet, int rowNumber, object?[] values)
    {
        for (var column = 0; column < values.Length; column++)
        {
            sheet.Cell(rowNumber, column + 1).Value = XLCellValue.FromObject(values[column]);
        }
    }
}
