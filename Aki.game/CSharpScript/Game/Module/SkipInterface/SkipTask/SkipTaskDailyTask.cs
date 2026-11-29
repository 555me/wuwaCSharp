using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskDailyTask : global::SkipTask
{
	private const string DEFAULT_TASK_ID = "0";

	protected override void OnRun(params object?[] data)
	{
		string text = (string)data[0];
		if (!FunctionModel.Instance.IsOpen(10023005))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return;
		}
		long? num = null;
		DailyQuest dailyQuest = null;
		double? num2 = double.MaxValue;
		Dictionary<int, DailyQuest> allDailyQuest = DailyTaskModel.Instance.GetAllDailyQuest();
		if (allDailyQuest == null)
		{
			return;
		}
		if (text != "0")
		{
			int key = int.Parse(text);
			if (allDailyQuest.TryGetValue(key, out var value))
			{
				num = value.TreeId;
			}
		}
		else
		{
			foreach (DailyQuest value3 in allDailyQuest.Values)
			{
				long? treeId = value3.TreeId;
				BehaviorNodeBase currentActiveChildQuestNode = value3.GetCurrentActiveChildQuestNode();
				if (currentActiveChildQuestNode != null)
				{
					double? trackDistance = value3.GetTrackDistance(currentActiveChildQuestNode.NodeId);
					if (trackDistance < num2)
					{
						num2 = trackDistance;
						num = treeId;
						dailyQuest = value3;
					}
				}
			}
		}
		ITrackCustomBoard currentTrackCustomBoard = dailyQuest.GetCurrentTrackCustomBoard();
		if (QuestUtil.Instance.HandleTrackCustomBoard(currentTrackCustomBoard))
		{
			return;
		}
		Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>> allDynamicMarks = MapModel.Instance.GetAllDynamicMarks();
		if (allDynamicMarks == null || !allDynamicMarks.TryGetValue(EMarkType.Quest, out var value2))
		{
			return;
		}
		QuestMarkCreateInfo questMarkCreateInfo = null;
		foreach (DynamicMarkCreateInfo value4 in value2.Values)
		{
			if (value4 is QuestMarkCreateInfo { TreeId: var treeId2 } questMarkCreateInfo2 && treeId2 == num)
			{
				questMarkCreateInfo = questMarkCreateInfo2;
				break;
			}
		}
		if (questMarkCreateInfo != null)
		{
			WorldMapViewOpenParams data2 = new WorldMapViewOpenParams
			{
				MarkId = questMarkCreateInfo.MarkId,
				MarkType = EMarkType.Quest,
				OpenFogId = 0
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data2);
			Finish();
		}
	}
}
