using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameEmoteButton : DiceGameEntryGrid<DiceGameEmoteItemData>
{
	private enum EComponents
	{
		SelectButton,
		EmoteIconTexture
	}

	private Action? Select;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, (Action)(() =>
		{
			Select?.Invoke();
		}));
		BtnBindInfo = list2;
	}

	public override void Refresh(DiceGameEmoteItemData data, bool isSelected, int gridIndex)
	{
		Select = data.Select;
		if (DiceGamePresentationConfig.IsValidAssetPath(data.Config.Icon))
		{
			SetTextureByPath(data.Config.Icon, GetTexture(1));
		}
	}
}
