using CSharpScript.Game.Common.Event;

public class VisionIdentifyRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.PhantomLevelUpWithId, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.OnVisionIdentifyWithId, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.RefreshVisionIdentifyRedPoint, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.PhantomLevelUpWithId, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.OnVisionIdentifyWithId, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.RefreshVisionIdentifyRedPoint, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PhantomBattleModel.Instance.CheckVisionIdentifyRedDot(uId);
	}
}
