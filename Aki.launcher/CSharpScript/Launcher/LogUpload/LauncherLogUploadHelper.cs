using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher.LogUpload;

public class LauncherLogUploadHelper
{
	public static ILogUploadParams CreateParams()
	{
		return new LogUploadParams
		{
			Net = new Net
			{
				IsServerConnected = () => false
			},
			PlayerInfoModel = new PlayerInfoModel
			{
				GetId = () => 0
			},
			LocalStorage = new LocalStorage
			{
				GetRecentlyLoginUid = () => LauncherStorageLib.Instance.GetGlobal<int?>(ELauncherStorageGlobalKey.RecentlyLoginUID)
			},
			KuroSdkController = new KuroSdkController
			{
				CanUseSdk = () => CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk()
			},
			LoginModel = new LoginModel
			{
				GetSdkLoginConfigUid = () => (string?)null
			}
		};
	}

	public static void InitLogUpload()
	{
		LauncherLogUpload.Instance.SetParams(CreateParams());
		LauncherLogUpload.Instance.Init();
	}
}
