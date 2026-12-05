using CSharpScript.Game.Common.Event;

public class LordGymActivityData : ActivityBaseData
{
	private const int LORD_GYM_RED_DOT_CACHE_KEY = 100;

	public void RefreshActivityRedDotState()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void ReadRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool CheckRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 100, 0, 0) == 0;
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckRedDot();
	}
}
