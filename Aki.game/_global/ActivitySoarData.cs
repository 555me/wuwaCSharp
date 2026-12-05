using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivitySoarData : ActivityBaseData
{
	private const int SOAR_RED_DOT_CACHE_KEY = 100;

	private int QuestId;

	protected override void PhraseEx(ActivityData data)
	{
		JinzhouFlyData jinzhouFlyData = data.JinzhouFlyData;
		if (jinzhouFlyData != null)
		{
			QuestId = jinzhouFlyData.QuestId;
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		return QuestNewModel.Instance.CheckQuestFinished(QuestId);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (GetExDataFinishShowState())
		{
			return false;
		}
		return IsFirstClick();
	}

	public bool IsFirstClick()
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, 100, 0, 0) == 0)
		{
			return true;
		}
		return false;
	}

	public void SaveFirstClick()
	{
		if (IsFirstClick())
		{
			ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public int GetQuestId()
	{
		return QuestId;
	}
}
