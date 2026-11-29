using System;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class TouchFingerData
{
	private readonly EFingerIndex FingerIndex;

	private Nullable TouchPosition;

	private Nullable LastTouchPosition;

	private bool IsTouch;

	private long CurrentFrameNumber;

	public TouchFingerData(EFingerIndex fingerIndex)
	{
		FingerIndex = fingerIndex;
	}

	public void StartTouch(FVector touchPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TouchPosition = touchPosition;
		LastTouchPosition = touchPosition;
		IsTouch = true;
	}

	public void EndTouch()
	{
		TouchPosition = null;
		LastTouchPosition = null;
		IsTouch = false;
	}

	public void MoveTouch(FVector touchPosition)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentFrameNumber != UKismetSystemLibrary.GetFrameCount())
		{
			LastTouchPosition = TouchPosition;
			CurrentFrameNumber = UKismetSystemLibrary.GetFrameCount();
		}
		TouchPosition = touchPosition;
	}

	public EFingerIndex GetFingerIndex()
	{
		return FingerIndex;
	}

	public Nullable GetTouchPosition()
	{
		return TouchPosition;
	}

	public Nullable GetLastTouchPosition()
	{
		return LastTouchPosition;
	}

	public bool IsInTouch()
	{
		return IsTouch;
	}

	public bool IsTouchEmpty()
	{
		return !LguiEventSystemManager.Instance.IsPressComponentIsValid((int)FingerIndex);
	}

	public ULGUIPointerEventData? GetPointerEventData()
	{
		return LguiEventSystemManager.Instance.GetPointerEventData((int)FingerIndex);
	}

	public bool IsTouchComponentContainTag(FName tag)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData? pointerEventData = GetPointerEventData();
		USceneComponent val = ((pointerEventData != null) ? pointerEventData.pressComponent : null);
		USceneComponent val2 = ((pointerEventData != null) ? pointerEventData.enterComponent : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return ((UActorComponent)val).ComponentHasTag(tag);
		}
		if (val2 != null && ((UnrealObject)val2).IsValid())
		{
			return ((UActorComponent)val2).ComponentHasTag(tag);
		}
		return false;
	}
}
