using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.CiacconaGal;

public class RedDotCiacconaSubEndingReward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnCiacconaChapterDataUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnCiacconaChapterDataUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return CiacconaGalModel.Instance.HasAnySubEndingReward();
	}
}
