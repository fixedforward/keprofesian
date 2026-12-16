using ClosedXML.Excel;

namespace ProfesiJemaat.Services.MasterList;

public static class MasterListWorkbook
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

    public static MemoryStream BuildSample() =>
        Build(
            Row("Andi Contoh", "081200000001", 1, 34, "Futsal", "Jl. Contoh No. 1, Jakarta", "Software engineer",
                "Ya", "Contoh Digital", "Teknologi", "Web, mobile apps"),
            Row("Budi Contoh", "081200000002", 1, 45, "Memancing", "Jl. Contoh No. 2, Jakarta", "Kontraktor",
                "Ya", "Contoh Bangun", "Konstruksi", "Renovasi rumah"),
            Row("Citra Contoh", "081200000003", 2, 29, "Memasak", "Jl. Contoh No. 3, Depok", "Pemilik katering",
                "Ya", "Dapur Contoh", "Kuliner", "Katering acara"),
            Row("Dewi Contoh", "081200000004", 2, 52, "Membaca", "Jl. Contoh No. 4, Bekasi", "Guru",
                "Tidak", skills: "Matematika SMA"),
            Row("Eko Contoh", "081200000005", 3, 38, "Bersepeda", "Jl. Contoh No. 5, Tangerang", "Akuntan",
                "Ya", "Contoh Konsultan Pajak", "Jasa Keuangan", "Pajak, pembukuan"),
            Row("Fitri Contoh", "081200000006", 3, 41, "Menyanyi", "Jl. Contoh No. 6, Jakarta", "Dokter",
                "Tidak", skills: "Dokter umum"),
            Row("Gilang Contoh", "081200000007", 4, 36, "Fotografi", "Jl. Contoh No. 7, Bogor", "Pengacara",
                "Ya", "Contoh & Rekan", "Hukum", "Hukum perdata"),
            Row("Hana Contoh", "081200000008", 4, 27, "Berkebun", "Jl. Contoh No. 8, Jakarta", "Pedagang",
                "Ya", "Toko Contoh", "Perdagangan", "Grosir sembako"),
            Row("Indra Contoh", "081200000009", 5, 60, "Catur", "Jl. Contoh No. 9, Depok", "Pensiunan",
                "Tidak"),
            Row("Joko Contoh", "081200000010", 5, 31, "Lari", "Jl. Contoh No. 10, Jakarta", "Desainer",
                "Ya", "Studio Contoh", "Lainnya", "Desain grafis"));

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
