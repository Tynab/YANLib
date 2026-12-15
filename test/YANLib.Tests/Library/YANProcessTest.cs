using System.Diagnostics;

namespace YANLib.Tests.Library;

public partial class YANProcessTest
{
    #region KillAllProcessesByName

    [Fact]
    public async Task KillAllProcessesByName_NullName_DoesNotThrowException_Process()
    {
        // Arrange
        string? processName = null;

        // Act & Assert
        await processName.KillAllProcessesByName();
    }

    [Fact]
    public async Task KillAllProcessesByName_EmptyName_DoesNotThrowException_Process()
    {
        // Arrange
        var processName = string.Empty;

        // Act & Assert
        await processName.KillAllProcessesByName();
    }

    [Fact]
    public async Task KillAllProcessesByName_WhitespaceName_DoesNotThrowException_Process()
    {
        // Arrange
        var processName = "   ";

        // Act & Assert
        await processName.KillAllProcessesByName();
    }

    [Fact]
    public async Task KillAllProcessesByName_NonExistentProcess_DoesNotThrowException_Process()
    {
        // Arrange
        var processName = "NonExistentProcessName12345";

        // Act & Assert
        await processName.KillAllProcessesByName();
    }

    [Fact]
    public async Task KillAllProcessesByName_ValidProcessName_KillsProcess_Process()
    {
        // Arrange (a renamed copy of /bin/sleep on Linux; elsewhere the test has nothing to run)
        using var sleepers = new SleepProcesses();

        if (!sleepers.IsSupported)
        {
            return;
        }

        var name = SleepProcesses.UniqueName();
        using var process = sleepers.Start(name);

        // Act
        await name.KillAllProcessesByName();

        // Assert
        Assert.True(process.WaitForExit(ExitTimeout));
        Assert.True(process.HasExited);
    }

    #endregion
}
