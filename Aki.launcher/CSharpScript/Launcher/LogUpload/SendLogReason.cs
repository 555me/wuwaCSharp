namespace CSharpScript.Launcher.LogUpload;

public class SendLogReason : ISendLogReason
{
	public ELauncherLogUploadReason Reason { get; set; }

	public string? Info { get; set; }
}
