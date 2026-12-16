using System.Text;
using ProfesiJemaat.Core.MasterList;
using ProfesiJemaat.Services.MasterList;

namespace ProfesiJemaat.Services.Tests.MasterList;

public class MasterListParserTests
{
    [Fact]
    public void Parse_HeaderBelowTitleRow_ReadsAllRows()
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", "081200000001", sekpel: 4, age: 50, address: "Fake Street 1"),
            MasterListWorkbook.Row("Fake Person Two", "081200000002"));

        var result = MasterListParser.Parse(xlsx);

        Assert.Empty(result.Errors);
        Assert.Equal(2, result.Rows.Count);
        Assert.Equal(3, result.Rows[0].RowNumber);
        Assert.Equal("Fake Person One", result.Rows[0].FullName);
        Assert.Equal("6281200000001", result.Rows[0].PhoneNormalized);
        Assert.Equal("4", result.Rows[0].Sekpel);
        Assert.Equal("50", result.Rows[0].Age);
        Assert.Equal("Fake Street 1", result.Rows[0].Address);
        Assert.Equal("Fake Person Two", result.Rows[1].FullName);
    }

    [Fact]
    public void Parse_PhoneStoredAsNumber_NormalizesPhone()
    {
        using var xlsx = MasterListWorkbook.Build(MasterListWorkbook.Row("Fake Person One", 8119990001L));

        var result = MasterListParser.Parse(xlsx);

        Assert.Empty(result.Errors);
        Assert.Equal("628119990001", Assert.Single(result.Rows).PhoneNormalized);
    }

    [Fact]
    public void Parse_YaTidakEmpty_MapsHasBusiness()
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", "081200000001", hasBusiness: "Ya"),
            MasterListWorkbook.Row("Fake Person Two", "081200000002", hasBusiness: "Tidak"),
            MasterListWorkbook.Row("Fake Person Three", "081200000003", hasBusiness: null));

        var result = MasterListParser.Parse(xlsx);

        Assert.Equal([true, false, null], result.Rows.Select(row => row.HasBusiness));
    }

    [Theory]
    [InlineData("-")]
    [InlineData("N/A")]
    [InlineData("0")]
    [InlineData(0)]
    [InlineData("Tidak")]
    [InlineData("Tidak ada")]
    public void Parse_PlaceholderBusinessName_ReturnsNull(object placeholder)
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", "081200000001", businessName: placeholder, businessField: placeholder));

        var row = Assert.Single(MasterListParser.Parse(xlsx).Rows);

        Assert.Null(row.BusinessName);
        Assert.Null(row.BusinessField);
    }

    [Fact]
    public void Parse_RealBusinessNameAndField_AreKept()
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row(
                "Fake Person One",
                "081200000001",
                businessName: "PT Fake Maju",
                businessField: "Distribusi",
                skills: "Sales"));

        var row = Assert.Single(MasterListParser.Parse(xlsx).Rows);

        Assert.Equal("PT Fake Maju", row.BusinessName);
        Assert.Equal("Distribusi", row.BusinessField);
        Assert.Equal("Sales", row.Skills);
    }

    [Fact]
    public void Parse_InvalidPhone_AddsRowErrorAndKeepsOtherRows()
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", "081200000001"),
            MasterListWorkbook.Row("Fake Person Two", "abc"),
            MasterListWorkbook.Row("Fake Person Three", "081200000003"));

        var result = MasterListParser.Parse(xlsx);

        Assert.Equal(new MasterListRowError(4, "invalid_phone"), Assert.Single(result.Errors));
        Assert.Equal(["Fake Person One", "Fake Person Three"], result.Rows.Select(row => row.FullName));
    }

    [Fact]
    public void Parse_DuplicatePhone_AddsErrorForSecondRow()
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", "081200000001"),
            MasterListWorkbook.Row("Fake Person Two", "+62 812-0000-0001"));

        var result = MasterListParser.Parse(xlsx);

        Assert.Equal(new MasterListRowError(4, "duplicate_phone"), Assert.Single(result.Errors));
        Assert.Equal("Fake Person One", Assert.Single(result.Rows).FullName);
    }

    [Fact]
    public void Parse_MissingName_AddsRowError()
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", "081200000001"),
            MasterListWorkbook.Row(null, "081200000002"));

        var result = MasterListParser.Parse(xlsx);

        Assert.Equal(new MasterListRowError(4, "missing_name"), Assert.Single(result.Errors));
        Assert.Single(result.Rows);
    }

    [Fact]
    public void Parse_EmptyRow_IsSkippedWithoutError()
    {
        using var xlsx = MasterListWorkbook.Build(
            MasterListWorkbook.Row("Fake Person One", "081200000001"),
            MasterListWorkbook.Row(null, null),
            MasterListWorkbook.Row("Fake Person Two", "081200000002"));

        var result = MasterListParser.Parse(xlsx);

        Assert.Empty(result.Errors);
        Assert.Equal(2, result.Rows.Count);
    }

    [Fact]
    public void Parse_NoPhoneHeader_ThrowsMasterListFormatException()
    {
        var headers = MasterListWorkbook.DefaultHeaders
            .Select(header => header == MasterListWorkbook.PhoneHeader ? "Telepon" : header)
            .ToList();
        using var xlsx = MasterListWorkbook.BuildWithHeaders(headers, MasterListWorkbook.Row("Fake Person One", "081200000001"));

        Assert.Throws<MasterListFormatException>(() => MasterListParser.Parse(xlsx));
    }

    [Fact]
    public void Parse_NotAnXlsx_ThrowsMasterListFormatException()
    {
        using var notAnXlsx = new MemoryStream(Encoding.UTF8.GetBytes("this is plain text, not a workbook"));

        Assert.Throws<MasterListFormatException>(() => MasterListParser.Parse(notAnXlsx));
    }
}
