using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsLegMatchResultItem : GridProxyAbstract<IRacingBetsLegMatchResultData>
{
	private enum EComponent
	{
		RankText,
		HeadTexture,
		NameText,
		AdvancedItem,
		AdvancedText,
		LoseItem,
		LoseText
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IRacingBetsLegMatchResultData data, bool isSelected, int gridIndex)
	{
		GetText(0).SetText(data.Rank.ToString(), true);
		DangoData dangoData = DangoManager.Instance.GetDangoData(data.DangoId);
		GetText(2).ShowTextNew(dangoData.NameKey);
		SetTextureShowUntilLoaded(dangoData.Icon, GetTexture(1));
		if (data.ResultShowType == ERacingBetsLegMatchResultType.Hidden)
		{
			GetItem(3).SetUIActive(false);
			GetItem(5).SetUIActive(false);
		}
		else if (data.ResultShowType == ERacingBetsLegMatchResultType.Promotion)
		{
			if (data.HasAdvanced)
			{
				GetItem(3).SetUIActive(true);
				GetItem(5).SetUIActive(false);
				string text = (data.IsChampion ? "Dango_MainPage_Champion" : "Dango_MainPage_Advanced");
				GetText(4).ShowTextNew(text);
			}
			else
			{
				GetItem(3).SetUIActive(false);
				GetItem(5).SetUIActive(true);
				LguiUtil.Instance.SetLocalTextNew(GetText(6), "Dango_MainPage_Lose", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(data.LoserNextMatchName)));
			}
		}
		else if (data.ResultShowType == ERacingBetsLegMatchResultType.SplitForward)
		{
			GetItem(3).SetUIActive(false);
			GetItem(5).SetUIActive(true);
			string textKey = (data.HasAdvanced ? data.AdvancedNextMatchName : data.LoserNextMatchName);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), "Dango_MainPage_Lose", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(textKey)));
		}
		else if (data.ResultShowType == ERacingBetsLegMatchResultType.Final)
		{
			if (data.IsChampion)
			{
				GetItem(3).SetUIActive(true);
				GetItem(5).SetUIActive(false);
				GetText(4).ShowTextNew("Dango_MainPage_Champion");
			}
			else
			{
				GetItem(3).SetUIActive(false);
				GetItem(5).SetUIActive(false);
			}
		}
	}
}
