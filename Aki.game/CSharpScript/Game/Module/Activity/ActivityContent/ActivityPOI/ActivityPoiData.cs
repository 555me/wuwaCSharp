using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.ActivityPOI;

public class ActivityPoiData : ActivityBaseData
{
	public int RoleQuestId;

	private void HandleQuestStateChange(int questId, QuestState state, EQuestStatusUpdateReason _)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		OnQuestStateChange(questId, state);
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<int, QuestState, EQuestStatusUpdateReason>(EEventName.OnQuestStateChange, HandleQuestStateChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnQuestStateChange, (Delegate)new Action<int, QuestState, EQuestStatusUpdateReason>(HandleQuestStateChange));
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleGuideActivityById.GetConfig(Id, true);
		if (config.HasValue)
		{
			RoleGuideActivity value = config.Value;
			RoleQuestId = value.RoleQuestId;
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		return QuestNewModel.Instance.CheckQuestFinished(RoleQuestId);
	}

	public bool OnQuestStateChange(int questId, QuestState state)
	{
		if (questId != RoleQuestId)
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		return false;
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}
}
