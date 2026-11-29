using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultInfoItem : GridProxyAbstract<ITrapDefensePauseInfo>
{
	internal class EItem
	{
		public const int Icon = 0;

		public const int Title = 1;

		public const int Value = 2;

		public const int Split = 3;
	}

	protected ITrapDefensePauseInfo Data;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(ITrapDefensePauseInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		ETrapDefensePauseInfoType type = data.Type;
		if (type == ETrapDefensePauseInfoType.Health)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("TrapDefenseResultHealth");
			SetSpriteByPath(resourcePath, GetSprite(0), setSize: false);
			UUISprite? sprite = GetSprite(3);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "TowerDefense_HomeHp_Text");
			long value = ((long?)data.Value) ?? TrapDefenseModel.Instance.BattleData.GetHealth();
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText($"{value}", true);
			}
			return;
		}
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("TrapDefenseResultBatch");
		SetSpriteByPath(resourcePath2, GetSprite(0), setSize: false);
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
		int num = data.Value ?? TrapDefenseModel.Instance.BattleData.GetBatch();
		string textStringId = ((type == ETrapDefensePauseInfoType.BatchCur) ? "TowerDefense_WaveCurCount_Text" : "TowerDefense_WaveCount_Text");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
		if (TrapDefenseModel.Instance.GetCurInstToLevelData().Config.ModeType != 3)
		{
			long num2 = ((long?)data.MaxBatch) ?? TrapDefenseModel.Instance.BattleData.GetMaxBatch();
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "TowerDefense_ESC_WaveCountNum_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
			return;
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText($"{num}", true);
		}
	}
}
