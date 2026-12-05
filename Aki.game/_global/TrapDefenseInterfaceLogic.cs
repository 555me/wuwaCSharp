using CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseInterfaceLogic : ITrapDefenseMachineSelectInterface
{
	protected TrapDefenseMainViewProxy ViewProxy;

	public TrapDefenseInterfaceLogic(TrapDefenseMainViewProxy viewProxy)
	{
		ViewProxy = viewProxy;
	}

	public void SelectMachine(TrapDefenseBuildingDevelopItemData? data)
	{
		bool flag = data?.IsBuilding ?? false;
		ViewProxy.MobileSkillPanel?.SetIsInBuild(flag);
		ViewProxy.DesktopSkillPanel?.RefreshButtonByIsInBuild(flag);
		ViewProxy.BuildTipsPanel.SetIsInSelectBuild(flag);
		ViewProxy.BuildTipsPanel.ResetCannotMode();
		ViewProxy.MachineTipsPanel.SetMachineItem(data);
		TrapDefensePsFeedbackManager.TryRefreshFeedback();
	}

	public void SliderPointerDown()
	{
		ViewProxy.MobileSkillPanel?.HideBattleChildViewPanel();
	}

	public void SliderValueChange(TrapDefenseBuildingDevelopItemData? data)
	{
		ViewProxy.MachineTipsPanel.SetMachineItem(data);
	}

	public void SliderDragEnd()
	{
		ViewProxy.MobileSkillPanel?.ShowBattleChildViewPanel();
	}
}
