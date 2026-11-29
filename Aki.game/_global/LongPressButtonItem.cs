using System;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LongPressButtonItem
{
	public enum ELongPressConfigId
	{
		LongPressOne = 1,
		LongPressSecond,
		LongPressThird,
		LongPressFourth
	}

	private OneOf<UUIButtonComponent, UUIExtendToggle> LongPressComponent;

	private Nullable Config;

	private bool IsPress;

	private int TickId = -1;

	private float PressTime;

	private float TickTime;

	private float AudioTickTime;

	private bool IsInFirstStage;

	public string? OverriddenLongPressAudioEvent;

	public bool ShouldPlayLongPressSound;

	private Action<bool>? PointClickAction;

	private Action? OnPressCallback;

	private Action? OnReleaseCallback;

	private Action? OnCancelCallback;

	private Func<bool>? TickConditionDelegate;

	private readonly Vector FirstPointDownPos = Vector.Create();

	private readonly Vector SubVector = Vector.Create();

	private string? ComponentName;

	private const int DRAG_TOLERANCE = 200;

	private const int ONE_SECOND_TO_MILLISECOND = 1000;

	private const string LONG_PRESS_AUDIO_EVENT = "play_ui_com_slider_tick";

	public LongPressButtonItem(Nullable longPressComponent = null, ELongPressConfigId? configId = null, Action<bool> pointClickAction = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (longPressComponent.HasValue)
		{
			Initialize(longPressComponent.Value, pointClickAction);
		}
		if (configId.HasValue)
		{
			Activate(configId.Value);
		}
	}

	public void Initialize(OneOf<UUIButtonComponent, UUIExtendToggle> longPressComponent, Action<bool>? pointClickAction = null, Action? onPressCallback = null, Action? onReleaseCallback = null, Action? onCancelCallback = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		LongPressComponent = longPressComponent;
		if (LongPressComponent.IsT1)
		{
			UUIButtonComponent asT = LongPressComponent.AsT1;
			asT.OnPointDownCallBack.Bind((Action)(() =>
			{
				IsInFirstStage = true;
				IsPress = true;
				FirstPointDownPos.DeepCopy((IVector)(object)LguiEventSystemManager.Instance.GetPointerEventDataPosition(0));
				OnPressCallback?.Invoke();
			}));
			asT.OnPointCancelCallBack.Bind((Action)(() =>
			{
				IsPress = false;
				PressTime = 0f;
				TickTime = 0f;
				OnCancelCallback?.Invoke();
			}));
			asT.OnPointUpCallBack.Bind((Action)(() =>
			{
				IsPress = false;
				OnReleaseCallback?.Invoke();
			}));
			((UUISelectableComponent)asT).OnSelfInteractiveChanged.Bind((Action<bool>)InteractiveChangeEvent);
		}
		else if (LongPressComponent.IsT2)
		{
			UUIExtendToggle asT2 = LongPressComponent.AsT2;
			asT2.OnPointDownCallBack.Bind((Action<EToggleState>)((EToggleState _) =>
			{
				IsInFirstStage = true;
				IsPress = true;
				FirstPointDownPos.DeepCopy((IVector)(object)LguiEventSystemManager.Instance.GetPointerEventDataPosition(0));
				OnPressCallback?.Invoke();
			}));
			asT2.OnPointCancelCallBack.Bind((Action<EToggleState>)((EToggleState _) =>
			{
				IsPress = false;
				PressTime = 0f;
				TickTime = 0f;
				OnCancelCallback?.Invoke();
			}));
			asT2.OnPointUpCallBack.Bind((Action<EToggleState>)((EToggleState _) =>
			{
				IsPress = false;
				OnReleaseCallback?.Invoke();
			}));
			((UUISelectableComponent)asT2).OnSelfInteractiveChanged.Bind((Action<bool>)InteractiveChangeEvent);
		}
		PointClickAction = pointClickAction;
		OnPressCallback = onPressCallback;
		OnReleaseCallback = onReleaseCallback;
		OnCancelCallback = onCancelCallback;
		BindAudioEvent();
	}

	public void Activate(ELongPressConfigId configId)
	{
		Config = CommonConfig.Instance.GetLongPressConfig((int)configId);
		TickId = TickSystem.Instance.Add((Action<float>)Tick, "LongPressComponent", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
		IsPress = false;
	}

	public void Deactivate()
	{
		IsPress = false;
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}

	public bool IsActivate()
	{
		if (TickId != -1)
		{
			return TickSystem.Instance.Has(TickId);
		}
		return false;
	}

	private void InteractiveChangeEvent(bool selfInteractive)
	{
		if (!selfInteractive)
		{
			IsPress = false;
		}
	}

	private void BindAudioEvent()
	{
		if (LongPressComponent.HasValue)
		{
			object componentName;
			if (!LongPressComponent.IsT1)
			{
				AActor owner = ((UActorComponent)LongPressComponent.AsT2).GetOwner();
				componentName = ((owner != null) ? ((UnrealUObject)owner).GetName() : null);
			}
			else
			{
				AActor owner2 = ((UActorComponent)LongPressComponent.AsT1).GetOwner();
				componentName = ((owner2 != null) ? ((UnrealUObject)owner2).GetName() : null);
			}
			ComponentName = (string?)componentName;
			UiComponentUtil.BindAudioEvent((UUISelectableComponent)(LongPressComponent.IsT1 ? ((object)LongPressComponent.AsT1) : ((object)LongPressComponent.AsT2)));
		}
	}

	private void StopAudioEvent()
	{
		if (!StringUtils.IsBlank(ComponentName))
		{
			UiComponentUtil.UnBindAudioEventByName(ComponentName);
		}
	}

	private bool CheckTickCondition()
	{
		return TickConditionDelegate?.Invoke() ?? true;
	}

	private bool CheckDragging()
	{
		SubVector.DeepCopy((IVector)(object)LguiEventSystemManager.Instance.GetPointerEventDataPosition(0));
		FirstPointDownPos.Subtraction(SubVector, SubVector);
		return SubVector.SizeSquared() >= 40000.0;
	}

	private void Tick(float delta)
	{
		if (!TickPreEnterLongPress(delta))
		{
			TickLongPressAction(delta);
			TickAudioEvent(delta);
		}
	}

	private bool TickPreEnterLongPress(float delta)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		LongPressConfig valueOrDefault;
		if (!IsPress)
		{
			float pressTime = PressTime;
			ref Nullable config = ref Config;
			int? num;
			if (!config.HasValue)
			{
				num = null;
			}
			else
			{
				valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.PressTime(0);
			}
			if (pressTime < (float?)num && PressTime > 0f)
			{
				PointClickAction?.Invoke(obj: true);
			}
			PressTime = 0f;
			TickTime = 0f;
			AudioTickTime = 0f;
			return true;
		}
		if (!CheckTickCondition())
		{
			PressTime = 1f;
			return true;
		}
		if (CheckDragging())
		{
			IsPress = false;
			PressTime = 0f;
			TickTime = 0f;
			AudioTickTime = 0f;
			return true;
		}
		PressTime += delta;
		float pressTime2 = PressTime;
		ref Nullable config2 = ref Config;
		int? num2;
		if (!config2.HasValue)
		{
			num2 = null;
		}
		else
		{
			valueOrDefault = config2.GetValueOrDefault();
			num2 = valueOrDefault.PressTime(0);
		}
		if (pressTime2 < (float?)num2)
		{
			return true;
		}
		if (IsInFirstStage)
		{
			IsInFirstStage = false;
			PointClickAction?.Invoke(obj: true);
			return true;
		}
		return false;
	}

	private void TickLongPressAction(float delta)
	{
		TickTime += delta;
		int triggerTime = GetTriggerTime();
		if (!(TickTime < (float)triggerTime))
		{
			TickTime -= triggerTime;
			PointClickAction?.Invoke(obj: false);
		}
	}

	private void TickAudioEvent(float delta)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (ShouldPlayLongPressSound)
		{
			AudioTickTime += delta;
			int triggerTime = GetTriggerTime();
			ref Nullable config = ref Config;
			int val;
			if (!config.HasValue)
			{
				val = 0;
			}
			else
			{
				LongPressConfig valueOrDefault = config.GetValueOrDefault();
				val = valueOrDefault.AudioIntervalLimit;
			}
			int num = Math.Max(triggerTime, val);
			if (AudioTickTime >= (float)num)
			{
				AudioSystem.Instance.PostEvent(OverriddenLongPressAudioEvent ?? "play_ui_com_slider_tick");
				AudioTickTime -= num;
			}
		}
	}

	private int GetTriggerTime()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			return 0;
		}
		ref Nullable config = ref Config;
		int num;
		LongPressConfig valueOrDefault;
		if (!config.HasValue)
		{
			num = 1;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.PressTimeLength;
		}
		int num2 = num;
		for (int i = 1; i < num2; i++)
		{
			float pressTime = PressTime;
			ref Nullable config2 = ref Config;
			int? num3;
			if (!config2.HasValue)
			{
				num3 = null;
			}
			else
			{
				valueOrDefault = config2.GetValueOrDefault();
				num3 = valueOrDefault.PressTime(i);
			}
			if (pressTime < (float?)num3)
			{
				ref Nullable config3 = ref Config;
				int num4;
				if (!config3.HasValue)
				{
					num4 = 1;
				}
				else
				{
					valueOrDefault = config3.GetValueOrDefault();
					num4 = valueOrDefault.TriggerTime(i - 1);
				}
				int num5 = num4;
				return 1000 / num5;
			}
		}
		ref Nullable config4 = ref Config;
		int num6;
		if (!config4.HasValue)
		{
			num6 = 1;
		}
		else
		{
			valueOrDefault = config4.GetValueOrDefault();
			num6 = valueOrDefault.TriggerTime(num2 - 1);
		}
		int num7 = num6;
		return 1000 / num7;
	}

	public void SetTickConditionDelegate(Func<bool> @delegate)
	{
		TickConditionDelegate = @delegate;
	}

	public void SetInteractive(bool value)
	{
		if (LongPressComponent.HasValue)
		{
			UUISelectableComponent? selectableComp = GetSelectableComp();
			if (selectableComp != null)
			{
				selectableComp.SetSelfInteractive(value);
			}
		}
	}

	public void SetActive(bool value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!LongPressComponent.HasValue)
		{
			return;
		}
		UUISelectableComponent? selectableComp = GetSelectableComp();
		if (selectableComp != null)
		{
			UUIItem val = ((ULGUIBehaviour)selectableComp).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(value);
			}
		}
	}

	public void Clear()
	{
		Deactivate();
		if (LongPressComponent.HasValue)
		{
			if (LongPressComponent.IsT1)
			{
				UUIButtonComponent asT = LongPressComponent.AsT1;
				((FScriptDelegate)asT.OnPointDownCallBack).Unbind();
				((FScriptDelegate)asT.OnPointCancelCallBack).Unbind();
				((FScriptDelegate)asT.OnPointUpCallBack).Unbind();
				((FScriptDelegate)((UUISelectableComponent)asT).OnSelfInteractiveChanged).Unbind();
			}
			else if (LongPressComponent.IsT2)
			{
				UUIExtendToggle asT2 = LongPressComponent.AsT2;
				((FScriptDelegate)asT2.OnPointDownCallBack).Unbind();
				((FScriptDelegate)asT2.OnPointCancelCallBack).Unbind();
				((FScriptDelegate)asT2.OnPointUpCallBack).Unbind();
				((FScriptDelegate)((UUISelectableComponent)asT2).OnSelfInteractiveChanged).Unbind();
			}
		}
		StopAudioEvent();
		LongPressComponent.Clear();
		PointClickAction = null;
		OnPressCallback = null;
		OnReleaseCallback = null;
	}

	private UUISelectableComponent? GetSelectableComp()
	{
		if (!LongPressComponent.HasValue)
		{
			return null;
		}
		if (LongPressComponent.IsT1)
		{
			return (UUISelectableComponent?)(object)LongPressComponent.AsT1;
		}
		if (LongPressComponent.IsT2)
		{
			return (UUISelectableComponent?)(object)LongPressComponent.AsT2;
		}
		return null;
	}
}
