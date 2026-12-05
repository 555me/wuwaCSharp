using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.MailBind;

[Model(0)]
public class MailBindModel : ModelBase
{
	private bool IsBind;

	private bool IsReward;

	private float CloseTime;

	private static MailBindModel? _Instance;

	public static MailBindModel Instance => _Instance;

	public void UpdateByProtoMailBindInfo(MailBindInfo mainBindInfo)
	{
		IsBind = mainBindInfo.IsBind;
		IsReward = mainBindInfo.IsReward;
		CloseTime = (float)mainBindInfo.CloseTime / 1000f;
	}

	public bool GetIsBind()
	{
		return IsBind;
	}

	public bool GetIsReward()
	{
		return IsReward;
	}

	public double GetCloseTime()
	{
		return CloseTime;
	}

	public EMailBindState GetState()
	{
		if (IsReward)
		{
			return EMailBindState.HasReward;
		}
		if (IsBind)
		{
			return EMailBindState.CanReward;
		}
		return EMailBindState.NotBind;
	}

	public string? GetRemainTimeText(double endTime)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max(endTime - serverTime, 1.0);
		(ETimeType, ETimeType) timeTypeData = GetTimeTypeData(Number.op_Implicit(num));
		if ((int)timeTypeData.Item1 == 0)
		{
			return TextConfig.Instance.GetTextById("NotEnoughOneHour");
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		if (localTextNew == null)
		{
			return null;
		}
		ICountDown countDownDataFormat = TimeUtil.Instance.GetCountDownDataFormat2(num, timeTypeData.Item1, timeTypeData.Item2);
		string text = ((countDownDataFormat != null) ? countDownDataFormat.CountDownText : null) ?? "";
		return StringUtils.Format(localTextNew, new string[1] { text });
	}

	public (ETimeType, ETimeType) GetTimeTypeData(Number remainTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (remainTime > Number.op_Implicit(86400))
		{
			return ((ETimeType)3, (ETimeType)2);
		}
		if (remainTime > Number.op_Implicit(3600))
		{
			return ((ETimeType)2, (ETimeType)2);
		}
		return ((ETimeType)0, (ETimeType)0);
	}

	public bool CheckMailBindRedDot()
	{
		if (GetIsReward())
		{
			return false;
		}
		if (GetIsBind())
		{
			return true;
		}
		long? nextShowRedDotTime = GetNextShowRedDotTime();
		if (!nextShowRedDotTime.HasValue)
		{
			return true;
		}
		if (TimeUtil.Instance.GetServerTimeStamp() >= (double)nextShowRedDotTime.Value)
		{
			return true;
		}
		return false;
	}

	public bool CheckGlobalMailBindOpen()
	{
		if (!KuroSdkController.Instance.GetIfGlobalSdk())
		{
			return false;
		}
		if (FeatureRestrictionTemplate.TemplateForPioneerClient.Check())
		{
			return false;
		}
		if (GetIsReward() && TimeUtil.Instance.GetServerTime() > GetCloseTime())
		{
			return false;
		}
		return true;
	}

	public void SetNextShowRedDotTime(long nextTime)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)9) as ServerStorageLong).Set(nextTime);
	}

	public long? GetNextShowRedDotTime()
	{
		ServerStorageUtil.OverrideLocalNumberToServerLong(ELocalStoragePlayerKey.MailBindNextShowRedDotTime, (EClientStorageSystemIdType)9);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)9) as ServerStorageLong).Get();
	}

	public static MailBindModel GetOrCreateInstance()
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
		_Instance = new MailBindModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MailBindModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
