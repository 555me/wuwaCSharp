using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc.PreemptiveFrameQueue;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;

public class MapGamePlayRequestPreemptiveFrameQueue(int perFrameTaskLimit, int executeFrameInterval = 0) : SimplePreemptiveFrameQueue(perFrameTaskLimit, executeFrameInterval)
{
	private readonly Dictionary<int, InstLevelPlayStateReq> RequestMap = new Dictionary<int, InstLevelPlayStateReq>();

	public void TryAddMarkTask(MarkItem markItem, bool skipIfCached = false)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (markItem == null || markItem.HasRequestGamePlay || !markItem.IsRelativeLevelPlay || markItem.RelativeGamePlayId == 0)
		{
			return;
		}
		int? relativeInstanceDungeonId = markItem.RelativeInstanceDungeonId;
		if (!relativeInstanceDungeonId.HasValue)
		{
			return;
		}
		AddGamePlayTask(markItem.MarkId, markItem.RelativeGamePlayId, relativeInstanceDungeonId.Value, skipIfCached);
		IMarkConfig config = markItem.Config;
		for (int i = 0; i < config.AssociatedGameplayMarksLength; i++)
		{
			Nullable configMark = MapConfig.Instance.GetConfigMark(config.AssociatedGameplayMarks(i));
			if (configMark.HasValue)
			{
				int markId = markItem.MarkId;
				MapMark value = configMark.Value;
				int relativeId = value.RelativeId;
				value = configMark.Value;
				AddGamePlayTask(markId, relativeId, value.RelativeDungeonId, skipIfCached);
			}
		}
		markItem.HasRequestGamePlay = true;
	}

	private void AddGamePlayTask(int markId, int gamePlayId, int instId, bool skipIfCached)
	{
		if (!skipIfCached || !LevelPlayReportModel.Instance.HasLevelPlayState(instId, gamePlayId))
		{
			AddTask(new MapGamePlayRequestPreemptiveFrameTask
			{
				Priority = 0,
				Execute = () =>
				{
				},
				MarkId = markId,
				GamePlayId = gamePlayId,
				InstId = instId
			});
		}
	}

	protected override void OnTaskComplete(IPreemptiveFrameTask rawTask)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		IMapGamePlayRequestPreemptiveFrameTask mapGamePlayRequestPreemptiveFrameTask = rawTask as IMapGamePlayRequestPreemptiveFrameTask;
		base.OnTaskComplete(mapGamePlayRequestPreemptiveFrameTask);
		if (!RequestMap.TryGetValue(mapGamePlayRequestPreemptiveFrameTask.InstId, out InstLevelPlayStateReq value))
		{
			value = new InstLevelPlayStateReq();
			value.InstId = mapGamePlayRequestPreemptiveFrameTask.InstId;
			RequestMap[mapGamePlayRequestPreemptiveFrameTask.InstId] = value;
		}
		int gamePlayId = mapGamePlayRequestPreemptiveFrameTask.GamePlayId;
		if (!value.LevelPlayIds.Contains(gamePlayId))
		{
			value.LevelPlayIds.Add(gamePlayId);
		}
	}

	protected override void OnLateExecuteTasksFrame()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (RequestMap.Count > 0)
		{
			List<InstLevelPlayStateReq> requestList = new List<InstLevelPlayStateReq>(RequestMap.Values);
			UniTaskExtensions.Forget(LevelPlayReportController.Instance.RequestLevelPlayStateListAsync(requestList));
			RequestMap.Clear();
		}
	}
}
