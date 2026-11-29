using CSharpScript.Game.Common.Event;

public class RedDotDangoFormation : RedDotBase
{
	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshAbyssDangoRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshAbyssDangoRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return DangoAbyssModel.Instance.GetDangoFormationNewRedDot();
	}
}
