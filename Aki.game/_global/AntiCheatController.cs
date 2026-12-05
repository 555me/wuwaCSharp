using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Controller(0)]
public class AntiCheatController : UiControllerBase
{
	private const float HEARTBEAT_EXCEPTION_FACTOR = 0.5f;

	private Number HEARTBEAT_REPORT_INTERVAL = Number.op_Implicit(TimeUtil.Instance.Hour);

	private Number LastHeartbeatTime = Number.op_Implicit(0);

	private Number LastHeartbeatReportTime = Number.op_Implicit(0);

	private bool DataUndefinedError;

	private static AntiCheatController? _Instance;

	public static AntiCheatController Instance => _Instance;

	protected override bool OnInit()
	{
		DataUndefinedError = false;
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.ChangePlayerInfoId, (Delegate)new Action<int>(OnChangePlayerInfoId));
		EventSystem.Instance.Add(EEventName.SendHeartbeat, (Action)CheckHeartbeat);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.ChangePlayerInfoId, (Delegate)new Action<int>(OnChangePlayerInfoId));
		EventSystem.Instance.Remove(EEventName.SendHeartbeat, (Action)CheckHeartbeat);
	}

	private void OnChangePlayerInfoId(int id)
	{
		int value = PlayerInfoModel.Instance.GetId().Value;
		ThirdPartySdkManager.Instance.SetUserInfoForTpSafe(value.ToString(), value);
		ReportIOSBundleInfo();
	}

	private void ReportIOSBundleInfo()
	{
		if (Info.Instance.IsIosPlatform())
		{
			AntiCheatBundleData bundleData = AntiCheatModel.GetBundleData();
			LogReportController.Instance.LogReport(bundleData);
		}
	}

	private void CheckHeartbeat()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Number val = Number.op_Implicit(TimeUtil.Instance.GetServerTimeStamp());
		if ((val - LastHeartbeatReportTime) * Number.op_Implicit(0.001f) >= HEARTBEAT_REPORT_INTERVAL)
		{
			if (AntiCheatModel.Instance.HasHeartbeatException())
			{
				AntiCheatHeartbeatData heartbeatData = AntiCheatModel.Instance.GetHeartbeatData();
				if (heartbeatData != null)
				{
					LogReportController.Instance.LogReport(heartbeatData);
				}
				else if (!DataUndefinedError && KuroSdkController.Instance.CanUseSdk())
				{
					string text = LoginModel.Instance.GetSdkLoginConfig()?.Uid;
					if (text != null)
					{
						Log.Instance.Error((ELogModule)4, (ELogAuthor)22, "Data undefined", new ReadOnlySpan<(string, object)>(("id", (object)text)));
						DataUndefinedError = true;
					}
				}
				AntiCheatModel.Instance.ResetHeartbeatException();
			}
			LastHeartbeatReportTime = val;
		}
		Number val2 = val - LastHeartbeatTime;
		int heartbeatInterval = Heartbeat.Instance.GetHeartbeatInterval();
		Number val3 = Number.op_Implicit(0.5f * (float)heartbeatInterval);
		if (LastHeartbeatTime > Number.op_Implicit(0) && val2 <= val3)
		{
			AntiCheatModel.Instance.HitHeartbeatException();
		}
		LastHeartbeatTime = val;
	}

	public static AntiCheatController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AntiCheatController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AntiCheatController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public AntiCheatController()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
	}
}
