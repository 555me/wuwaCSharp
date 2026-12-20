using System;
using Aki.Protocol;
using CSharpScript.Core.Extensions;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Platform;
using CSharpScript.Typing;
using Google.Protobuf;
using UnrealEngine;

public class ThirdPartySdkManager : Singleton
{
	private const int ACE_DATA_TRANSFER_INTERVAL_PC = 100;

	private const int ACE_DATA_TRANSFER_INTERVAL_MOBILE = 4000;

	private TimerHandle? AceDataTransferTimerId;

	private static ThirdPartySdkManager? _instance;

	public static ThirdPartySdkManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new ThirdPartySdkManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		string packageConfigOrDefault = BaseConfigController.Instance.GetPackageConfigOrDefault("Stream", (string)null);
		string packageConfigOrDefault2 = BaseConfigController.Instance.GetPackageConfigOrDefault("Changelist", "");
		FCrashSightProxy.SetBranchInfo(packageConfigOrDefault, packageConfigOrDefault2);
		string appChangeList = UKuroLauncherLibrary.GetAppChangeList();
		FCrashSightProxy.SetCustomData("AppChangelist", appChangeList);
		if (UKuroStaticLibrary.IsModuleLoaded("TpSafe"))
		{
			if (AceDataTransferTimerId != null)
			{
				TimerSystem.Instance.Remove(AceDataTransferTimerId);
				AceDataTransferTimerId = null;
			}
			InitDataTransferTimerForTpSafe();
			Net.Instance.Register((ENotifyMessageId)18756, (Action<IMessage, CallbackStatus>)AceAntiDataNotify);
		}
		if (Platform.Instance.IsAndroidPlatform())
		{
			bool flag = UKuroAudioStatics.IsAndroidApiUsingOpenSL();
			FCrashSightProxy.SetCustomData("AudioAPI", flag ? "OpenSL" : "AAudio");
		}
		TestCrashSight();
	}

	private void TestCrashSight()
	{
		if (UBlueprintPathsLibrary.FileExists(UKuroLauncherLibrary.GameSavedDir() + "crashes/trigger"))
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)22, "崩溃测试！", default(ReadOnlySpan<(string, object)>));
			FCrashSightProxy.Test();
		}
	}

	public void SetUserInfo(string userId)
	{
		if (!(userId == ""))
		{
			SetUserIdForCrashSight(userId);
		}
	}

	private void SetUserIdForCrashSight(string userId)
	{
		FCrashSightProxy.SetUserId(userId);
	}

	public void SetUserInfoForTpSafe(string userId, int playerId)
	{
		FCrashSightProxy.SetCustomData("PlayerId", playerId.ToString());
		if (UKuroStaticLibrary.IsModuleLoaded("TpSafe"))
		{
			int accountTypeByChannel = GetAccountTypeByChannel();
			int num = 0;
			FTpSafeProxy.SetUserInfo(accountTypeByChannel, num, userId, playerId);
		}
	}

	public void InitDataTransferTimerForTpSafe()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		int num = 4000;
		if (Platform.Instance.IsWindowsPlatform())
		{
			num = 100;
		}
		AceDataTransferTimerId = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			SendAceData();
		}), (float)num, 1f, (Stat)null, (string)null, true);
	}

	private void SendAceData()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (Net.Instance.IsServerConnected())
		{
			FArrayBuffer antiData = FTpSafeProxy.GetAntiData();
			if (antiData.Length != 0)
			{
				AceAntiDataPush val = AceAntiDataPush.Create();
				val.AntiData = ByteString.CopyFrom(ArrayBufferExtension.ToByteArray(antiData));
				Net.Instance.Send((EPushMessageId)27745, (IMessage)(object)val);
			}
		}
	}

	private unsafe void AceAntiDataNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		byte[] array = ((AceAntiDataNotify)msg).AntiData.ToByteArray();
		fixed (byte* data = array)
		{
			FArrayBuffer val = new FArrayBuffer
			{
				Data = data,
				Length = (ulong)array.Length
			};
			FTpSafeProxy.RecvAntiData(ref val);
		}
	}

	private int GetAccountTypeByChannel()
	{
		if (Platform.Instance.IsWindowsPlatform())
		{
			return 601;
		}
		return 99;
	}

	public void Logout()
	{
		FTpSafeProxy.Logout();
	}

	public void Clear()
	{
		if (AceDataTransferTimerId != null)
		{
			TimerSystem.Instance.Remove(AceDataTransferTimerId);
			AceDataTransferTimerId = null;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		ThirdPartySdkManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static ThirdPartySdkManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
