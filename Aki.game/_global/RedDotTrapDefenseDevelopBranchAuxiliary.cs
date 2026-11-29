using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TrapDefense;

public class RedDotTrapDefenseDevelopBranchAuxiliary : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.TrapDefenseDevelopBranchAll;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseOnBranchUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseOnBranchUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TrapDefenseModel.Instance.ViewModelBuildingDevelop.CheckAuxiliaryRedDot();
	}
}
