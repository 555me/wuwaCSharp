using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameRuleCollectView : UiTabViewBase
{
	private enum EComponents
	{
		RuleScroll,
		RuleTemplate,
		DescriptionText,
		GroupLayout
	}

	private GenericLayout<DiceGamePointGroupPanel, DiceGamePointGroupData>? Groups;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(3);
		Func<DiceGamePointGroupPanel> gridProxyCreateFunction = CreateGroupPanel;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Groups = new GenericLayout<DiceGamePointGroupPanel, DiceGamePointGroupData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: true);
	}

	protected override void OnAfterShow()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ((ExtraParams is int num) ? num : 0);
		IReadOnlyList<DiceGamePointGroupData> readOnlyList = BuildCollectGroups(activityId);
		Groups?.RefreshByData(readOnlyList);
		UiViewSequence?.PlaySequence("Start");
		bool flag = readOnlyList.Count > 0;
		((ULGUIBehaviour)GetScrollViewWithScrollbar(0)).RootUIComp.Get().SetUIActive(true);
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
		if (!flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "FateDice_Collect_RuleConfigPending");
		}
	}

	protected override void OnBeforeDestroy()
	{
		Groups = null;
	}

	private DiceGamePointGroupPanel CreateGroupPanel()
	{
		return new DiceGamePointGroupPanel();
	}

	private IReadOnlyList<DiceGamePointGroupData> BuildCollectGroups(int activityId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGamePointGroupData> list = new List<DiceGamePointGroupData>();
		if (activityId <= 0)
		{
			return list;
		}
		DiceGamePointConfig instance = DiceGamePointConfig.Instance;
		IReadOnlyList<DiceGamePointGroupName> pointGroups = instance.GetPointGroups();
		if (pointGroups == null)
		{
			return list;
		}
		IReadOnlyList<DiceGameScoreList> scoreConfigs = instance.GetScoreConfigs();
		if (scoreConfigs == null)
		{
			return list;
		}
		foreach (DiceGamePointGroupName item in NoLinq.OrderBy<DiceGamePointGroupName, int>((IEnumerable<DiceGamePointGroupName>)pointGroups, (Func<DiceGamePointGroupName, int>)((DiceGamePointGroupName config) => config.Id)))
		{
			DiceGamePointGroupName current = item;
			IReadOnlyList<DiceGamePointScore> pointScores = instance.GetPointScores(current.Id);
			if (pointScores == null)
			{
				continue;
			}
			List<DiceGamePointRowData> list2 = new List<DiceGamePointRowData>();
			foreach (DiceGamePointScore item2 in NoLinq.OrderBy<DiceGamePointScore, int>((IEnumerable<DiceGamePointScore>)pointScores, (Func<DiceGamePointScore, int>)((DiceGamePointScore config) => config.Id)))
			{
				DiceGamePointScore current2 = item2;
				int[] pointsArray = current2.GetPointsArray();
				if (pointsArray != null && pointsArray.Length != 0 && pointsArray.Length <= 6 && !NoLinq.Any<int>((IEnumerable<int>)pointsArray, (Func<int, bool>)((int point) => point < 1 || point > 6)))
				{
					int? score = null;
					if (current2.ShowType == 1)
					{
						score = FindScore(scoreConfigs, activityId, pointsArray);
					}
					else if (current2.ShowType != 2)
					{
						continue;
					}
					list2.Add(new DiceGamePointRowData(current2.Id, pointsArray, (EDiceGamePointScoreShowType)current2.ShowType, score, current2.PointName ?? string.Empty));
				}
			}
			if (list2.Count > 0)
			{
				list.Add(new DiceGamePointGroupData(current.Id, current.Name ?? string.Empty, current.Desc ?? string.Empty, list2));
			}
		}
		return list;
	}

	private int? FindScore(IReadOnlyList<DiceGameScoreList> configs, int activityId, IReadOnlyList<int> points)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[6];
		foreach (int point in points)
		{
			array[point - 1]++;
		}
		int? result = null;
		foreach (DiceGameScoreList config in configs)
		{
			DiceGameScoreList current2 = config;
			if (!NoLinq.Contains<int>(current2.GetActivityIdListArray(), activityId) || current2.PointListLength != points.Count)
			{
				continue;
			}
			int[] array2 = (int[])array.Clone();
			bool flag = true;
			for (int i = 0; i < current2.PointListLength; i++)
			{
				int num = current2.PointList(i);
				if (num < 1 || num > 6)
				{
					flag = false;
					break;
				}
				array2[num - 1]--;
				if (array2[num - 1] < 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				if (result.HasValue && result.Value != current2.Score)
				{
					return null;
				}
				result = current2.Score;
			}
		}
		return result;
	}
}
