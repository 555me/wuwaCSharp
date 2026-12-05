using System;
using CSharpScript.Game.Common.Event;

public class BabelTowerQuestRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.BabelTowerRefreshQuestState, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.BabelTowerRefreshQuestState, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BabelTowerController.Instance.GetBabelTowerData()?.GetQuestAnyRedDot() ?? false;
	}
}
