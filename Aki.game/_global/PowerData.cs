using System;
using CSharpScript.Game.Common.Event;

public class PowerData
{
	protected int ItemId;

	protected int CurrentPower;

	protected double FinishUpdateTime;

	protected bool NeedUpdateFlag;

	protected int CurrentRecoverMode;

	protected double NextRecoverTime;

	protected double ResetTime;

	protected double CurrentRequestNewPowerTime;

	protected int LastTickCountDown = -1;

	public void Phrase(int itemId, int power, double lastUpdateTime)
	{
		ItemId = itemId;
		ChangePower(power);
		int num = (GetPowerLimit() - power) * GetPowerIncreaseTimeSpan();
		FinishUpdateTime = lastUpdateTime + (double)num;
		NextRecoverTime = lastUpdateTime + (double)GetPowerIncreaseTimeSpan();
	}

	public void CheckPowerUpdate()
	{
		if (NeedUpdateFlag && GetIfCanRequestNewPower())
		{
			OnCheckPowerUpdate();
		}
	}

	protected virtual bool GetIfCanRequestNewPower()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (NextRecoverTime > 0.0 && serverTime >= NextRecoverTime && PowerController.Instance.GetIfCanRequestNewPower())
		{
			return serverTime - CurrentRequestNewPowerTime > 1.0;
		}
		return false;
	}

	protected void RequestNewPowerDataAndCacheRequestTime()
	{
		PowerController.Instance.SendUpdatePowerRequest(new int[1] { ItemId });
		CurrentRequestNewPowerTime = TimeUtil.Instance.GetServerTime();
	}

	protected void OnCheckPowerUpdate()
	{
		RequestNewPowerDataAndCacheRequestTime();
	}

	public virtual EPowerRecoveryMode GetPowerRecoveryMode()
	{
		if (!NeedUpdateFlag)
		{
			return EPowerRecoveryMode.Full;
		}
		return EPowerRecoveryMode.Update;
	}

	private void ChangePower(int power)
	{
		CurrentPower = power;
		NeedUpdateFlag = !CheckPowerIfMax();
		EventSystem.Instance.Emit(EEventName.OnPowerChanged);
		EventSystem.Instance.Emit(EEventName.OnPowerChangedWithId, ItemId);
	}

	public int GetCurrentPower()
	{
		return CurrentPower;
	}

	public bool CheckPowerIfMax()
	{
		return CurrentPower >= GetPowerLimit();
	}

	public double GetResetTime()
	{
		return ResetTime;
	}

	public bool GetNeedUpdateFlag()
	{
		return NeedUpdateFlag;
	}

	public virtual string GetPowerCurrencyShowTextId()
	{
		return "Text_ItemShow_Text";
	}

	public virtual bool IfNeedShowMax()
	{
		return false;
	}

	public virtual int GetPowerLimit()
	{
		return PowerConfig.Instance.GetPowerNaturalLimit();
	}

	public virtual int GetPowerIncreaseTimeSpan()
	{
		return PowerConfig.Instance.GetPowerIncreaseSpan();
	}

	public string GetNextTimerRecoverText()
	{
		double num = NextRecoverTime - TimeUtil.Instance.GetServerTime();
		num = ((num < 0.0) ? 0.0 : num);
		double num2 = num / TimeUtil.Instance.Minute;
		double num3 = num % TimeUtil.Instance.Minute;
		double num4 = Math.Truncate(num2);
		return string.Concat(str2: ((int)Math.Truncate(num3)).ToString().PadLeft(2, '0'), str0: ((int)num4).ToString().PadLeft(2, '0'), str1: ":");
	}

	public string GetFullRecoverText()
	{
		double num = FinishUpdateTime - TimeUtil.Instance.GetServerTime();
		num = ((num < 0.0) ? 0.0 : num);
		double d = num / TimeUtil.Instance.Hour;
		double d2 = num % TimeUtil.Instance.Hour / TimeUtil.Instance.Minute;
		double d3 = num % TimeUtil.Instance.Minute;
		d = Math.Truncate(d);
		d2 = Math.Truncate(d2);
		d3 = Math.Truncate(d3);
		return $"{((int)d).ToString().PadLeft(2, '0')}:{((int)d2).ToString().PadLeft(2, '0')}:{((int)d3).ToString().PadLeft(2, '0')}";
	}
}
