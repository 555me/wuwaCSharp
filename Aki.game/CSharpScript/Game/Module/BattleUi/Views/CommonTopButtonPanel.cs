using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CommonTopButtonPanel : BattleEntranceButton
{
	private enum EBtn
	{
		Btn,
		RedDot,
		Icon
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedOnlineButton));
		BtnBindInfo = list2;
	}

	public override void Initialize(object? param = null)
	{
		if (param != null)
		{
			EntranceButtonParameter entranceButtonParameter = (EntranceButtonParameter)param;
			if (!string.IsNullOrEmpty(entranceButtonParameter.IconPath))
			{
				SetSpriteByPath(entranceButtonParameter.IconPath, GetSprite(2), setSize: false);
			}
			base.Initialize(param);
		}
	}
}
