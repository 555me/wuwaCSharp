using CSharpScript.Game.Common.Event;

public class BabelTowerDifficultyRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.BabelTowerDifficultyLevelClick, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.BabelTowerDifficultyRedDotUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.BabelTowerDifficultyLevelClick, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.BabelTowerDifficultyRedDotUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BabelTowerController.Instance.GetBabelTowerData()?.GetDifficultyNewLevelRedDot(uId) ?? false;
	}
}
