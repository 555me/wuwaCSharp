using CSharpScript.Game.Ui;

public class PowerConfirmBoxData : UiPopViewData
{
	public int PowerCount;

	public EPowerMenuType Type = EPowerMenuType.Supply;

	public bool UpdateCurrentNeedPower;

	public int AutoClosePowerCount = -1;

	public PowerConfirmBoxData(int powerCount, EPowerMenuType type = EPowerMenuType.Supply, bool updateCurrentNeedPower = false, int autoClosePowerCount = -1)
	{
		PowerCount = powerCount;
		Type = type;
		UpdateCurrentNeedPower = updateCurrentNeedPower;
		AutoClosePowerCount = autoClosePowerCount;
	}
}
