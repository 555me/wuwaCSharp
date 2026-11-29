namespace CSharpScript.Launcher.LogUpload;

public interface ISendLogReason
{
	ELauncherLogUploadReason Reason { get; set; }

	string? Info { get; set; }
}
