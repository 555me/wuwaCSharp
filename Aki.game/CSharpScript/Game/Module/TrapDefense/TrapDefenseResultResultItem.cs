using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultResultItem : GridProxyAbstract<ITrapDefenseResultInfo>
{
	private class EResult
	{
		public const int Title = 0;

		public const int Value = 1;

		public const int Icon = 2;

		public const int StarLayout = 3;

		public const int StarItem = 4;

		public const int PanelTxt = 5;
	}

	private GenericLayout<TrapDefenseResultStarItem, ITrapDefenseStarInfo> Layout;

	private ITrapDefenseResultInfo Data;

	private List<ITrapDefenseStarInfo> StarList = new List<ITrapDefenseStarInfo>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<TrapDefenseResultStarItem, ITrapDefenseStarInfo>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateStar);
	}

	public override void Refresh(ITrapDefenseResultInfo data, bool isSelected, int gridIndex)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(data.Type != ETrapDefenseResultType.Star);
		}
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(3);
		if (horizontalLayout != null)
		{
			((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().SetUIActive(data.Type == ETrapDefenseResultType.Star);
		}
		if (data.Type == ETrapDefenseResultType.Star)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "TowerDefense_Ending_GainStar_Text");
			if (StarList.Count == 0)
			{
				for (int i = 1; i <= data.Value; i++)
				{
					ITrapDefenseStarInfo item2 = new ITrapDefenseStarInfo
					{
						IsAchieve = (i <= data.Total),
						IsNew = (i <= data.Total && i > data.History),
						HasPlayed = false,
						PlayDelay = ((i <= data.Total && i > data.History) ? GetAnimDelay(i - data.History.Value, data.Total.Value - data.History.Value) : 0)
					};
					StarList.Add(item2);
				}
			}
			Layout?.RefreshByData(StarList, null, playGridAnim: true);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "TowerDefense_Ending_GainBdUp_Text");
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText($"{data.Value}", true);
			}
		}
	}

	public void PlayStarIn()
	{
		if (Data.Type != ETrapDefenseResultType.Star)
		{
			return;
		}
		foreach (TrapDefenseResultStarItem layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.PlayAnim();
		}
	}

	public void EndStarAnim()
	{
		foreach (ITrapDefenseStarInfo star in StarList)
		{
			star.HasPlayed = true;
		}
	}

	private int GetAnimDelay(int index, int length)
	{
		if (length <= 1 || index <= 1)
		{
			return 0;
		}
		int num = 50;
		int num2 = 150;
		return num + (int)Math.Floor((float)((num2 - num) * (index - 2)) / ((float)(length - 2) * 1f));
	}

	private TrapDefenseResultStarItem CreateStar()
	{
		return new TrapDefenseResultStarItem();
	}
}
