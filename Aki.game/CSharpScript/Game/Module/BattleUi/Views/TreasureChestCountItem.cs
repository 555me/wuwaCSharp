using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TreasureChestCountItem : GridProxyAbstract<TreasureChestRowData>
{
	private enum EChildComponent
	{
		SprIcon,
		TxtProgress,
		SprCutLine,
		NiaChange
	}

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
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(TreasureChestRowData data, bool isSelected, int gridIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RefreshIcon(data.Count.StatType);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{data.Count.CurrentCount}/{data.Count.TotalCount}", true);
		}
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsLast);
		}
		RefreshNumChangeEffect(data.Gained);
	}

	private void RefreshIcon(TreasureChestStatType statType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(0);
		if (sprite != null && MapDefine.TreasureChestIconResourceId.TryGetValue(statType, out string value))
		{
			SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath(value), sprite, setSize: false);
		}
	}

	private void RefreshNumChangeEffect(bool gained)
	{
		UUINiagara uiNiagara = GetUiNiagara(3);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(gained);
			if (gained)
			{
				uiNiagara.ActivateSystem(true);
			}
		}
	}
}
