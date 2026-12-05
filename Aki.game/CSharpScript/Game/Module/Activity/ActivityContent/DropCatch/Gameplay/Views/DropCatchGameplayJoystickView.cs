using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

public class DropCatchGameplayJoystickView : UiPanelBase
{
	private static readonly int MAX_OFFSET_X = 40;

	private DropCatchGameplayProxy Proxy;

	private readonly Vector PointerPosition = Vector.Create();

	private readonly Vector CenterPosition = Vector.Create(0.0, 0.0, 0.0);

	private UUIDraggableComponent? DraggableComponent;

	protected List<ULGUIPointerEventData> EventDataList = new List<ULGUIPointerEventData>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIDraggableComponent)) };
	}

	protected override void OnStart()
	{
		Proxy = OpenParam as DropCatchGameplayProxy;
		DraggableComponent = GetDraggable(0);
		AddEvents();
	}

	private void AddEvents()
	{
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			draggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
			{
				OnJoystickButtonPressed(eventData);
			}));
		}
		UUIDraggableComponent? draggableComponent2 = DraggableComponent;
		if (draggableComponent2 != null)
		{
			draggableComponent2.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
			{
				OnBgPointerDragCallBack(eventData);
			}));
		}
		UUIDraggableComponent? draggableComponent3 = DraggableComponent;
		if (draggableComponent3 != null)
		{
			draggableComponent3.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
			{
				OnJoystickButtonReleased(eventData);
			}));
		}
		UUIDraggableComponent? draggableComponent4 = DraggableComponent;
		if (draggableComponent4 != null)
		{
			draggableComponent4.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
			{
				OnJoystickButtonReleased(eventData);
			}));
		}
		UUIDraggableComponent? draggableComponent5 = DraggableComponent;
		if (draggableComponent5 != null)
		{
			draggableComponent5.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
			{
				OnJoystickButtonReleased(eventData);
			}));
		}
	}

	private void OnBgPointerDragCallBack(ULGUIPointerEventData eventData)
	{
		UpdatePointerPosition(eventData);
	}

	private void UpdatePointerPosition(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		PointerPosition.X = localPointInPlane.X;
		PointerPosition.Y = localPointInPlane.Y;
		MoveJoysticksHandle(PointerPosition);
	}

	private void OnJoystickButtonPressed(ULGUIPointerEventData eventData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		EventDataList.Add(eventData);
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		PointerPosition.X = localPointInPlane.X;
		PointerPosition.Y = localPointInPlane.Y;
		if (!PointerPosition.IsZero())
		{
			MoveJoysticksHandle(PointerPosition);
		}
	}

	private void OnJoystickButtonReleased(ULGUIPointerEventData eventData)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		int num = EventDataList.IndexOf(eventData);
		if (num >= 0)
		{
			EventDataList.RemoveAt(num);
			if (EventDataList.Count > 0)
			{
				FVector localPointInPlane = EventDataList[EventDataList.Count - 1].GetLocalPointInPlane();
				PointerPosition.X = localPointInPlane.X;
				PointerPosition.Y = localPointInPlane.Y;
				MoveJoysticksHandle(PointerPosition);
			}
			else
			{
				EndDragJoystick();
			}
		}
	}

	private void EndDragJoystick()
	{
		MoveJoysticksHandle(CenterPosition);
	}

	private void MoveJoysticksHandle(Vector touchPosition)
	{
		double num = touchPosition.X - CenterPosition.X;
		SetHandleOffset((float)num);
		SetInputAxis((float)num);
	}

	protected void SetHandleOffset(float targetX)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			((ULGUIBehaviour)draggableComponent).RootUIComp.Get().SetAnchorOffsetX(MathUtils.Instance.Clamp(targetX, (float)(-MAX_OFFSET_X), (float)MAX_OFFSET_X));
		}
	}

	public void SetHandleByDirection(EDropCatchRoleDirection direction)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			((ULGUIBehaviour)draggableComponent).RootUIComp.Get().SetAnchorOffsetX((float)(direction switch
			{
				EDropCatchRoleDirection.Right => MAX_OFFSET_X, 
				EDropCatchRoleDirection.None => 0, 
				_ => -MAX_OFFSET_X, 
			}));
		}
	}

	protected void SetInputAxis(float targetX)
	{
		if (MathUtils.Instance.IsNearlyZero((double)targetX, (double?)null) || (targetX < (float)(MAX_OFFSET_X / 2) && targetX > (float)(-MAX_OFFSET_X / 2)))
		{
			Proxy?.GetGameplayLogic()?.GetGameplayInputMgr()?.Delete(EDropCatchGameplayInputChannel.MoveDirection, EDropCatchGameplayInputSource.Joystick);
		}
		else
		{
			Proxy?.GetGameplayLogic()?.GetGameplayInputMgr()?.Set(EDropCatchGameplayInputChannel.MoveDirection, EDropCatchGameplayInputSource.Joystick, (targetX > 0f) ? EDropCatchRoleDirection.Right : EDropCatchRoleDirection.Left);
		}
	}

	private void RemoveEvents()
	{
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			((FScriptDelegate)draggableComponent.OnPointerDownCallBack).Unbind();
		}
		UUIDraggableComponent? draggableComponent2 = DraggableComponent;
		if (draggableComponent2 != null)
		{
			((FScriptDelegate)draggableComponent2.OnPointerDragCallBack).Unbind();
		}
		UUIDraggableComponent? draggableComponent3 = DraggableComponent;
		if (draggableComponent3 != null)
		{
			((FScriptDelegate)draggableComponent3.OnPointerEndDragCallBack).Unbind();
		}
		UUIDraggableComponent? draggableComponent4 = DraggableComponent;
		if (draggableComponent4 != null)
		{
			((FScriptDelegate)draggableComponent4.OnPointerUpCallBack).Unbind();
		}
		UUIDraggableComponent? draggableComponent5 = DraggableComponent;
		if (draggableComponent5 != null)
		{
			((FScriptDelegate)draggableComponent5.OnPointerCancelCallBack).Unbind();
		}
	}

	public void SetInputEnabled(bool enabled)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			((ULGUIBehaviour)draggableComponent).RootUIComp.Get().SetRaycastTarget(enabled);
		}
	}

	public void Reset()
	{
		SetInputEnabled(enabled: true);
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEvents();
	}
}
