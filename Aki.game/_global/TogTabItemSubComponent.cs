using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TogTabItemSubComponent : UiPanelBase
{
	private class ETogTabItem
	{
		public const int TogTabItem = 0;

		public const int TogIText = 1;
	}

	public Action<EToggleState>? OnToggleStateChange;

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
	}

	protected override void OnStart()
	{
		UUIExtendToggle tabToggle = GetTabToggle();
		if (tabToggle != null)
		{
			tabToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChangeHandler);
		}
		UUIText tabText = GetTabText();
		if (tabText != null)
		{
			LguiUtil.Instance.SetLocalTextNew(tabText, "BabelRanking_Anonymouskey");
		}
	}

	private void OnToggleStateChangeHandler(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnToggleStateChange?.Invoke(state);
	}

	public UUIExtendToggle? GetTabToggle()
	{
		return GetExtendToggle(0);
	}

	public UUIText? GetTabText()
	{
		return GetText(1);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle tabToggle = GetTabToggle();
		if (tabToggle != null)
		{
			tabToggle.SetToggleState(state, false, false, false);
		}
	}
}
