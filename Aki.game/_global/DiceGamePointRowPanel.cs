using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal sealed class DiceGamePointRowPanel : GridProxyAbstract<DiceGamePointRowData>
{
	private enum EComponents
	{
		PointLayout,
		PointTemplate,
		ScoreText
	}

	private GenericLayout<DiceGamePointIconPanel, int>? Points;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		Func<DiceGamePointIconPanel> gridProxyCreateFunction = CreatePointPanel;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Points = new GenericLayout<DiceGamePointIconPanel, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public override void Refresh(DiceGamePointRowData data, bool isSelected, int gridIndex)
	{
		Points?.RefreshByData(data.Points);
		if (data.ShowType == EDiceGamePointScoreShowType.Text)
		{
			if (string.IsNullOrEmpty(data.ScoreTextKey))
			{
				ShowPendingScore();
				return;
			}
			UUIText? text = GetText(2);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), data.ScoreTextKey);
		}
		else if (!data.Score.HasValue)
		{
			ShowPendingScore();
		}
		else
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Level_Text_New", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Score.Value));
		}
	}

	private void ShowPendingScore()
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "FateDice_Collect_RuleConfigPending");
	}

	public override void Clear()
	{
		Points?.RefreshByData(Array.Empty<int>());
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public override object GetKey(DiceGamePointRowData data, int gridIndex)
	{
		return data.Id;
	}

	protected override void OnBeforeDestroy()
	{
		Points = null;
	}

	private DiceGamePointIconPanel CreatePointPanel()
	{
		return new DiceGamePointIconPanel();
	}
}
