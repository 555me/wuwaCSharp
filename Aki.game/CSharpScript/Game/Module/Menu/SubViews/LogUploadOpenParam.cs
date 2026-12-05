namespace CSharpScript.Game.Module.Menu.SubViews;

public class LogUploadOpenParam : ILogUploadOpenParam
{
	public EKuroSdkOpenCustomerServerType? OpenSourceType { get; set; }

	public bool? AutoStartUpload { get; set; }

	public int? ErrorCode { get; set; }
}
