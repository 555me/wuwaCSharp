public class OverPowerData : PowerData
{
	protected override bool GetIfCanRequestNewPower()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		PowerData powerDataById = PowerModel.Instance.GetPowerDataById(5);
		if (NextRecoverTime > 0.0 && serverTime >= NextRecoverTime && PowerController.Instance.GetIfCanRequestNewPower() && serverTime - CurrentRequestNewPowerTime > 1.0 && FunctionModel.Instance.IsOpen(10066))
		{
			return powerDataById.CheckPowerIfMax();
		}
		return false;
	}

	public override EPowerRecoveryMode GetPowerRecoveryMode()
	{
		if (CheckPowerIfMax())
		{
			return EPowerRecoveryMode.Full;
		}
		if (!PowerModel.Instance.GetPowerDataById(5).CheckPowerIfMax())
		{
			return EPowerRecoveryMode.Stop;
		}
		return EPowerRecoveryMode.Update;
	}

	public override string GetPowerCurrencyShowTextId()
	{
		return "PowerNumTips";
	}

	public override int GetPowerLimit()
	{
		return PowerConfig.Instance.GetOverPowerLimit();
	}

	public override int GetPowerIncreaseTimeSpan()
	{
		return PowerConfig.Instance.GetOverPowerRecoverTimeSpan();
	}

	public override bool IfNeedShowMax()
	{
		return true;
	}
}
