using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class CommonSwitchItem : UiPanelBase
{
	private class EChildType
	{
		public const int SwitchToggle = 0;

		public const int TitleText = 1;
	}

	private Action<EToggleState>? OnStateChangedInternal;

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
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChange));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).SetToggleGroup((AActor)null);
	}

	public void SetToggleState(bool bOpen)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bOpen ? 1 : 0);
		GetExtendToggle(0).SetToggleStateForce(val, false, false, false);
	}

	public void SetOnStateChangedCallback(Action<EToggleState>? callback)
	{
		OnStateChangedInternal = callback;
	}

	private void OnToggleStateChange(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnStateChangedInternal?.Invoke(state);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "SwitchItem")
		{
			UUIItem rootComponent = ((ULGUIBehaviour)GetExtendToggle(0)).GetRootComponent();
			UUIItem rootItem = GetRootItem();
			if (rootComponent != null && rootItem != null)
			{
				return new UUIItem[2] { rootComponent, rootItem };
			}
		}
		return null;
	}
}
