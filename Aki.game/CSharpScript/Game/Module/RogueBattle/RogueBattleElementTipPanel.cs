using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleElementTipPanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnBeforeShow()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		int totalElementCount = RogueBattleModel.Instance.GetTotalElementCount();
		GetText(1).SetText($"{totalElementCount}", true);
		if (totalElementCount == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "Roguelike_Yuansu_Empty");
			return;
		}
		Nullable elementLevelGain = RogueBattleConfig.Instance.GetElementLevelGain(4);
		if (!elementLevelGain.HasValue)
		{
			GetText(2).SetText(string.Empty, true);
			return;
		}
		int num = 0;
		ResElementLevelGain value = elementLevelGain.Value;
		foreach (long item in value.AddBuffsIter())
		{
			Nullable config = ConfigBuffById.GetConfig(item, true);
			if (config.HasValue)
			{
				int num2 = num;
				Buff value2 = config.Value;
				num = num2 + value2.ModifierMagnitude(0) * totalElementCount / 100;
			}
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		value = elementLevelGain.Value;
		instance.SetLocalTextNew(text, value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(num));
	}
}
