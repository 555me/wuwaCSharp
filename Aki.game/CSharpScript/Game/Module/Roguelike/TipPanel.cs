using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class TipPanel : UiPanelBase
{
	private class ETipCom
	{
		public const int IconSprite = 0;

		public const int NumText = 1;

		public const int DescText = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void UpdateNum(int totalNum)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		GetText(1).SetText(totalNum.ToString(), true);
		if (totalNum == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Roguelike_Yuansu_Empty");
			return;
		}
		Nullable elementLevelConfigById = RoguelikeConfig.Instance.GetElementLevelConfigById(4);
		if (!elementLevelConfigById.HasValue)
		{
			GetText(2).SetText("", true);
			return;
		}
		List<string> list = new List<string>();
		ElementLevel value = elementLevelConfigById.Value;
		foreach (long item in value.AddBuffsIter())
		{
			Nullable config = ConfigBuffById.GetConfig(item, true);
			if (config.HasValue)
			{
				Buff value2 = config.Value;
				list.Add(((double)(value2.ModifierMagnitude(0) * totalNum) / 100.0).ToString("F1"));
			}
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = elementLevelConfigById.Value;
		instance.SetLocalTextNew(text, value.TextId, list.ToArray());
	}
}
