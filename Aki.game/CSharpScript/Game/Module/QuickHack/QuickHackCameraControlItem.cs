using System;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackCameraControlItem : GridProxyAbstract<int>
{
	private int PbDataId;

	private UUIExtendToggle? Toggle;

	private Action<int>? OnCameraItemClick;

	protected override void OnStart()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggle.StaticClass()));
		if (componentByClass != null)
		{
			Toggle = (UUIExtendToggle?)(object)((componentByClass is UUIExtendToggle) ? componentByClass : null);
			Toggle.bLockStateOnSelect = true;
			Toggle.OnPointDownCallBack.Bind((Action<EToggleState>)OnCameraItemPointDown);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null && ((UnrealObject)toggle).IsValid())
		{
			((FScriptDelegate)Toggle.OnPointDownCallBack).Unbind();
		}
		Toggle = null;
		OnCameraItemClick = null;
	}

	public void RegisterOnCameraItemClick(Action<int> onCameraItemClick)
	{
		OnCameraItemClick = onCameraItemClick;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		PbDataId = data;
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null && ((UnrealObject)toggle).IsValid())
		{
			Toggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null && ((UnrealObject)toggle).IsValid())
		{
			Toggle.SetToggleState((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null && ((UnrealObject)toggle).IsValid())
		{
			Toggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnCameraItemPointDown(EToggleState state)
	{
		OnCameraItemClick?.Invoke(PbDataId);
	}
}
