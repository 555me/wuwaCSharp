using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

public class RedDotRhythmShipTaskTab : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RhythmShipTask;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnRhythmShipTaskTabRefresh, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnRhythmShipTaskTabRefresh, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return RhythmShipModel.Instance.GetCanTaskTabGetReward(uId, 0);
	}
}
