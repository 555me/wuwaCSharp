using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrArchiveMenuItem : GridProxyAbstract<IInfrArchiveMenuItemData>
{
	private class EChildType
	{
		public const int ToggleItem = 0;

		public const int TextTitle = 1;
	}

	private IInfrArchiveMenuItemData Data;

	public Action<int> SelectedCallBack;

	public InfrastructureDefine.EInfrArchiveTabType CardType => Data.CardType;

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
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(IInfrArchiveMenuItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		GetText(1).ShowTextNew(data.DesText);
	}

	public void SetToggleClickCb(Action<int> callback)
	{
		SelectedCallBack = callback;
	}

	public void SetToggleSelected(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, false, false, false);
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			SelectedCallBack((int)Data.CardType);
		}
		else
		{
			GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		UUIItem val = ((extendToggle != null) ? ((ULGUIBehaviour)extendToggle).GetRootComponent() : null);
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
