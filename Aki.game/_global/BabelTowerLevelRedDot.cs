using CSharpScript.Game.Common.Event;

public class BabelTowerLevelRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.BabelTowerLevelClick, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.BabelTowerLevelRedDotUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.BabelTowerLevelClick, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.BabelTowerLevelRedDotUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return BabelTowerController.Instance.GetBabelTowerData()?.GetNewLevelRedDot(uId) ?? false;
	}
}
