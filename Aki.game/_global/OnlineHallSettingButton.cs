using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class OnlineHallSettingButton : UiPanelBase
{
	private enum EChildType
	{
		Tog,
		TogText
	}

	private Action<WorldEnterPermission>? OnSettingButtonClickedCallback;

	private readonly WorldEnterPermission Type;

	private Func<WorldEnterPermission, bool>? OnCanToggleClicked;

	public OnlineHallSettingButton(AActor uiContainerActor, WorldEnterPermission type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
		CreateThenShowByActor(uiContainerActor);
	}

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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		InitType(Type);
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
	}

	private void AddEvents()
	{
		GetExtendToggle(0).OnStateChange.Add((Action<EToggleState>)OnSettingButtonClicked);
	}

	private void RemoveEvents()
	{
		GetExtendToggle(0).OnStateChange.Remove((Action<EToggleState>)OnSettingButtonClicked);
	}

	public void BindOnSettingButtonClickedCallback(Action<WorldEnterPermission> onSettingButtonClickedCallback)
	{
		OnSettingButtonClickedCallback = onSettingButtonClickedCallback;
	}

	public void BindCanToggleExecuteChange(Func<WorldEnterPermission, bool> toggle)
	{
		OnCanToggleClicked = toggle;
	}

	private bool CanToggleExecuteChange()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanToggleClicked != null)
		{
			return OnCanToggleClicked(Type);
		}
		return true;
	}

	public void SetSelected(bool bSelected)
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (bSelected)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
		else
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	private void InitType(WorldEnterPermission type)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected I4, but got Unknown
		UUIText text = GetText(1);
		string textTableId = "PermissionsSetting_" + (int)type;
		LguiUtil.Instance.SetLocalText(text, textTableId);
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
	}

	private void OnSettingButtonClicked(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1 && OnSettingButtonClickedCallback != null)
		{
			OnSettingButtonClickedCallback(Type);
		}
	}
}
