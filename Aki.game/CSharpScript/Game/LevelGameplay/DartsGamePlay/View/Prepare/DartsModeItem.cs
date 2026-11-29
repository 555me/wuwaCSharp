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
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UActorComponent obj = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass())) : null);
		Toggle = (UUIExtendToggle?)(object)((obj is UUIExtendToggle) ? obj : null);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointUp);
		}
		UUIExtendToggle? toggle2 = Toggle;
		if (toggle2 != null)
		{
			toggle2.CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			((FScriptDelegate)toggle.OnPointUpCallBack).Unbind();
		}
		UUIExtendToggle? toggle2 = Toggle;
		if (toggle2 != null)
		{
			((FScriptDelegate)toggle2.CanExecuteChange).Unbind();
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
		return false;
	}

	private void OnPointUp(EToggleState state)
	{
		if (!IsSelected && Data != null)
		{
			SelectCallback?.Invoke(Data.Mode);
		}
	}
}
