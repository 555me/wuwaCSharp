namespace CSharpScript.Game.Module.Menu.SubViews;

public interface ILogUploadOpenParam
{
	EKuroSdkOpenCustomerServerType? OpenSourceType { get; set; }

	bool? AutoStartUpload { get; set; }

	int? ErrorCode { get; set; }
}
