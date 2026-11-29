using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSkillLine : UiPanelBase
{
	public static class ERoguelikeSkillLineDefine
	{
		public const int RightItem = 0;

		public const int LeftItem = 1;

		public const int UpItem = 2;

		public const int DownItem = 3;

		public const int SpriteLine = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(bool isUnlock, int offset, int pos)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (isUnlock)
		{
			((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("AA9B6AFF"));
		}
		else
		{
			((UUIItem)GetSprite(4)).SetColor(FColor.FromHex("43434380"));
		}
		GetItem(0).SetUIActive(offset == 0);
		GetItem(3).SetUIActive(pos == 1 && offset == 1);
		GetItem(2).SetUIActive(pos == 1 && offset == -1);
	}
}
