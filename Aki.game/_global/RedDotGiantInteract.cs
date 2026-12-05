using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Giant;

public class RedDotGiantInteract : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnGiantNodeInteractChange, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnGiantNodeInteractChange, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return GiantConfig.HasUnreadActivatedNode();
	}
}
