namespace CSharpScript.Launcher.LogUpload;

public class LogUploadParams : ILogUploadParams
{
	public INet Net { get; set; }

	public IPlayerInfoModel PlayerInfoModel { get; set; }

	public ILocalStorage LocalStorage { get; set; }

	public IKuroSdkController KuroSdkController { get; set; }

	public ILoginModel LoginModel { get; set; }
}
