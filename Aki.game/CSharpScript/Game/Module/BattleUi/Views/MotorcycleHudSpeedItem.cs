using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleHudSpeedItem : UiPanelBase
{
	private enum EChildType
	{
		BarTexture,
		ArrowTexture,
		BarPointTexture,
		NumText,
		NumTextStroke,
		NumTextGlow,
		SpeedItem,
		AngleItem,
		AngleTexture
	}

	private enum EAlphaState
	{
		Normal,
		Transparent
	}

	private enum ENodeAlphaState
	{
		Speed,
		Angle
	}

	private const float ALPHA_TARGET_VALUE = 0.2f;

	private const float ALPHA_CHANGE_DURATION = 300f;

	public bool IsLeft;

	private readonly MotorcyclePercentMachine SpeedMachine = new MotorcyclePercentMachine();

	private UUITexture? BarTexture;

	private UUITexture? ArrowTexture;

	private UUITexture? BarPointTexture;

	private UUIArtText? NumText;

	private UUIArtText? NumTextStroke;

	private UUIArtText? NumTextGlow;

	private UUITexture? AngleTexture;

	private UUIItem? SpeedItem;

	private UUIItem? AngleItem;

	private float MaxSpeed;

	private float StartYaw = 30f;

	private float EndYaw = 175f;

	private MotorcyclePercentMachine RootAlphaMachine = new MotorcyclePercentMachine();

	private EAlphaState RootAlphaState;

	private MotorcyclePercentMachine NodeAlphaMachine = new MotorcyclePercentMachine();

	private ENodeAlphaState NodeAlphaState;

	private UCurveFloat? AngleScaleCurve;

	private bool IsVehicleSoar;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
		if (IsLeft)
		{
			ComponentRegisterInfos.Add((3, typeof(UUIArtText)));
			ComponentRegisterInfos.Add((4, typeof(UUIArtText)));
			ComponentRegisterInfos.Add((5, typeof(UUIArtText)));
		}
		else
		{
			ComponentRegisterInfos.Add((6, typeof(UUIItem)));
			ComponentRegisterInfos.Add((7, typeof(UUIItem)));
			ComponentRegisterInfos.Add((8, typeof(UUITexture)));
		}
	}

	protected override void OnStart()
	{
		BarTexture = GetTexture(0);
		ArrowTexture = GetTexture(1);
		BarPointTexture = GetTexture(2);
		if (IsLeft)
		{
			NumText = GetArtText(3);
			NumTextStroke = GetArtText(4);
			NumTextGlow = GetArtText(5);
			((UUIItem)ArrowTexture).SetUIActive(false);
		}
		else
		{
			SpeedItem = GetItem(6);
			AngleItem = GetItem(7);
			AngleTexture = GetTexture(8);
			SpeedItem.SetUIActive(true);
			AngleItem.SetUIActive(false);
			bool flag = UiManager.Instance.IsViewShow(EUiViewName.InteractionHintView);
			SetRootAlphaState(flag ? EAlphaState.Transparent : EAlphaState.Normal, force: true);
			NodeAlphaMachine.Duration = ConfigCommonParamById.GetFloatConfig("MotorHudSoarRightNodeAlphaDuration").Value;
			SetNodeAlphaState(ENodeAlphaState.Speed, force: true);
			LoadResource();
		}
		SpeedMachine.Init(0f);
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("MotorHudPointerYawRange");
		if (floatArrayConfig != null && floatArrayConfig.Count > 1)
		{
			StartYaw = floatArrayConfig[0];
			EndYaw = floatArrayConfig[1];
		}
		OnSpeedUpdate(0f);
	}

	private void LoadResource()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("MotorHudSoarAngleScaleCurve");
		ResourceSystem.Instance.LoadAsync<UCurveFloat>(stringConfig, (Action<UCurveFloat, string>)((UCurveFloat? res, string _) =>
		{
			AngleScaleCurve = res;
		}), 100, "js_undefined");
	}

	protected override void OnBeforeShowImplement()
	{
		if (!IsLeft)
		{
			EventSystem.Instance.Add(EEventName.OnInteractViewVisibleChanged, (Delegate)new Action<bool>(OnInteractViewVisibleChanged));
		}
	}

	protected override void OnAfterHideImplement()
	{
		if (!IsLeft)
		{
			EventSystem.Instance.Remove(EEventName.OnInteractViewVisibleChanged, (Delegate)new Action<bool>(OnInteractViewVisibleChanged));
		}
	}

	public void SetSoarMode(bool vehicleSoar)
	{
		if (!IsLeft && IsVehicleSoar != vehicleSoar)
		{
			IsVehicleSoar = vehicleSoar;
			SpeedItem.SetUIActive(true);
			AngleItem.SetUIActive(true);
			SetNodeAlphaState(vehicleSoar ? ENodeAlphaState.Angle : ENodeAlphaState.Speed);
		}
	}

	public void SetSpeed(float speed, float maxSpeed)
	{
		MaxSpeed = maxSpeed;
		SpeedMachine.SetTargetPercent(speed);
	}

	private void OnSpeedUpdate(float speed)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		float num = ((MaxSpeed > 0f) ? Math.Min(1f, speed / MaxSpeed) : 0f);
		if (!IsLeft && IsVehicleSoar && AngleScaleCurve != null)
		{
			num = AngleScaleCurve.GetFloatValue(num);
		}
		BarTexture.SetFillAmount(0.33f + num * 0.43f);
		if (!IsLeft && IsVehicleSoar)
		{
			UUITexture? angleTexture = AngleTexture;
			FRotator val = new FRotator
			{
				Yaw = StartYaw + num * (EndYaw - StartYaw)
			};
			((UUIItem)angleTexture).SetUIRelativeRotation(ref val);
		}
		else
		{
			UUITexture? arrowTexture = ArrowTexture;
			FRotator val = new FRotator
			{
				Yaw = StartYaw + num * (EndYaw - StartYaw)
			};
			((UUIItem)arrowTexture).SetUIRelativeRotation(ref val);
		}
		BarPointTexture.SetFillAmount(num);
		if (IsLeft)
		{
			string text = ((int)(speed * 0.036f)).ToString();
			NumText.SetText(text);
			UUIArtText? numTextStroke = NumTextStroke;
			if (numTextStroke != null)
			{
				numTextStroke.SetText(text);
			}
			UUIArtText? numTextGlow = NumTextGlow;
			if (numTextGlow != null)
			{
				numTextGlow.SetText(text);
			}
		}
	}

	public void Tick(float delta)
	{
		if (SpeedMachine.Update(delta))
		{
			OnSpeedUpdate(SpeedMachine.GetCurPercent());
		}
		if (!IsLeft)
		{
			if (RootAlphaMachine.Update(delta))
			{
				GetRootItem().SetAlpha(RootAlphaMachine.GetCurPercent());
			}
			if (NodeAlphaMachine.Update(delta))
			{
				UpdateNodeAlpha(NodeAlphaMachine.GetCurPercent());
			}
		}
	}

	private void OnInteractViewVisibleChanged(bool visible)
	{
		SetRootAlphaState(visible ? EAlphaState.Transparent : EAlphaState.Normal);
	}

	private void SetRootAlphaState(EAlphaState state, bool force = false)
	{
		if (state != RootAlphaState || force)
		{
			RootAlphaState = state;
			float num = ((state == EAlphaState.Normal) ? 1f : 0.2f);
			if (!force)
			{
				RootAlphaMachine.SetTargetPercent(num);
				return;
			}
			RootAlphaMachine.Init(num, 300f);
			GetRootItem().SetAlpha(num);
		}
	}

	private void SetNodeAlphaState(ENodeAlphaState state, bool force = false)
	{
		if (state != NodeAlphaState || force)
		{
			NodeAlphaState = state;
			int num = ((state != ENodeAlphaState.Speed) ? 1 : 0);
			if (!force)
			{
				NodeAlphaMachine.SetTargetPercent(num);
				return;
			}
			NodeAlphaMachine.Init(num);
			UpdateNodeAlpha(num);
		}
	}

	private void UpdateNodeAlpha(float a)
	{
		SpeedItem.SetAlpha(MathUtils.Instance.Lerp(1f, 0f, a * 2f));
		AngleItem.SetAlpha(MathUtils.Instance.Lerp(0f, 1f, a * 2f - 1f));
	}

	public void SetMainColor(in FLinearColor color)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? barPointTexture = BarPointTexture;
		if (barPointTexture != null)
		{
			((UUIItem)barPointTexture).SetColor(color.ToFColor(true));
		}
	}

	public void SetPointerColor(in FLinearColor color)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? arrowTexture = ArrowTexture;
		if (arrowTexture != null)
		{
			((UUIItem)arrowTexture).SetColor(color.ToFColor(true));
		}
	}

	public void SetNumTextColor(in FLinearColor color)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (IsLeft)
		{
			UUIArtText? numText = NumText;
			if (numText != null)
			{
				((UUIItem)numText).SetColor(color.ToFColor(true));
			}
		}
	}

	public void SetNumTextStrokeColor(in FLinearColor color)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (IsLeft)
		{
			UUIArtText? numTextStroke = NumTextStroke;
			if (numTextStroke != null)
			{
				((UUIItem)numTextStroke).SetColor(color.ToFColor(true));
			}
		}
	}

	public void SetNumTextGlowColor(in FLinearColor color)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (IsLeft)
		{
			UUIArtText? numTextGlow = NumTextGlow;
			if (numTextGlow != null)
			{
				((UUIItem)numTextGlow).SetColor(color.ToFColor(true));
			}
		}
	}
}
