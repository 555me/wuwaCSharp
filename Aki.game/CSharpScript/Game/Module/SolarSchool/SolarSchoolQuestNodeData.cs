using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestNodeData
{
	private long ConditionHandleId;

	public int NodeId { get; }

	public int QuestId { get; }

	public bool Completed { get; private set; }

	public bool IsActionRunning { get; private set; }

	public bool IsPending => SolarSchoolGamePlayModel.Instance.QuestData.IsNodePending(NodeId);

	public int PreNodeId
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(NodeId);
			if (!questNode.HasValue)
			{
				return 0;
			}
			SolarSchoolQuestNode valueOrDefault = questNode.GetValueOrDefault();
			return valueOrDefault.PreNodeId;
		}
	}

	public ESolarSchoolTriggerTiming TriggerTiming
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(NodeId);
			if (!questNode.HasValue)
			{
				return ESolarSchoolTriggerTiming.Immediate;
			}
			SolarSchoolQuestNode valueOrDefault = questNode.GetValueOrDefault();
			return (ESolarSchoolTriggerTiming)valueOrDefault.TriggerTiming;
		}
	}

	public SolarSchoolQuestNodeData(int nodeId, int questId)
	{
		NodeId = nodeId;
		QuestId = questId;
	}

	public bool TryStartListening(Action onHit)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityConditionCenter.Instance.TryGetCondition(ConditionHandleId, out ActivityConditionBase _) || Completed || IsPending)
		{
			return false;
		}
		Nullable questNode = SolarSchoolConfig.Instance.GetQuestNode(NodeId);
		if (!questNode.HasValue)
		{
			return false;
		}
		SolarSchoolQuestNode value = questNode.Value;
		int unlockConditionGroupId = value.UnlockConditionGroupId;
		if (unlockConditionGroupId == 0 || ActivityConditionCenter.Instance.CheckGroup(unlockConditionGroupId))
		{
			onHit();
			return false;
		}
		long num = ActivityConditionCenter.Instance.RegisterGroup(unlockConditionGroupId, () =>
		{
			OnConditionReached(onHit);
		});
		if (num == 0L)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("nodeId", NodeId);
			buffer[1] = ("questId", QuestId);
			buffer[2] = ("unlockConditionGroupId", unlockConditionGroupId);
			instance.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] QuestNode 注册监听失败，请检查条件是否可监听及条件构建日志", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		ConditionHandleId = num;
		return true;
	}

	private void OnConditionReached(Action onHit)
	{
		ConditionHandleId = 0L;
		onHit();
	}

	public void StopListening()
	{
		if (ConditionHandleId != 0L)
		{
			ActivityConditionCenter.Instance.Unregister(ConditionHandleId);
			ConditionHandleId = 0L;
		}
	}

	public void MarkCompleted()
	{
		if (!Completed)
		{
			Completed = true;
			EventSystem.Instance.Emit(EEventName.SolarSchoolQuestNodeStateChanged, NodeId);
		}
	}

	public void SetActionRunning(bool running)
	{
		IsActionRunning = running;
	}

	public void ResetProgress()
	{
		StopListening();
		Completed = false;
		IsActionRunning = false;
	}

	public void RestoreCompleted(bool completed)
	{
		Completed = completed;
	}
}
