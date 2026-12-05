using CSharpScript.Game.Common.Event;

public class CumulativeShopTaskTabRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.CumulativeShopTaskRefresh, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.CumulativeShopTaskRefresh, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return CumulativeShopController.Instance.GetCumulativeShopData()?.GetTaskTabRedDot(uId) ?? false;
	}
}
