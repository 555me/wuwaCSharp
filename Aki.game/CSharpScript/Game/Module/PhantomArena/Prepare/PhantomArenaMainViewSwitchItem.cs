using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare;

public class PhantomArenaMainViewSwitchItem : UiPanelBase
{
	private class EChildType
	{
		public const int SwitchToggle = 0;

		public const int TitleText = 1;
	}

	private Action<EToggleState>? OnStateChangedInternal;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleStateChange)) };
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
