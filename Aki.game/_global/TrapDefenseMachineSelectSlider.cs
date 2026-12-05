using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TrapDefenseMachineSelectSlider : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int TouchSlider = 0;

		public const int TouchSliderDrag = 1;
	}

	private const float INTERVAL = 0.0225f;

	protected UiSequencePlayer? Sequence;

	protected double Index;

	private readonly Vector2D LastDragPos = Vector2D.Create();

	private readonly Vector2D CurDragPos = Vector2D.Create();

	private readonly Vector2D TempVector2D = Vector2D.Create();

	private bool IsNeedEndAnim;

	private UUISliderComponent Slider;

	public Action? SliderPointerDownNotify;

	public Action<float>? SliderValueChangeNotify;

	public Action? SliderEndDragNotify;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISliderComponent)),
			(1, typeof(UUIDraggableComponent))
		};
	}

	protected override void OnStart()
	{
		Sequence = new UiSequencePlayer(GetRootItem());
		Slider = GetSlider(0);
		Slider.OnValueChangeCb.Bind((Action<float>)OnTouchSliderValueChange);
		UUIDraggableComponent? draggable = GetDraggable(1);
		draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnTouchSliderPointerDown);
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnTouchSliderDrag);
		draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnTouchSliderPointerUp);
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnTouchSliderEndDrag);
	}

	protected override void OnBeforeDestroy()
	{
		if (Sequence != null)
		{
			Sequence.Clear();
			Sequence = null;
		}
	}

	private void OnTouchSliderValueChange(float value)
	{
		SliderValueChangeNotify?.Invoke(value);
	}

	private void OnTouchSliderPointerDown(ULGUIPointerEventData? eventData)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Sequence?.StopSequenceByKey("ClickOut", needEvent: false, toLastFrame: true);
		Sequence?.PlaySequence("Click");
		Index = (float)Math.Floor(Slider.Value);
		IsNeedEndAnim = true;
		FVector pointerPosition = eventData.pointerPosition;
		LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, LastDragPos);
		SliderPointerDownNotify?.Invoke();
	}

	private void OnTouchSliderDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		FVector pointerPosition = eventData.pointerPosition;
		LguiUtil.Instance.ConvertPointerPositionToLguiPosition(pointerPosition, CurDragPos);
		TempVector2D.DeepCopy(CurDragPos);
		TempVector2D.SubtractionEqual(LastDragPos);
		if (TempVector2D.X != 0.0)
		{
			double num = TempVector2D.X * 0.02250000089406967 + Index;
			LastDragPos.DeepCopy(CurDragPos);
			if ((int)Math.Floor(num) == (int)Index)
			{
				Index = num;
				return;
			}
			Index = num;
			int num2 = (int)Math.Floor(Index);
			SetSliderValue(num2, bFireEvent: true);
		}
	}

	private void OnTouchSliderPointerUp(ULGUIPointerEventData? eventData)
	{
		if (IsNeedEndAnim)
		{
			IsNeedEndAnim = false;
			Sequence?.StopSequenceByKey("Click", needEvent: false, toLastFrame: true);
			Sequence?.PlaySequence("ClickOut");
			SliderEndDragNotify?.Invoke();
		}
	}

	private void OnTouchSliderEndDrag(ULGUIPointerEventData? eventData)
	{
		if (IsNeedEndAnim)
		{
			IsNeedEndAnim = false;
			Sequence?.PlaySequence("ClickOut");
			SliderEndDragNotify?.Invoke();
		}
	}

	public void SetSliderValue(float value, bool bFireEvent)
	{
		Slider.SetValue(value, bFireEvent);
	}

	public void RefreshSliderMaxValue(float maxValue)
	{
		Slider.SetMaxValue(maxValue, true, false);
	}
}
