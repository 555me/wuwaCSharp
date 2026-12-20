using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TimeOfDayView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EChildCom
	{
		public const int TextTime = 0;

		public const int BtnConfirm = 1;

		public const int TextureClockOuter = 2;

		public const int TextureClockInner = 3;

		public const int TextTimeAdjust = 4;

		public const int TextTomorrow = 5;

		public const int PanelMorning1 = 6;

		public const int PanelMorning2 = 7;

		public const int PanelSunset1 = 8;

		public const int PanelSunset2 = 9;

		public const int PanelNight1 = 10;

		public const int PanelNight2 = 11;

		public const int PanelSunrise1 = 12;

		public const int PanelSunrise2 = 13;

		public const int DraggableClock = 14;

		public const int BtnBack = 15;

		public const int TexturePointerShort = 16;

		public const int PanelPointerLong = 17;

		public const int PanelClockOuter = 18;

		public const int PanelClockInner = 19;

		public const int PanelTimeAdjust = 20;

		public const int TextConfirm = 21;

		public const int InteractionConfirm = 22;

		public const int PanelBtnBack = 23;

		public const int PanelBtnConfirm = 24;

		public const int PanelBtnPointerLong = 25;
	}

	private class UiItemSwitcher
	{
		private readonly UUIItem UiItemOn;

		private readonly UUIItem UiItemOff;

		public UiItemSwitcher(UUIItem uiItemOff, UUIItem uiItemOn)
		{
			UiItemOn = uiItemOn;
			UiItemOff = uiItemOff;
		}

		public void SwitchTo(bool state)
		{
			UiItemOn.SetUIActive(state);
			UiItemOff.SetUIActive(!state);
		}
	}

	private class TodTimeAdjustingClock
	{
		public double StartSecond = -1.0;

		public double ToSecond = -1.0;

		public double DeltaSecond => ToSecond - StartSecond;

		public double DeltaMinute => Math.Floor(ToSecond / 60.0) - Math.Floor(StartSecond / 60.0);

		public double DeltaSecondOneDay => TodDayTime.ConvertToOneDaySecond(DeltaSecond);

		public double DeltaDayOneDay => TodDayTime.ConvertToDay(DeltaSecondOneDay);

		public double ToSecondOneDay => TodDayTime.ConvertToOneDaySecond(ToSecond);

		public double StartSecondOneDay => TodDayTime.ConvertToOneDaySecond(StartSecond);

		public bool IsAdjusting => StartSecond >= 0.0;

		public bool IsTomorrow => ToSecond >= 86400.0;

		public string DayTextId => (int)Math.Floor(ToSecond / 86400.0) switch
		{
			2 => TextConfig.Instance.GetTextContentIdById("TimeOfDayPlusTwoDay"), 
			1 => TextConfig.Instance.GetTextContentIdById("TimeOfDayTomorrow"), 
			_ => TextConfig.Instance.GetTextContentIdById("TimeOfDayToday"), 
		};

		public bool IsAdjustingMoreThanOneDay => DeltaSecond >= 86400.0;

		public bool IsAdjustingMoreThanMinLimit => DeltaMinute >= 30.0;

		public bool IsAdjustingToMaxLimit => DeltaSecond >= 172800.0;

		public void Start()
		{
			StartSecond = TimeOfDayModel.Instance.GameTime.Second;
			ToSecond = StartSecond;
		}

		public void Reset()
		{
			StartSecond = -1.0;
			ToSecond = -1.0;
		}

		public (bool, double) AdjustToSecond(double addSecond, bool isClockwise)
		{
			if (addSecond == 0.0 || double.IsNaN(addSecond))
			{
				return (false, 0.0);
			}
			if (!IsAdjusting)
			{
				return (false, 0.0);
			}
			double num = 0.0;
			if (isClockwise)
			{
				num = ToSecond + addSecond;
				if (num > StartSecond + 172800.0)
				{
					return (false, StartSecond + 172800.0 - ToSecond);
				}
			}
			else
			{
				num = ToSecond - addSecond;
				if (num < StartSecond)
				{
					return (false, ToSecond - StartSecond);
				}
			}
			ToSecond = num;
			return (true, 0.0);
		}

		public void AdjustStartSecond(double second)
		{
			if (second != 0.0 && !double.IsNaN(second) && IsAdjusting)
			{
				StartSecond = second;
				if (StartSecond > ToSecond)
				{
					StartSecond = ToSecond;
				}
			}
		}

		public void DebugPrint()
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("this.StartSecond", StartSecond);
			buffer[1] = ("this.ToSecond", ToSecond);
			instance.Warn((ELogModule)94, (ELogAuthor)16, "TodTimeAdjustingClock", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private readonly Vector FirstDragPoint = Vector.Create();

	private readonly Vector LastDragPoint = Vector.Create();

	private readonly Vector TempVector1 = Vector.Create();

	private readonly Vector TempVector2 = Vector.Create();

	private readonly Vector TempCrossProduct = Vector.Create();

	private readonly Rotator DragPointerRotator = Rotator.Create();

	private readonly Rotator TextureRotator = Rotator.Create(0f, 0f, 180f);

	private readonly Dictionary<ETodDayState, UiItemSwitcher> DayStateUiItemMap = new Dictionary<ETodDayState, UiItemSwitcher>();

	private Vector? DragCenterPoint;

	private TodTimeAdjustingClock? TimeAdjustingClock;

	private TodTimeAdjustingAnimation? TimeAdjustingAnimation;

	private TimerHandle? StartAnimationTimerId;

	private UiCameraHandleData? CameraHandleData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent)),
			(15, typeof(UUIButtonComponent)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIDraggableComponent)),
			(16, typeof(UUITexture)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIText)),
			(22, typeof(UUIInteractionGroup)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickBtnConfirm)),
			(15, new Action(OnClickBtnClose))
		};
	}

	protected override void OnStart()
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		DayStateUiItemMap[ETodDayState.One] = new UiItemSwitcher(GetItem(6), GetItem(7));
		DayStateUiItemMap[ETodDayState.Two] = new UiItemSwitcher(GetItem(8), GetItem(9));
		DayStateUiItemMap[ETodDayState.Three] = new UiItemSwitcher(GetItem(10), GetItem(11));
		DayStateUiItemMap[ETodDayState.Four] = new UiItemSwitcher(GetItem(12), GetItem(13));
		FVector2D uIItemPositionInViewPort = ULGUIBPLibrary.GetUIItemPositionInViewPort((UObject)(object)GlobalData.World, GetItem(17), false);
		DragCenterPoint = Vector.Create((double)uIItemPositionInViewPort.X, (double)uIItemPositionInViewPort.Y, 0.0);
		TimeAdjustingClock = new TodTimeAdjustingClock();
		TimeAdjustingAnimation = new TodTimeAdjustingAnimation(TimeOfDayConfig.Instance.GetMaxV(), TimeOfDayConfig.Instance.GetA(), OnAnimation, OnAnimationFinished);
		ResetView();
		UpdateTime();
	}

	protected override void OnBeforeDestroy()
	{
		TimeAdjustingClock.Reset();
		TimeAdjustingAnimation.Stop();
		ClearStartAnimationTimer();
	}

	protected override void OnTick(float deltaTime)
	{
		TimeAdjustingAnimation?.Tick(deltaTime);
	}

	protected override void OnAddEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(14);
		draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnClockPointerPressed(eventData);
		}));
		draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnClockPointerDragCallBack(eventData);
		}));
		draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnClockPointerReleaseCallBack(eventData);
		}));
		draggable.OnUIDimensionsChangedCallBack.Bind((Action<bool, bool>)OnUiDimensionsChangedCallBack);
		EventSystem.Instance.Add(EEventName.TodTimeChange, (Action)UpdateTime);
	}

	protected override void OnRemoveEventListener()
	{
		UUIDraggableComponent? draggable = GetDraggable(14);
		((FScriptDelegate)draggable.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggable.OnUIDimensionsChangedCallBack).Unbind();
		EventSystem.Instance.Remove(EEventName.TodTimeChange, (Action)UpdateTime);
	}

	private void ClearStartAnimationTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(StartAnimationTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(StartAnimationTimerId);
		}
		StartAnimationTimerId = null;
	}

	private void ResetView()
	{
		GetTexture(2).SetFillAmount(0f);
		GetTexture(3).SetFillAmount(0f);
		GetItem(18).SetUIActive(true);
		GetItem(19).SetUIActive(true);
		GetItem(23).SetUIActive(true);
		GetItem(24).SetUIActive(true);
		SetBtnConfirmState(state: false);
		GetText(5).ShowTextNew(TimeAdjustingClock.DayTextId);
	}

	private void UpdateTime()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		if (TimeAdjustingClock.IsAdjusting)
		{
			return;
		}
		string hourMinuteString = TimeOfDayModel.Instance.GameTime.HourMinuteString;
		GetText(0).SetText(hourMinuteString, true);
		GetText(4).SetText(hourMinuteString, true);
		ETodDayState dayState = TimeOfDayModel.Instance.GameTime.DayState;
		foreach (KeyValuePair<ETodDayState, UiItemSwitcher> item5 in DayStateUiItemMap)
		{
			item5.Value.SwitchTo(item5.Key == dayState);
		}
		DragPointerRotator.Yaw = (float)GetPointerAngle(TimeOfDayModel.Instance.GameTime.Second);
		UUITexture? texture = GetTexture(16);
		FRotator val = DragPointerRotator.ToUeRotator();
		((UUIItem)texture).SetUIRelativeRotation(ref val);
		UUIItem? item = GetItem(17);
		val = DragPointerRotator.ToUeRotator();
		item.SetUIRelativeRotation(ref val);
		UUIItem? item2 = GetItem(25);
		val = DragPointerRotator.ToUeRotator();
		item2.SetUIRelativeRotation(ref val);
		UUIItem? item3 = GetItem(18);
		val = TextureRotator.ToUeRotator();
		item3.SetUIRelativeRotation(ref val);
		UUIItem? item4 = GetItem(19);
		val = TextureRotator.ToUeRotator();
		item4.SetUIRelativeRotation(ref val);
	}

	private void OnClockPointerPressed(ULGUIPointerEventData eventData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (!TimeAdjustingClock.IsAdjusting)
		{
			TimeAdjustingClock.Start();
			Vector firstDragPoint = FirstDragPoint;
			FVector pointerPosition = eventData.pointerPosition;
			FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
			firstDragPoint.DeepCopy(ref val);
			Vector lastDragPoint = LastDragPoint;
			pointerPosition = eventData.pointerPosition;
			val = FVectorDouble.op_Implicit(ref pointerPosition);
			lastDragPoint.DeepCopy(ref val);
			TextureRotator.Yaw = (float)GetPointerAngle(TimeAdjustingClock.StartSecond);
			UUIItem? item = GetItem(19);
			FRotator val2 = TextureRotator.ToUeRotator();
			item.SetUIRelativeRotation(ref val2);
			UUIItem? item2 = GetItem(18);
			val2 = TextureRotator.ToUeRotator();
			item2.SetUIRelativeRotation(ref val2);
			GetTexture(2).SetFillDirectionFlip(false);
			GetTexture(3).SetFillDirectionFlip(false);
		}
	}

	private void OnClockPointerDragCallBack(ULGUIPointerEventData eventData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (LastDragPoint.IsZero() || FirstDragPoint.IsZero())
		{
			Vector lastDragPoint = LastDragPoint;
			FVector pointerPosition = eventData.pointerPosition;
			FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
			lastDragPoint.DeepCopy(ref val);
			Vector firstDragPoint = FirstDragPoint;
			pointerPosition = eventData.pointerPosition;
			val = FVectorDouble.op_Implicit(ref pointerPosition);
			firstDragPoint.DeepCopy(ref val);
			return;
		}
		Vector val2 = Vector.Create((IVector)(object)eventData.pointerPosition);
		bool isClockwise = JudgePointsClockwise(LastDragPoint, val2);
		double pointsAngle = GetPointsAngle(LastDragPoint, val2);
		double secondByAngle = GetSecondByAngle(pointsAngle);
		(bool, double) tuple = TimeAdjustingClock.AdjustToSecond(secondByAngle, isClockwise);
		if (!tuple.Item1)
		{
			if (tuple.Item2 != 0.0)
			{
				TimeAdjustingClock.AdjustToSecond(tuple.Item2, isClockwise);
				LastDragPoint.DeepCopy(FirstDragPoint);
			}
		}
		else
		{
			LastDragPoint.DeepCopy(val2);
		}
		RefreshAdjustingView();
	}

	private void OnClockPointerReleaseCallBack(ULGUIPointerEventData eventData)
	{
		LastDragPoint.DeepCopy(Vector.ZeroVectorProxy);
		FirstDragPoint.DeepCopy(Vector.ZeroVectorProxy);
	}

	private void OnUiDimensionsChangedCallBack(bool positionChanged, bool sizeChanged)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (sizeChanged)
		{
			FirstDragPoint.DeepCopy(Vector.ZeroVectorProxy);
			LastDragPoint.DeepCopy(Vector.ZeroVectorProxy);
			FVector2D uIItemPositionInViewPort = ULGUIBPLibrary.GetUIItemPositionInViewPort((UObject)(object)GlobalData.World, GetItem(17), false);
			DragCenterPoint = Vector.Create((double)uIItemPositionInViewPort.X, (double)uIItemPositionInViewPort.Y, 0.0);
		}
	}

	private void OnClickBtnConfirm()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		TimeOfDayController.Instance.AdjustTime(TimeAdjustingClock.ToSecond, (SceneDateUpdateReason)2);
		TimeOfDayController.Instance.PauseTime();
		UiLayer.Instance.SetShowNormalMaskLayer(show: true);
		Log.Instance.Info((ELogModule)86, (ELogAuthor)28, "OnClickBtnConfirm:" + ((UnrealUObject)CameraModel.Instance.MainModel.CurrentCameraActor).GetName(), default(ReadOnlySpan<(string, object)>));
		int? intConfig = ConfigCommonParamById.GetIntConfig("TimeCameraSettingName");
		int? intConfig2 = ConfigCommonParamById.GetIntConfig("TimeCameraBlendDataName");
		CameraHandleData = UiCameraModel.Instance.PlayCameraAnimationFromCurrent(intConfig.ToString(), intConfig2.ToString());
		SUiCameraAnimationSettings uiCameraAnimationConfig = UiCameraConfig.Instance.GetUiCameraAnimationConfig(intConfig.ToString());
		ClearStartAnimationTimer();
		StartAnimationTimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			OnAnimationBegin();
			TimeAdjustingAnimation.Play(TimeAdjustingClock.StartSecond, TimeAdjustingClock.ToSecond);
		}), 1000f * uiCameraAnimationConfig.BlendInTime, (Stat)null, (string)null, true, 1f);
	}

	private void OnClickBtnClose()
	{
		CloseMe();
	}

	private void OnAnimationBegin()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		TextureRotator.Yaw = (float)GetPointerAngle(TimeAdjustingClock.ToSecond);
		GetTexture(2).SetFillDirectionFlip(true);
		GetTexture(3).SetFillDirectionFlip(true);
		UUIItem? item = GetItem(18);
		FRotator val = TextureRotator.ToUeRotator();
		item.SetUIRelativeRotation(ref val);
		UUIItem? item2 = GetItem(19);
		val = TextureRotator.ToUeRotator();
		item2.SetUIRelativeRotation(ref val);
		GetItem(23).SetUIActive(false);
		GetItem(24).SetUIActive(false);
	}

	private void OnAnimation(double second)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		TimeAdjustingClock.AdjustStartSecond(second);
		double startSecondOneDay = TimeAdjustingClock.StartSecondOneDay;
		if (TimeAdjustingClock.IsAdjustingMoreThanOneDay)
		{
			GetTexture(2).SetFillAmount(1f);
			double num = (TimeAdjustingClock.IsAdjustingToMaxLimit ? 1.0 : TimeAdjustingClock.DeltaDayOneDay);
			GetTexture(3).SetFillAmount((float)num);
		}
		else
		{
			GetTexture(2).SetFillAmount((float)TimeAdjustingClock.DeltaDayOneDay);
			GetTexture(3).SetFillAmount(0f);
		}
		ETodDayState eTodDayState = TodDayTime.ConvertToDayState(startSecondOneDay);
		foreach (KeyValuePair<ETodDayState, UiItemSwitcher> item in DayStateUiItemMap)
		{
			item.Value.SwitchTo(item.Key == eTodDayState);
		}
		DragPointerRotator.Yaw = (float)GetPointerAngle(startSecondOneDay);
		UUITexture? texture = GetTexture(16);
		FRotator val = DragPointerRotator.ToUeRotator();
		((UUIItem)texture).SetUIRelativeRotation(ref val);
		GetText(0).SetText(TodDayTime.ConvertToHourMinuteString(startSecondOneDay), true);
		TimeOfDayController.Instance.SyncGlobalGameTime(TodDayTime.ConvertToOneDaySecond(second));
	}

	private void OnAnimationFinished()
	{
		UiLayer.Instance.SetShowNormalMaskLayer(show: false);
		int? intConfig = ConfigCommonParamById.GetIntConfig("TimeCameraBlendDataName");
		UiCameraModel.Instance.PlayCameraAnimationFromCurrent(CameraHandleData.GetHandleName(), intConfig.ToString());
		TimeOfDayController.Instance.ResumeTimeScale();
		TimeAdjustingClock.Reset();
		ResetView();
	}

	private void RefreshAdjustingView()
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (TimeAdjustingClock.IsAdjustingMoreThanOneDay)
		{
			GetTexture(2).SetFillAmount(1f);
			double num = (TimeAdjustingClock.IsAdjustingToMaxLimit ? 1.0 : TimeAdjustingClock.DeltaDayOneDay);
			GetTexture(3).SetFillAmount((float)num);
		}
		else
		{
			GetTexture(2).SetFillAmount((float)TimeAdjustingClock.DeltaDayOneDay);
			GetTexture(3).SetFillAmount(0f);
		}
		GetText(5).ShowTextNew(TimeAdjustingClock.DayTextId);
		SetBtnConfirmState(TimeAdjustingClock.IsAdjustingMoreThanMinLimit);
		DragPointerRotator.Yaw = (float)GetPointerAngle(TimeAdjustingClock.ToSecondOneDay);
		UUIItem? item = GetItem(17);
		FRotator val = DragPointerRotator.ToUeRotator();
		item.SetUIRelativeRotation(ref val);
		UUIItem? item2 = GetItem(25);
		val = DragPointerRotator.ToUeRotator();
		item2.SetUIRelativeRotation(ref val);
		GetText(4).SetText(TodDayTime.ConvertToHourMinuteString(TimeAdjustingClock.ToSecondOneDay), true);
	}

	private void SetBtnConfirmState(bool state)
	{
		GetInteractionGroup(22).SetInteractable(state);
		string id = (state ? "TimeOfDayConfirmTextOn" : "TimeOfDayConfirmTextOff");
		GetText(21).ShowTextNew(TextConfig.Instance.GetTextContentIdById(id));
	}

	private double GetPointerAngle(double second)
	{
		return (0.0 - TodDayTime.ConvertToOneDaySecond(second) / 86400.0) * 360.0;
	}

	private double GetSecondByAngle(double angle)
	{
		return angle / 360.0 * 86400.0;
	}

	private double GetPointsAngle(Vector point1, Vector point2)
	{
		point1.Subtraction(DragCenterPoint, TempVector1);
		point2.Subtraction(DragCenterPoint, TempVector2);
		double num = Math.Acos(TempVector1.CosineAngle2D(TempVector2, 9.999999747378752E-05)) * 57.295780181884766;
		if (point1.X < 0.0)
		{
			num = 360.0 - num;
		}
		return num;
	}

	private bool JudgePointsClockwise(Vector from, Vector to)
	{
		from.Subtraction(DragCenterPoint, TempVector1);
		to.Subtraction(DragCenterPoint, TempVector2);
		Vector.CrossProduct(TempVector1, TempVector2, TempCrossProduct);
		return TempCrossProduct.Z > 0.0;
	}
}
