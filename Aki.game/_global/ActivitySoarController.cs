using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Controller(0)]
public class ActivitySoarController : ActivityControllerBase
{
	private int PendingAutoTrackQuestId;

	private static ActivitySoarController? _Instance;

	public static ActivitySoarController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_ActivitySoar";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySoarSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivitySoarData();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, OnQuestStateChange);
		PendingAutoTrackQuestId = 0;
	}

	public override void OnActivityFirstUnlock(ActivityBaseData data)
	{
		ActivitySoarData activitySoarData = data as ActivitySoarData;
		TryAutoTrackQuest(activitySoarData.GetQuestId());
	}

	private void OnQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (questId == PendingAutoTrackQuestId)
		{
			if ((int)state == 3 || (int)state == 4)
			{
				PendingAutoTrackQuestId = 0;
			}
			else if ((int)state == 2)
			{
				TryAutoTrackQuest(questId);
			}
		}
	}

	private void TryAutoTrackQuest(int questId)
	{
		QuestNewModel instance = QuestNewModel.Instance;
		if (instance.CheckQuestFinished(questId) || instance.IsTrackingQuest(questId))
		{
			PendingAutoTrackQuestId = 0;
			return;
		}
		if (instance.GetQuest(questId) == null)
		{
			PendingAutoTrackQuestId = questId;
			return;
		}
		PendingAutoTrackQuestId = 0;
		QuestNewController.Instance.RequestTrackQuest(questId, bTrack: true, ERequestTrackOperate.Auto);
	}

	public static ActivitySoarController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivitySoarController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivitySoarController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
