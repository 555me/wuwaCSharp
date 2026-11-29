using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.UiNavigation;

public class WorldMapShowOnlyComponent : HotKeyComponent
{
	public WorldMapShowOnlyComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnRefreshSelfHotKeyState(UiNavigationViewHandle viewHandle)
	{
		if (ActivityMowingRiskController.Instance.CheckInInstanceDungeon())
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else if (InstanceDungeonEntranceController.Instance.CheckInstanceShieldView(EUiViewName.WorldMapView))
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: false);
		}
		else
		{
			SetVisibleMode(HotKeyViewDefine.ELogicMode.ListenerActive, isActive: true);
		}
	}

	protected override bool OnIsOccupancyFightInput()
	{
		return false;
	}
}
