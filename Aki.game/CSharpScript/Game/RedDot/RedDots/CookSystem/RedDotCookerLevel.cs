using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Cook;

namespace CSharpScript.Game.RedDot.RedDots.CookSystem;

public class RedDotCookerLevel : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.UpdateCookerInfo, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.GetCookData, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.CookSuccess, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.MachiningSuccess, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.UpgradeCookerLevel, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.UpdateCookerInfo, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.GetCookData, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.CookSuccess, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.MachiningSuccess, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.UpgradeCookerLevel, (Action)EventCheck);
	}

	protected override bool OnCheck(int id = 0)
	{
		return CookController.Instance.CheckCanGetCookerLevel();
	}
}
