using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

internal sealed class DiceGameAssemblyTabItem : DiceGameEntryGrid<DiceGameAssemblyTabData>
{
	private class EComponents
	{
		public const int SprIcon = 0;

		public const int Toggle = 1;

		public const int RedDot = 2;
	}

	private DiceGameAssemblyTabData Data;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggleSpriteTransition));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, (Action<EToggleState>)((EToggleState state) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)state == 1 && Data.Interactive)
			{
				Data.OnSelect(Data.Type);
			}
		}));
		BtnBindInfo = list2;
	}

	public override void Refresh(DiceGameAssemblyTabData data, bool isSelected, int gridIndex)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(data.HasRedDot);
		}
		UUIExtendToggleSpriteTransition transition = GetUiExtendToggleSpriteTransition(0);
		UUIExtendToggleSpriteTransition val = transition;
		UUIItem obj = ((val != null) ? ((ULGUIBehaviour)val).RootUIComp.Get() : null);
		UUISprite sprite = (UUISprite)(object)((obj is UUISprite) ? obj : null);
		bool flag = !string.IsNullOrEmpty(data.Icon);
		UUISprite val2 = sprite;
		if (val2 != null)
		{
			((UUIItem)val2).SetUIActive(flag);
		}
		if (flag && sprite != null)
		{
			SetSpriteByPath(data.Icon, sprite, setSize: false, null, (bool loaded) =>
			{
				if (loaded && !IsDestroyOrDestroying && Data.Type == data.Type && !(Data.Icon != data.Icon))
				{
					transition.SetAllStateSprite(((UUISpriteBase)sprite).GetSprite());
				}
			});
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(data.Selected ? 1 : 0), false, false, false);
		}
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(data.Interactive);
		}
	}

	public override void Clear()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Data = default;
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		}
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override object GetKey(DiceGameAssemblyTabData data, int gridIndex)
	{
		return data.Type;
	}
}
