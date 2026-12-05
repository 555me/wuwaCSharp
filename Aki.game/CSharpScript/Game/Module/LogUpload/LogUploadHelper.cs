using CSharpScript.Game.Common;
using CSharpScript.Launcher.LogUpload;

namespace CSharpScript.Game.Module.LogUpload;

public static class LogUploadHelper
{
	public static ILogUploadParams CreateParams()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
		//IL_00f6: Expected Obj, but got Unknown
		return (ILogUploadParams)new LogUploadParams
		{
			Net = (INet)new Net
			{
				IsServerConnected = () => Net.Instance.IsServerConnected()
			},
			PlayerInfoModel = (IPlayerInfoModel)new PlayerInfoModel
			{
				GetId = () => PlayerInfoModel.Instance.GetId()
			},
			LocalStorage = (ILocalStorage)new LocalStorage
			{
				GetRecentlyLoginUid = () =>
				{
					int global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.RecentlyLoginUID, 0);
					return (global == 0) ? ((int?)null) : new int?(global);
				}
			},
			KuroSdkController = (IKuroSdkController)new KuroSdkController
			{
				CanUseSdk = () => KuroSdkController.Instance.CanUseSdk()
			},
			LoginModel = (ILoginModel)new LoginModel
			{
				GetSdkLoginConfigUid = () => LoginModel.Instance.GetSdkLoginConfig()?.Uid
			}
		};
	}
}
