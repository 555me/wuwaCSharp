using System;
using Aki.Config;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Track;

public static class TrackHelper
{
	public static void SetMarkItemTrack(MarkItem markItem, Action? finishCallback = null)
	{
		if (markItem is TaskMarkItem taskMarkItem)
		{
			HandleTaskMarkItemTracking(taskMarkItem, finishCallback);
		}
		else
		{
			HandleNormalMarkItemTracking(markItem, finishCallback);
		}
	}

	private static void HandleTaskMarkItemTracking(TaskMarkItem taskMarkItem, Action? finishCallback)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (taskMarkItem.NodeId != 0)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(taskMarkItem.InstanceDungeonId.GetValueOrDefault());
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.RelatedQuestId;
			}
			int num2 = num;
			int treeConfigId = taskMarkItem.TreeConfigId;
			QuestNewModel instance = QuestNewModel.Instance;
			if (!((num2 != 0) ? instance.IsTrackingQuest(num2) : instance.IsTrackingQuest(treeConfigId)))
			{
				QuestNewController.Instance.RequestTrackQuest((num2 != 0) ? num2 : taskMarkItem.TreeConfigId, bTrack: true, ERequestTrackOperate.Manual, ESetTrackReason.None, finishCallback);
			}
			else
			{
				finishCallback?.Invoke();
			}
		}
		else
		{
			HandleTaskMarkWithoutBehaviorId(taskMarkItem, finishCallback);
		}
	}

	private static void HandleTaskMarkWithoutBehaviorId(TaskMarkItem taskMarkItem, Action? finishCallback)
	{
		TrackMapMarkParams curTrackMark = MapModel.Instance.GetCurTrackMark();
		if (curTrackMark == null || curTrackMark.MarkId != taskMarkItem.MarkId)
		{
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = EMarkType.Quest,
				MarkId = taskMarkItem.MarkId,
				Track = true
			}, (ETrackMapMarkResultType result, bool track) =>
			{
				finishCallback?.Invoke();
			});
		}
		else
		{
			finishCallback?.Invoke();
		}
	}

	private static void HandleNormalMarkItemTracking(MarkItem markItem, Action? finishCallback)
	{
		if (!markItem.IsTracked)
		{
			MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
			{
				MarkType = markItem.MarkType,
				MarkId = markItem.MarkId,
				Track = true
			}, (ETrackMapMarkResultType result, bool track) =>
			{
				finishCallback?.Invoke();
			});
		}
		else
		{
			finishCallback?.Invoke();
		}
	}
}
