using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Morale;

public class MoraleAreaBuffActiveTips : UiTickViewBase
{
	private enum EChildType
	{
		TextTitle = 1,
		TextDes,
		PanelHaveTitle,
		PanelNoTitle,
		ItemTagNew,
		SpriteTagBg,
		PanelClockIcon,
		TxtNew,
		ItemCheck,
		ItemInvalid,
		ItemInvalidLine
	}

	public float TipCountDown;

	public MoraleAreaBuffActiveTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private void InitDataParam()
	{
	}

	protected override void OnStart()
	{
		InitDataParam();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	protected override void OnBeforeShow()
	{
		UpdateData();
	}

	public void UpdateData()
	{
		TipCountDown = MoraleConfig.Instance.GetMoraleBuffShowTime();
		MoraleAreaBuffActiveTipsParams moraleAreaBuffActiveTipsParams = OpenParam as MoraleAreaBuffActiveTipsParams;
		GetText(1).ShowTextNew(moraleAreaBuffActiveTipsParams?.TitleKey ?? "not title key");
		GetText(2).ShowTextNew(moraleAreaBuffActiveTipsParams?.DescKey ?? "not desc key");
	}

	protected override void OnTick(float delta)
	{
		if (!(TipCountDown <= 0f))
		{
			TipCountDown -= delta;
			if (TipCountDown <= 0f)
			{
				CloseMe();
			}
		}
	}
}
