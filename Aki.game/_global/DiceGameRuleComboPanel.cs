using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal sealed class DiceGameRuleComboPanel : SyncGridProxyAbstract<DiceGameRuleDisplay>
{
	private enum EComponents
	{
		ScoreText,
		DiceLayout,
		DiceTemplate,
		UnavailableRoot,
		BackgroundSprite,
		LeftText
	}

	private GenericLayout<DiceGameFaceItem, int>? Dice;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		Func<DiceGameFaceItem> gridProxyCreateFunction = () => new DiceGameFaceItem();
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		Dice = new GenericLayout<DiceGameFaceItem, int>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public override void Refresh(DiceGameRuleDisplay data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		bool flag = data.ShowType == EDiceGameRuleShowType.PointIconsAndScore;
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		UUIText text = GetText(5);
		UUIText text2 = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		if (flag)
		{
			Dice?.RefreshByData(data.Points);
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
		}
		else
		{
			Dice?.RefreshByData(Array.Empty<int>());
			LguiUtil.Instance.SetLocalTextNew(text, data.DicePointNameKey);
		}
		if (data.ShowType == EDiceGameRuleShowType.TextAndText)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, data.PointNameKey);
		}
		else if (text2 != null)
		{
			text2.SetText($"+{data.Score}", true);
		}
		if (text2 != null)
		{
			string text3 = ((!data.Available) ? "A0A0A0" : "F7D783");
			((UUIItem)text2).SetColor(FColor.FromHex(text3));
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.Available);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!data.Available);
		}
	}

	public override void Clear()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Dice?.RefreshByData(Array.Empty<int>());
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(1);
		if (horizontalLayout != null)
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIText? text = GetText(5);
		UUIText text2 = GetText(0);
		if (text != null)
		{
			text.SetText(string.Empty, true);
		}
		if (text2 != null)
		{
			text2.SetText(string.Empty, true);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}
}
