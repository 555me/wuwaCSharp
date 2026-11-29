using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

internal sealed class DiceGameMapCategoryItem : DiceGameEntryGrid<DiceGameMapCategoryData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int Icon = 1;

		public const int Done = 2;

		public const int RedDot = 3;

		public const int Lock = 4;
	}

	private Action? Click;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(DiceGameMapCategoryData data, bool isSelected, int gridIndex)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Click = data.OnClick;
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data.State == EDiceGameMapNpcState.Completed);
		}
		UUISprite? sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data.HasRedDot);
		}
		Nullable npcList = DiceGameConfig.Instance.GetNpcList(data.ListId);
		object obj;
		if (!npcList.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameNpcList valueOrDefault = npcList.GetValueOrDefault();
			obj = valueOrDefault.ListIcon;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			SetTextureShowUntilLoaded(text, GetTexture(1));
		}
		DiceGameEntryGrid<DiceGameMapCategoryData>.SetToggleChecked(GetExtendToggle(0), data.Selected);
	}

	public override object GetKey(DiceGameMapCategoryData data, int gridIndex)
	{
		return data.ListId;
	}

	private void OnToggle(EToggleState state)
	{
		Click?.Invoke();
	}
}
