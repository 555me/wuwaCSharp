namespace CSharpScript.Launcher.LogUpload;

public interface ILogUploadParams
{
	INet Net { get; }

	IPlayerInfoModel PlayerInfoModel { get; }

	ILocalStorage LocalStorage { get; }

	IKuroSdkController KuroSdkController { get; }

	ILoginModel LoginModel { get; }
}
