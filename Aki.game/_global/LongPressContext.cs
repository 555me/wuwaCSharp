using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LongPressContext
{
	private float PressedTime;

	private bool TriggeredStartLongPress;

	private bool TriggeredLongPress;

	private float OnPressPositionX;

	private float OnPressPositionY;

	public ILongPressParam Param { get; set; }

	public float LongPressProgress
	{
		get
		{
			float num = PressedTime - Param.BeforeLongPressThreshold;
			float num2 = Math.Max(Param.LongPressThreshold, 0.01f);
			return Math.Max(Math.Min(num / num2, 1f), 0f);
		}
	}

	public LongPressContext(ILongPressParam param)
	{
		Param = param;
	}

	public void Reset()
	{
		PressedTime = 0f;
		TriggeredLongPress = false;
		TriggeredStartLongPress = false;
	}

	public void Start()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		FVector worldPointInPlane = LguiEventSystemManager.Instance.GetPointerEventData(0).GetWorldPointInPlane();
		OnPressPositionX = worldPointInPlane.X;
		OnPressPositionY = worldPointInPlane.Z;
	}

	public bool CheckIsMoved()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		FVector worldPointInPlane = LguiEventSystemManager.Instance.GetPointerEventData(0).GetWorldPointInPlane();
		float value = OnPressPositionX - worldPointInPlane.X;
		float value2 = OnPressPositionY - worldPointInPlane.Z;
		if (Math.Abs(value) + Math.Abs(value2) > Param.InvalidMoveDistance)
		{
			return true;
		}
		return false;
	}

	public (bool, bool) Update(float deltaTime)
	{
		PressedTime += deltaTime;
		bool item = false;
		bool item2 = false;
		if (!TriggeredStartLongPress && PressedTime >= Param.BeforeLongPressThreshold)
		{
			TriggeredStartLongPress = true;
			item = true;
		}
		if (!TriggeredLongPress && LongPressProgress >= 1f)
		{
			TriggeredLongPress = true;
			item2 = true;
		}
		return (item, item2);
	}

	public bool IsBeforeLongPressThreshold()
	{
		return PressedTime < Param.BeforeLongPressThreshold;
	}

	public bool IsLongPressing()
	{
		return PressedTime >= Param.BeforeLongPressThreshold;
	}
}
