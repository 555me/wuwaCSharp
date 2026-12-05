using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Shop;

public class SheriffShopMenuItem : GridProxyAbstract<int>
{
	private class EMenuComponents
	{
		public const int ToggleItem = 0;

		public const int TextTitle = 1;
	}

	public int Level;

	private Action<int>? OnClickToggleItem;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggleItemInner));
		BtnBindInfo = list2;
	}

	public override void Refresh(int dataId, bool isSelected, int gridIndex)
	{
		Level = dataId;
		SheriffShopDefine.SheriffShopTabMenuName.TryGetValue(Level, out string value);
		GetText(1).ShowTextNew(value ?? "");
	}

	public void SetOnClickToggleItem(Action<int> onClickToggleItem)
	{
		OnClickToggleItem = onClickToggleItem;
	}

	public void SetDeselect()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public void SetSelect()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	private void OnClickToggleItemInner(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickToggleItem?.Invoke(Level);
		}
	}
}
