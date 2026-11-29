using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Manufacture.Compose;

namespace CSharpScript.Game.RedDot.RedDots.ComposeSystem;

public class RedDotComposeLevel : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.UpdateComposeInfo, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.GetComposeData, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.ComposeSuccess, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.UpgradeComposeLevel, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.UpdateComposeInfo, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.GetComposeData, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.ComposeSuccess, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.UpgradeComposeLevel, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return ComposeController.Instance.CheckCanGetComposeLevel();
	}
}
