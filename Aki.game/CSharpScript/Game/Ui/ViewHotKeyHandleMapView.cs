namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleMapView : ViewHotKeyHandle
{
	public ViewHotKeyHandleMapView(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	protected override bool SpecialConditionCheck()
	{
		if (BabelTowerModel.Instance.CheckInBattleBabelTower())
		{
			return false;
		}
		if (DangoAbyssModel.Instance.CheckInAbyss())
		{
			return false;
		}
		if (HonamiStoryUtil.CheckInHonamiStoryMainDungeon())
		{
			return false;
		}
		return true;
	}
}
