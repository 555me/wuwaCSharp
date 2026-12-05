using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreAccumulatedScoreItem : UiPanelBase
{
	private class EChildType
	{
		public const int DetailScoreLayout = 0;

		public const int DetailScoreTemplateItem = 1;

		public const int TotalScoreLayout = 2;

		public const int TotalScoreTemplateItem = 3;

		public const int LimitScoreText = 4;

		public const int ArriveMaxScoreItem = 5;
	}

	public class ScoreItem : GridProxyAbstract<IAccumulatedScoreLineData>
	{
		private class EScoreItemComponent
		{
			public const int DescText = 0;

			public const int ScoreText = 1;
		}

		protected override void OnRegisterComponent()
		{
			int num = 2;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = (0, typeof(UUIText));
			num2++;
			span[num2] = (1, typeof(UUIText));
			ComponentRegisterInfos = list;
		}

		public override void Refresh(IAccumulatedScoreLineData data, bool isSelected, int gridIndex)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), data.DescTextId);
			GetText(1).SetText(data.ScoreText, true);
		}
	}

	private GenericLayout<ScoreItem, IAccumulatedScoreLineData>? DetailScoreLayout;

	private GenericLayout<ScoreItem, IAccumulatedScoreLineData>? TotalScoreLayout;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		DetailScoreLayout = new GenericLayout<ScoreItem, IAccumulatedScoreLineData>((UUILayoutBase)(object)GetVerticalLayout(0), CreateScoreItem);
		TotalScoreLayout = new GenericLayout<ScoreItem, IAccumulatedScoreLineData>((UUILayoutBase)(object)GetVerticalLayout(2), CreateScoreItem);
	}

	private ScoreItem CreateScoreItem()
	{
		return new ScoreItem();
	}

	public void Refresh(AccumulatedScoreData data)
	{
		List<IAccumulatedScoreLineData> detailScoreDataList = data.DetailScoreDataList;
		if (detailScoreDataList != null)
		{
			DetailScoreLayout?.RefreshByData(detailScoreDataList);
		}
		detailScoreDataList = data.TotalScoreDataList;
		if (detailScoreDataList != null)
		{
			TotalScoreLayout?.RefreshByData(detailScoreDataList);
		}
		int curScore = data.CurScore;
		int maxScore = data.MaxScore;
		bool flag = curScore >= maxScore;
		if (!flag)
		{
			UUIText? text = GetText(4);
			if (text != null)
			{
				text.SetText($"{curScore}/{maxScore}", true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "riskofrain_UIScore", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curScore, maxScore }));
		}
		GetItem(5).SetUIActive(flag);
	}
}
