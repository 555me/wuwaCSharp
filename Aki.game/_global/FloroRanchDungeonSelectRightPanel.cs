using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchDungeonSelectRightPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TextTitle = 0;

		public const int LayoutDifficulty = 1;

		public const int TextTarget = 2;

		public const int TextFirstReward = 3;

		public const int TextAgainReward = 4;

		public const int TextEnvironment = 5;

		public const int ItemLockPanel = 6;

		public const int TextLock = 7;

		public const int ItemRacePanel = 8;

		public const int LayoutRace = 9;

		public const int ItemUnlockPanel = 10;

		public const int ItemAgainRewardPanel = 11;
	}

	private FloroRanchDungeonData DungeonData;

	private FloroRanchSubDungeonData SubDungeonData;

	private GenericLayout<FloroRanchDifficultyItem, FloroRanchSubDungeonData> DifficultyLayout;

	private GenericLayout<FloroRanchRaceItem, FloroRanchSelectRaceData> RaceLayout;

	public Action<int> OnSelectDifficultyCallBack;

	private readonly Func<FloroRanchRaceItem> CreateRaceItem = () => new FloroRanchRaceItem();

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DifficultyLayout = new GenericLayout<FloroRanchDifficultyItem, FloroRanchSubDungeonData>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateDifficultyItem);
		RaceLayout = new GenericLayout<FloroRanchRaceItem, FloroRanchSelectRaceData>((UUILayoutBase)(object)GetHorizontalLayout(9), CreateRaceItem);
		ITermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(5),
			ViewType = ETermExplanationViewType.Side,
			AttachDirection = ETermExplanationViewAttachDirection.Left,
			AttachItem = GetRootItem(),
			Style = ETermExplanationViewStyle.FloroRanch,
			ReportType = ETermExplanationReportType.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	public void RefreshDungeonInfo(FloroRanchDungeonData dungeonData, FloroRanchSubDungeonData subDungeonData = null)
	{
		DungeonData = dungeonData;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), dungeonData.GetDungeonName());
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(!dungeonData.IsUnLock);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(dungeonData.IsUnLock);
		}
		if (dungeonData.IsUnLock)
		{
			List<FloroRanchSubDungeonData> dataList = dungeonData.GetSubDungeonData();
			DifficultyLayout.DeselectCurrentGridProxy();
			DifficultyLayout.RefreshByData(dataList, () =>
			{
				FloroRanchSubDungeonData subDungeonData2 = subDungeonData ?? dataList[0];
				RefreshSubDungeonInfo(subDungeonData2);
			});
		}
		else
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(DungeonData.ConditionId);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), conditionGroupHintText);
		}
	}

	private void RefreshSubDungeonInfo(FloroRanchSubDungeonData subDungeonData)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		SubDungeonData = subDungeonData;
		OnSelectDifficultyCallBack?.Invoke(subDungeonData.Id);
		DifficultyLayout.SelectGridProxyByKey(subDungeonData.Id);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Farm_DungeonTarget", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			subDungeonData.GetMaxStage(),
			subDungeonData.GetStageDay()
		}));
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(subDungeonData.FirstReward.ToString(), true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(subDungeonData.AgainReward.ToString(), true);
		}
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(subDungeonData.AgainReward != 0);
		}
		Nullable floroRanchTagConfig = FloroRanchConfig.Instance.GetFloroRanchTagConfig(subDungeonData.TagId);
		if (floroRanchTagConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text3 = GetText(5);
			FloroRanchTag value = floroRanchTagConfig.Value;
			instance.SetLocalTextNew(text3, value.Name);
		}
		RefreshRaceList(SubDungeonData.SelectedRaceIds);
	}

	public void RefreshRaceList(IReadOnlyList<int> raceIdList)
	{
		List<FloroRanchSelectRaceData> list = new List<FloroRanchSelectRaceData>();
		foreach (int raceId in raceIdList)
		{
			list.Add(new FloroRanchSelectRaceData(raceId, SubDungeonData, EFloroRanchActivityDataType.Normal));
		}
		RaceLayout.RefreshByData(list);
	}

	protected override void OnBeforeDestroy()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(5));
	}

	private FloroRanchDifficultyItem CreateDifficultyItem()
	{
		FloroRanchDifficultyItem floroRanchDifficultyItem = new FloroRanchDifficultyItem();
		floroRanchDifficultyItem.SetToggleCallBack(RefreshSubDungeonInfo);
		return floroRanchDifficultyItem;
	}
}
