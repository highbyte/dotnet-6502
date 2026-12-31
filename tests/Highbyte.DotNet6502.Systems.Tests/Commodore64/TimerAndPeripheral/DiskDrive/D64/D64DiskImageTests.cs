using Highbyte.DotNet6502.Systems.Commodore64.TimerAndPeripheral.DiskDrive.D64;

namespace Highbyte.DotNet6502.Systems.Tests.Commodore64.TimerAndPeripheral.DiskDrive.D64;

public class D64DiskImageTests
{
    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 1)]
    [InlineData(5, 4)]
    [InlineData(254, 253)]
    [InlineData(255, 254)]
    public void ReadFileContent_UsesLastByteIndexInFinalSector(int marker, int payloadLength)
    {
        var data = new byte[256];
        data[1] = (byte)marker;
        var payload = Enumerable.Range(0, payloadLength).Select(i => (byte)i).ToArray();
        payload.CopyTo(data, 2);

        Assert.Equal(payload, CreateDisk(data).ReadFileContent("TEST"));
    }

    [Fact]
    public void ReadFileContent_IncludesFullFinalSectorAfterAnotherSector()
    {
        var data = new byte[512];
        data[0] = 1; // Track 1, sector 1 follows track 1, sector 0.
        data[1] = 1;
        Array.Fill(data, (byte)0x55, 2, 254);
        data[257] = 255;
        Array.Fill(data, (byte)0xaa, 258, 254);

        var expected = Enumerable.Repeat((byte)0x55, 254).Concat(Enumerable.Repeat((byte)0xaa, 254));
        Assert.Equal(expected, CreateDisk(data).ReadFileContent("TEST"));
    }

    [Fact]
    public void ReadFileContent_RejectsZeroFinalSectorMarker()
    {
        var disk = CreateDisk(new byte[256]);

        Assert.Throws<InvalidDataException>(() => disk.ReadFileContent("TEST"));
    }

    private static D64DiskImage CreateDisk(byte[] data) => new()
    {
        RawDiskData = data,
        Files = { new D64FileEntry { FileName = "TEST", StartTrack = 1, StartSector = 0 } }
    };
}
