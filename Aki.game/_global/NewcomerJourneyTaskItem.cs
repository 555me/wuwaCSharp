using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewcomerJourneyTaskItem : GridProxyAbstract<NewcomerJourneyTaskData>
{
	private class EComponents
	{
		public const int Button = 0;

		public const int RedDotItem = 1;

		public const int TaskNameText = 2;

		public const int GoBtn = 3;

		public const int GetBtn = 4;

		public const int FinishItem = 5;

		public const int RewardLayout = 6;

		public const int RewardItem = 7;

		public const int TaskBg = 8;

		public const int SpecialTag = 9;

		public const int TagText = 10;
	}

	private const string NEWCOMER_JOURNEY_TASK_BG = "T_TaskBg";

	private const string NEWCOMER_JOURNEY_TASK_BG_B = "T_TaskBgB";

	private NewcomerJourneyTaskData? Data;

	private ActivityNewcomerJourneyData? ActivityData;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private readonly Dictionary<int, string> NoQuestDescMap = new Dictionary<int, string>
	{
		{ 1, "NewPlayer_Adventure_009" },
		{ 9, "NewPlayer_Adventure_010" },
		{ 3, "NewPlayer_Adventure_011" }
	};

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickGoButton));
		num++;
		span2[num] = (4, new Action(OnClickGetButton));
		BtnBindInfo = list2;
	}

	private void OnClickGoButton()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		if (Data != null && (int)Data.TaskData.Status == 0)
		{
			HandleJump();
		}
	}

	private void OnClickGetButton()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		if (Data == null || ActivityData == null || (int)Data.TaskData.Status != 1)
		{
			return;
		}
		List<NewcomerJourneyTaskData> chapterTaskList = ActivityData.GetChapterTaskList(Data.ChapterId);
		List<int> list = new List<int>();
		foreach (NewcomerJourneyTaskData item in chapterTaskList)
		{
			if ((int)item.TaskData.Status == 1)
			{
				list.Add(item.TaskData.Id);
			}
		}
		if (list.Count > 0)
		{
			ActivityNewcomerJourneyController.Instance.GetTaskReward(ActivityData.Id, list);
		}
	}

	public void SetActivityData(ActivityNewcomerJourneyData data)
	{
		ActivityData = data;
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(6), InitGridItem);
	}

	private ActivitySmallItemGrid InitGridItem()
	{
		return new ActivitySmallItemGrid();
	}

	public override void Refresh(NewcomerJourneyTaskData data, bool isSelected, int gridIndex)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		AdventureTaskV2 value = Data.Config.Value;
		ConditionTaskState status = Data.TaskData.Status;
		bool uIActive = (int)status == 0;
		bool uIActive2 = (int)status == 1;
		bool flag = (int)status == 2;
		ConditionTask taskData = Data.TaskData;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.TaskText, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			(taskData != null) ? new int?(taskData.Current) : ((int?)null),
			(taskData != null) ? new int?(taskData.Target) : ((int?)null)
		}));
		RefreshReward(value.DropId, flag);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(uIActive2);
		GetItem(5).SetUIActive(flag);
		GetItem(9).SetUIActive(value.TaskType == 2);
		string taskBgTexturePathByType = GetTaskBgTexturePathByType(value.TaskType);
		RefreshTaskBgTexture(taskBgTexturePathByType);
	}

	private void RefreshReward(int dropId, bool hasClaimed)
	{
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem item2 in dropPackagePreviewItemList)
		{
			ItemGridData item = new ItemGridData
			{
				Item = item2,
				HasClaimed = hasClaimed
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
	}

	private void HandleJump()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		NewcomerJourneyTaskData? data = Data;
		if (data == null || !data.Config.HasValue)
		{
			return;
		}
		AdventureTaskV2 value = Data.Config.Value;
		if (value.JumpToLength <= 0)
		{
			return;
		}
		int? num = null;
		string text = null;
		value = Data.Config.Value;
		int jumpToLength = value.JumpToLength;
		for (int i = 0; i < jumpToLength; i++)
		{
			value = Data.Config.Value;
			Nullable val = value.JumpTo(i);
			if (val.HasValue)
			{
				DicIntString value2 = val.Value;
				num = value2.Key;
				value2 = val.Value;
				text = value2.Value;
			}
		}
		if (!num.HasValue || string.IsNullOrEmpty(text))
		{
			return;
		}
		switch (num.Value)
		{
		case 1:
			UiManager.Instance.OpenView(EUiViewName.QuestView, int.Parse(text));
			break;
		case 2:
			JumpToMapByMarkId(int.Parse(text));
			break;
		case 3:
			if (text == EUiViewName.RoleRootView)
			{
				RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal);
			}
			else
			{
				UiManager.Instance.OpenView((EUiViewName)text);
			}
			break;
		case 4:
		{
			EUiTabViewName value3 = new EUiTabViewName(text);
			RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, 0, new List<int>(), value3);
			break;
		}
		case 5:
		{
			CalabashRootViewData param = new CalabashRootViewData
			{
				TabViewName = new EUiTabViewName(text),
				Param = null
			};
			UiManager.Instance.OpenView(EUiViewName.CalabashRootView, param);
			break;
		}
		case 9:
			ProcessChallengeTabOpen(int.Parse(text));
			break;
		case 10:
			JumpToExploreAreaDetailView(int.Parse(text));
			break;
		case 11:
			JumpToMissionByType(int.Parse(text));
			break;
		case 12:
			JumpToNearestLockedTeleport((EMarkType)int.Parse(text));
			break;
		case 13:
			SkipTaskManager.RunByConfigId(int.Parse(text));
			break;
		case 6:
		case 7:
		case 8:
			break;
		}
	}

	private void JumpToExploreAreaDetailView(int exploreType)
	{
		int worldMapLevelOneAreaId = MapUtil.GetWorldMapLevelOneAreaId();
		ExploreAreaData exploreAreaData = ExploreProgressModel.Instance.GetExploreAreaData(worldMapLevelOneAreaId);
		if (exploreAreaData == null)
		{
			WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: false);
			return;
		}
		int num = exploreType;
		ExploreAreaItemData exploreAreaItemData = exploreAreaData.GetExploreAreaItemData((EExploreType)exploreType);
		if (exploreAreaItemData == null || !exploreAreaItemData.IsUnlocked() || exploreAreaItemData.IsCompleted())
		{
			num = 1;
		}
		SkipTaskManager.Run(ESkipName.SkipToExploreAreaDetailView, worldMapLevelOneAreaId, num);
	}

	private void JumpToMissionByType(int questType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (QuestType item in QuestNewConfig.Instance.GetQuesTypesByMainType(questType))
		{
			QuestType current = item;
			List<Quest> questsByType = QuestNewModel.Instance.GetQuestsByType(current.Id);
			if (questsByType.Count > 0)
			{
				questsByType.Sort(QuestNewModel.Instance.SortQuestInView);
				UiManager.Instance.OpenView(EUiViewName.QuestView, questsByType[0].Id);
				return;
			}
		}
		if (NoQuestDescMap.ContainsKey(questType))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId(NoQuestDescMap[questType]);
		}
	}

	private void JumpToMapByMarkId(int markId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = MapConfig.Instance?.GetConfigMark(markId);
		if (val.HasValue)
		{
			WorldMapViewOpenParams worldMapViewOpenParams = new WorldMapViewOpenParams();
			MapMark value = val.Value;
			worldMapViewOpenParams.MarkType = (EMarkType)value.ObjectType;
			value = val.Value;
			worldMapViewOpenParams.MarkId = value.MarkId;
			worldMapViewOpenParams.OpenFogId = 0;
			WorldMapViewOpenParams data = worldMapViewOpenParams;
			WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: false, data);
		}
	}

	private void JumpToNearestLockedTeleport(EMarkType markType)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (markType != EMarkType.BigTeleport && markType != EMarkType.SmallTeleport)
		{
			return;
		}
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			return;
		}
		Dictionary<int, MapMark> configMarkMap = MapConfig.Instance.GetConfigMarkMap();
		double num = double.MaxValue;
		int num2 = -1;
		foreach (MapMark value in configMarkMap.Values)
		{
			MapMark current = value;
			if (current.ObjectType == (int)markType && MapModel.Instance.IsTeleportLocked(current.MarkId))
			{
				Vector val = Vector.Create();
				MapUtil.GetConfigPosition(current.EntityConfigId, val, current.RelativeDungeonId);
				double num3 = Vector.DistSquared(playerLocation, val);
				if (num > num3)
				{
					num = num3;
					num2 = current.MarkId;
				}
			}
		}
		if (num2 != -1)
		{
			JumpToMapByMarkId(num2);
		}
	}

	private void ProcessChallengeTabOpen(int jumpParam)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!AdventureGuideModel.Instance.CheckTargetDungeonTypeCanShow((EDungeonType)jumpParam))
		{
			Nullable secondaryGuideDataConf = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf(jumpParam);
			int num;
			if (!secondaryGuideDataConf.HasValue)
			{
				num = 0;
			}
			else
			{
				SecondaryGuideData valueOrDefault = secondaryGuideDataConf.GetValueOrDefault();
				num = valueOrDefault.ConditionGroupId;
			}
			int num2 = num;
			if (num2 > 0)
			{
				Nullable config = ConfigConditionGroupById.GetConfig(num2, true);
				object obj;
				if (!config.HasValue)
				{
					obj = null;
				}
				else
				{
					ConditionGroup valueOrDefault2 = config.GetValueOrDefault();
					obj = valueOrDefault2.HintText;
				}
				string text = (string)obj;
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? "";
					GenericPromptController.Instance.ShowPromptByCode("UnlockCondition", text2);
				}
				else
				{
					GenericPromptController.Instance.ShowPromptByCode("NotOpen");
				}
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("NotOpen");
			}
		}
		else
		{
			AdventureGuideViewOpenData openData = AdventureGuideController.Instance.CreateChallengeGuideViewOpenData(jumpParam);
			AdventureGuideController.Instance.OpenGuideViewWithOpenData(openData);
		}
	}

	private string GetTaskBgTexturePathByType(int type)
	{
		string resourceId = ((type == 2) ? "T_TaskBgB" : "T_TaskBg");
		return UiResourceConfig.Instance.GetResourcePath(resourceId) ?? "";
	}

	private void RefreshTaskBgTexture(string path)
	{
		UUITexture texture = GetTexture(8);
		if (texture != null)
		{
			SetTextureByPath(path, texture);
		}
	}
}
