using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine;

public static class QuestMultiLineUtils
{
	public static float ClampValue(float value, float min, float max)
	{
		return Math.Max(min, Math.Min(max, value));
	}

	public static string GetComponentIconTexture(QuestMultiLineComponentData component)
	{
		return GetIconForGender(component.ComponentIcon);
	}

	public static bool IsMultiPersonAvatar(QuestMultiLineComponentData component)
	{
		return component.ComponentIcon.Length == 0;
	}

	public static bool IsComponentClickable(QuestMultiLineComponentData component)
	{
		if (component.Type != 1)
		{
			return component.Type == 3;
		}
		return true;
	}

	public static string GetMultiPersonAvatarTexture(QuestMultiLineComponentData component)
	{
		return GetIconForGender(component.MultiPersonAvatar);
	}

	public static string GetIconForGender(string[] icons)
	{
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		if (icons.Length < 2 || playerGender == EPlayerGender.None)
		{
			return icons[0];
		}
		return icons[(int)playerGender];
	}

	public static List<QuestMultiLineComponentData> GetBranchPageComponents(QuestMultiLineBranchPageData? branchPageData)
	{
		if (branchPageData == null)
		{
			return new List<QuestMultiLineComponentData>();
		}
		List<QuestMultiLineBranchData> branchData = branchPageData.BranchData;
		if (branchData == null)
		{
			return new List<QuestMultiLineComponentData>();
		}
		List<QuestMultiLineComponentData> list = new List<QuestMultiLineComponentData>();
		foreach (QuestMultiLineBranchData item in branchData)
		{
			foreach (QuestMultiLineComponentData component in item.Components)
			{
				list.Add(component);
			}
		}
		return list;
	}

	public static Dictionary<int, bool> GetBranchPageFightAreas(QuestMultiLineBranchPageData? branchPageData)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (branchPageData == null)
		{
			return dictionary;
		}
		List<QuestMultiLineBranchData> branchData = branchPageData.BranchData;
		if (branchData == null)
		{
			return dictionary;
		}
		foreach (QuestMultiLineBranchData item in branchData)
		{
			int[] fightingAreas = item.FightingAreas;
			foreach (int key in fightingAreas)
			{
				dictionary[key] = true;
			}
		}
		return dictionary;
	}

	public static bool IsBranchSelectTimePoint(QuestMultiLineTimePointData timePoint)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!timePoint.IsBranchTimePoint)
		{
			return false;
		}
		Nullable branchPageConfigById = QuestMultiLineConfig.GetBranchPageConfigById(timePoint.BranchPage);
		if (!branchPageConfigById.HasValue)
		{
			return false;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		QuestBranchPageConfig value = branchPageConfigById.Value;
		IntVector2D[] array = value.QuestNodes();
		for (int i = 0; i < array.Length; i++)
		{
			IntVector2D val = array[i];
			Quest quest = instance.GetQuest(val.X);
			if (quest != null)
			{
				BehaviorNodeBase behaviorNodeBase = quest.Tree?.GetNode(val.Y);
				if (behaviorNodeBase != null && behaviorNodeBase.IsProcessing)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsComponentFinish(QuestMultiLineComponentData componentData)
	{
		int[] branchFinishQuestNode = componentData.BranchFinishQuestNode;
		if (branchFinishQuestNode.Length == 0)
		{
			return true;
		}
		int questId = branchFinishQuestNode[0];
		int nodeId = branchFinishQuestNode[1];
		Quest quest = QuestNewModel.Instance.GetQuest(questId);
		if (quest == null)
		{
			return false;
		}
		return (quest.Tree?.GetNode(nodeId))?.IsSuccess ?? false;
	}

	public static List<QuestMultiLineTimePointData> GetUnlockTimePointData(List<QuestMultiLineTimePointData> timePoints)
	{
		List<QuestMultiLineTimePointData> list = new List<QuestMultiLineTimePointData>();
		foreach (QuestMultiLineTimePointData timePoint in timePoints)
		{
			list.Add(timePoint);
			if (!timePoint.IsUnLock)
			{
				return list;
			}
		}
		return list;
	}

	public static QuestMultiLineTimePointData? GetNextTimePoint(QuestMultiLineTimePointData timePoint)
	{
		List<QuestMultiLineTimePointData> questTimePoints = QuestMultiLineModel.Instance.GetQuestTimePoints();
		int num = questTimePoints.IndexOf(timePoint);
		if (num >= 0 && num < questTimePoints.Count - 1)
		{
			return questTimePoints[num + 1];
		}
		return null;
	}

	public static TArray<FVector2D> PointArrayToVectorArray(IReadOnlyList<Vector> points)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		TArray<FVector2D> val = new TArray<FVector2D>();
		foreach (Vector point in points)
		{
			val.Add(new FVector2D((float)point.X, (float)point.Y));
		}
		return val;
	}

	public static string GetPointSpritePath(QuestMultiLineTimePointData data)
	{
		if (!data.IsUnLock)
		{
			return "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TImeBtnPointLock.SP_TImeBtnPointLock";
		}
		if (IsBranchSelectTimePoint(data))
		{
			return "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointSubNor.SP_TimeBtnPointSubNor";
		}
		return "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TImeBtnPointNor.SP_TImeBtnPointNor";
	}

	public static ITimePointSpritePaths GetPointSpritePaths(QuestMultiLineTimePointData data)
	{
		if (!data.IsUnLock)
		{
			return new TimePointSpritePaths
			{
				Idle = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TImeBtnPointLock.SP_TImeBtnPointLock",
				Hover = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TImeBtnPointLock.SP_TImeBtnPointLock",
				Pressed = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TImeBtnPointLock.SP_TImeBtnPointLock",
				Selected = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TImeBtnPointLock.SP_TImeBtnPointLock"
			};
		}
		if (data.IsBranchNode)
		{
			return new TimePointSpritePaths
			{
				Idle = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointSubNor.SP_TimeBtnPointSubNor",
				Hover = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointSubHold.SP_TimeBtnPointSubHold",
				Pressed = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointSubPress.SP_TimeBtnPointSubPress",
				Selected = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointSubSele.SP_TimeBtnPointSubSele"
			};
		}
		return new TimePointSpritePaths
		{
			Idle = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TImeBtnPointNor.SP_TImeBtnPointNor",
			Hover = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointHold.SP_TimeBtnPointHold",
			Pressed = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointPress.SP_TimeBtnPointPress",
			Selected = "/Game/Aki/UI/UIResources/UiMissionMap/Atlas/SP_TimeBtnPointSele.SP_TimeBtnPointSele"
		};
	}
}
