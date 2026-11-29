using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack;

public class DangoBrawlBackpackHotKeyProxy
{
	private readonly UUIItem? PnlHotKey;

	private TimerHandle? TickHandle;

	public DangoBrawlBackpackHotKeyProxy(UUIItem? pnlHotKey)
	{
		PnlHotKey = pnlHotKey;
	}

	public void Start()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		BindEvents();
		TickHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	public void Destroy()
	{
		UnBindEvents();
		ClearTickHandle();
	}

	private void BindEvents()
	{
	}

	private void UnBindEvents()
	{
	}

	private void ClearTickHandle()
	{
		if (TickHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TickHandle);
			TickHandle = null;
		}
	}

	private void OnTick(float delta)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (PnlHotKey != null && ((UnrealObject)PnlHotKey).IsValid())
		{
			FVector2D val = DangoBrawlUtil.PointerToLgui(GetCurrentPointerPos());
			UUIItem parentAsUIItem = PnlHotKey.GetParentAsUIItem();
			if (parentAsUIItem != null)
			{
				FVector lGUISpaceAbsolutePosition = parentAsUIItem.GetLGUISpaceAbsolutePosition();
				PnlHotKey.SetUIRelativeLocation(new FVector(val.X - lGUISpaceAbsolutePosition.X, val.Y - lGUISpaceAbsolutePosition.Y, 0f));
			}
		}
	}

	private static FVector GetCurrentPointerPos()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData? pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		Nullable val = ((pointerEventData != null) ? new Nullable(pointerEventData.pointerPosition) : ((Nullable)null));
		if (val.HasValue)
		{
			FVector valueOrDefault = val.GetValueOrDefault();
			return new FVector(valueOrDefault.X, valueOrDefault.Y, 0f);
		}
		Vector2D val2 = Global.CharacterController?.GetCursorPosition();
		if (val2 == null)
		{
			return new FVector(0f, 0f, 0f);
		}
		return new FVector((float)val2.X, (float)val2.Y, 0f);
	}
}
