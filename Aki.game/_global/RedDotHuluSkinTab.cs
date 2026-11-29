using System;
using CSharpScript.Game.Common.Event;

public class RedDotHuluSkinTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.HuluSkinRedDotRefresh, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.HuluSkinRedDotRefresh, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return CalabashSkinModel.Instance.CheckCalabashSkinHasRedDot();
	}
}
