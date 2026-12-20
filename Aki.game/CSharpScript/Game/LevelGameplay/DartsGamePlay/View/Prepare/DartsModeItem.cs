using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

internal class DartsModeItem : UiPanelBase
{
	private DartsModeDisplayData? Data;

	private UUIExtendToggle? Toggle;

	private bool IsSelected;

	public Action<EDartsMode>? SelectCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnToggleChange));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(3);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			((FScriptDelegate)toggle.CanExecuteChange).Unbind();
		}
		Toggle = null;
		Data = null;
	}

	public void Refresh(DartsModeDisplayData? data, EDartsMode selectedMode)
	{
		Data = data;
		IsSelected = data != null && data.Mode == selectedMode;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(data != null);
		}
		if (data != null)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText($"{data.InitialScore}", true);
			}
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(data.IsCompleted);
			}
			UUISprite? sprite2 = GetSprite(1);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIActive(!data.IsUnlocked);
			}
			UUIExtendToggle? toggle = Toggle;
			if (toggle != null)
			{
				toggle.SetToggleStateForce((EToggleState)(IsSelected ? 1 : 0), false, false, false);
			}
		}
	}

	private bool CanExecuteChange()
	{
		if (!IsSelected)
		{
			return Data != null;
		}
		return false;
	}

	private void OnToggleChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			SelectCallback?.Invoke(Data.Mode);
		}
	}
}
