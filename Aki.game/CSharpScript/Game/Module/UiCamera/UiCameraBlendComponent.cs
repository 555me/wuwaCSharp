using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraBlendComponent : UiCameraComponent
{
	private float Duration;

	private float Elapsed;

	private UCurveFloat? Curve;

	private UCurveFloat? CommonCurve;

	private readonly Dictionary<EUiCameraAnimationAttributeType, UCurveFloat> AttributeCurves = new Dictionary<EUiCameraAnimationAttributeType, UCurveFloat>();

	private Action<bool>? FinishedCallback;

	private bool PendingBlend;

	private bool BlendAll;

	private bool BlendArmLength;

	private bool BlendArmRotationPitch;

	private bool BlendArmRotationYaw;

	private bool BlendArmRotationRoll;

	private bool Initialized;

	private bool UseAttributeCurves;

	private int CurveLoadOperationId;

	private int AppliedLogicStateVersion = -1;

	private int OutputVersion;

	private FVectorDouble StartLocation;

	private FRotator StartRotation;

	private float StartArmLength;

	private FVectorDouble StartArmOffsetLocation;

	private FRotator StartArmOffsetRotation;

	private float StartFieldOfView;

	private float StartFocalDistance;

	private float StartAperture;

	private float StartFocalRegion;

	private float StartPostProcessBlendWeight;

	public FVectorDouble CurrentLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FRotator CurrentRotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float CurrentArmLength { get; private set; }

	public FVectorDouble CurrentArmOffsetLocation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public FRotator CurrentArmOffsetRotation
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public bool CurrentArmCollisionTest { get; private set; }

	public float CurrentFieldOfView { get; private set; }

	public float CurrentFocalDistance { get; private set; }

	public float CurrentAperture { get; private set; }

	public float CurrentFocalRegion { get; private set; }

	public float CurrentPostProcessBlendWeight { get; private set; }

	public bool IsBlending { get; private set; }

	public int GetOutputVersion()
	{
		return OutputVersion;
	}

	public void BeginHandleBlend(SUiCameraAnimationBlendSettings settings, Action<bool>? onFinished = null)
	{
		UseAttributeCurves = true;
		PrepareBlend(settings.Time, null, blendAll: true, blendArmLength: true, blendArmRotationPitch: true, blendArmRotationYaw: true, blendArmRotationRoll: true, onFinished);
		LoadBlendCurves(settings);
	}

	public void BeginCameraModeBlend(float duration, Action<bool>? onFinished = null)
	{
		UseAttributeCurves = false;
		PrepareBlend(duration, null, blendAll: false, blendArmLength: false, blendArmRotationPitch: false, blendArmRotationYaw: false, blendArmRotationRoll: false, onFinished);
		StartPreparedBlend();
	}

	public void StartFade(float duration, UCurveFloat curve, bool fadeArmLength = true, bool fadeArmRotationPitch = true, bool fadeArmRotationYaw = true, bool fadeArmRotationRoll = true)
	{
		UseAttributeCurves = false;
		PrepareBlend(duration / (float)TimeUtil.Instance.InverseMillisecond, curve, blendAll: false, fadeArmLength, fadeArmRotationPitch, fadeArmRotationYaw, fadeArmRotationRoll, null);
		StartPreparedBlend();
	}

	public void DoMoveForward(float distance, float duration, UCurveFloat curve)
	{
		UiCameraLogicComponent component = Mode.GetComponent<UiCameraLogicComponent>();
		component.SetArmLength(component.DesiredArmLength - distance);
		StartFade(duration, curve, fadeArmLength: true, fadeArmRotationPitch: false, fadeArmRotationYaw: false, fadeArmRotationRoll: false);
	}

	public void CancelBlend()
	{
		Action<bool> finishedCallback = FinishedCallback;
		FinishedCallback = null;
		bool num = IsBlending || PendingBlend;
		IsBlending = false;
		PendingBlend = false;
		Duration = 0f;
		Elapsed = 0f;
		Curve = null;
		CommonCurve = null;
		AttributeCurves.Clear();
		CurveLoadOperationId++;
		UseAttributeCurves = false;
		SetModeBlendBlocked(blocked: false);
		if (num)
		{
			finishedCallback?.Invoke(obj: false);
		}
	}

	public void SnapToDesired()
	{
		CancelBlend();
		CopyDesired(Mode.GetComponent<UiCameraLogicComponent>());
		Initialized = true;
	}

	public override void Apply(UiCameraHandleData data)
	{
		UiCameraLogicComponent component = Mode.GetComponent<UiCameraLogicComponent>();
		if (!Initialized)
		{
			CopyDesired(component);
			Initialized = true;
			PendingBlend = false;
		}
		else if (!PendingBlend || Duration <= 0f)
		{
			if (IsBlending)
			{
				CancelBlend();
			}
			CopyDesired(component);
			PendingBlend = false;
		}
		else
		{
			StartPreparedBlend();
		}
	}

	public override void Tick(float deltaTime)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		UiCameraLogicComponent component = Mode.GetComponent<UiCameraLogicComponent>();
		if (!IsBlending)
		{
			if (Initialized && AppliedLogicStateVersion != component.GetStateVersion())
			{
				CopyDesired(component);
			}
			return;
		}
		Elapsed = MathF.Min(Elapsed + deltaTime, Duration);
		float alpha = GetAlpha();
		if (BlendAll)
		{
			CurrentLocation = UKismetMathLibrary.D_VLerp(StartLocation, component.DesiredLocation, (double)GetAttributeAlpha(EUiCameraAnimationAttributeType.Location, alpha));
			CurrentArmOffsetLocation = UKismetMathLibrary.D_VLerp(StartArmOffsetLocation, component.DesiredArmOffsetLocation, (double)GetAttributeAlpha(EUiCameraAnimationAttributeType.ArmOffsetLocation, alpha));
			CurrentFieldOfView = Lerp(StartFieldOfView, component.DesiredFieldOfView, GetAttributeAlpha(EUiCameraAnimationAttributeType.CameraFieldOfView, alpha));
			CurrentFocalDistance = Lerp(StartFocalDistance, component.DesiredFocalDistance, GetAttributeAlpha(EUiCameraAnimationAttributeType.FocalDistance, alpha));
			CurrentAperture = Lerp(StartAperture, component.DesiredAperture, GetAttributeAlpha(EUiCameraAnimationAttributeType.Aperture, alpha));
			CurrentFocalRegion = Lerp(StartFocalRegion, component.DesiredFocalRegion, GetAttributeAlpha(EUiCameraAnimationAttributeType.EUiCameraAnimationAttributeType_MAX, alpha));
			CurrentPostProcessBlendWeight = Lerp(StartPostProcessBlendWeight, component.DesiredPostProcessBlendWeight, GetAttributeAlpha(EUiCameraAnimationAttributeType.PostProcessBlendWeight, alpha));
		}
		CurrentArmLength = ((BlendAll || BlendArmLength) ? Lerp(StartArmLength, component.DesiredArmLength, GetAttributeAlpha(EUiCameraAnimationAttributeType.ArmLength, alpha)) : component.DesiredArmLength);
		CurrentRotation = (BlendAll ? UKismetMathLibrary.RLerp(StartRotation, component.DesiredRotation, GetAttributeAlpha(EUiCameraAnimationAttributeType.Rotation, alpha), true) : component.DesiredRotation);
		CurrentArmOffsetRotation = (BlendAll ? UKismetMathLibrary.RLerp(StartArmOffsetRotation, component.DesiredArmOffsetRotation, GetAttributeAlpha(EUiCameraAnimationAttributeType.ArmOffsetRotation, alpha), true) : LerpArmRotation(StartArmOffsetRotation, component.DesiredArmOffsetRotation, alpha, BlendArmRotationPitch, BlendArmRotationYaw, BlendArmRotationRoll));
		CurrentArmCollisionTest = component.DesiredArmCollisionTest;
		AppliedLogicStateVersion = component.GetStateVersion();
		OutputVersion++;
		if (Elapsed >= Duration)
		{
			CopyDesired(component);
			FinishBlend();
		}
	}

	public override void Clear()
	{
		CancelBlend();
		Initialized = false;
		AppliedLogicStateVersion = -1;
		OutputVersion = 0;
	}

	private void PrepareBlend(float duration, UCurveFloat? curve, bool blendAll, bool blendArmLength, bool blendArmRotationPitch, bool blendArmRotationYaw, bool blendArmRotationRoll, Action<bool>? onFinished)
	{
		Duration = MathF.Max(duration, 0f);
		Curve = curve;
		BlendAll = blendAll;
		BlendArmLength = blendArmLength;
		BlendArmRotationPitch = blendArmRotationPitch;
		BlendArmRotationYaw = blendArmRotationYaw;
		BlendArmRotationRoll = blendArmRotationRoll;
		FinishedCallback = onFinished;
		PendingBlend = Duration > 0f;
	}

	private void CaptureStart()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		StartLocation = CurrentLocation;
		StartRotation = CurrentRotation;
		StartArmLength = CurrentArmLength;
		StartArmOffsetLocation = CurrentArmOffsetLocation;
		StartArmOffsetRotation = CurrentArmOffsetRotation;
		StartFieldOfView = CurrentFieldOfView;
		StartFocalDistance = CurrentFocalDistance;
		StartAperture = CurrentAperture;
		StartFocalRegion = CurrentFocalRegion;
		StartPostProcessBlendWeight = CurrentPostProcessBlendWeight;
	}

	private void StartPreparedBlend()
	{
		UiCameraLogicComponent component = Mode.GetComponent<UiCameraLogicComponent>();
		if (Duration <= 0f)
		{
			CopyDesired(component);
			PendingBlend = false;
			FinishBlend();
		}
		else
		{
			CaptureStart();
			Elapsed = 0f;
			IsBlending = true;
			PendingBlend = false;
			SetModeBlendBlocked(blocked: true);
		}
	}

	private void CopyDesired(UiCameraLogicComponent logic)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		CurrentLocation = logic.DesiredLocation;
		CurrentRotation = logic.DesiredRotation;
		CurrentArmLength = logic.DesiredArmLength;
		CurrentArmOffsetLocation = logic.DesiredArmOffsetLocation;
		CurrentArmOffsetRotation = logic.DesiredArmOffsetRotation;
		CurrentArmCollisionTest = logic.DesiredArmCollisionTest;
		CurrentFieldOfView = logic.DesiredFieldOfView;
		CurrentFocalDistance = logic.DesiredFocalDistance;
		CurrentAperture = logic.DesiredAperture;
		CurrentFocalRegion = logic.DesiredFocalRegion;
		CurrentPostProcessBlendWeight = logic.DesiredPostProcessBlendWeight;
		AppliedLogicStateVersion = logic.GetStateVersion();
		OutputVersion++;
	}

	private void FinishBlend()
	{
		Action<bool>? finishedCallback = FinishedCallback;
		FinishedCallback = null;
		IsBlending = false;
		Duration = 0f;
		Elapsed = 0f;
		Curve = null;
		CommonCurve = null;
		AttributeCurves.Clear();
		CurveLoadOperationId++;
		UseAttributeCurves = false;
		SetModeBlendBlocked(blocked: false);
		finishedCallback?.Invoke(obj: true);
	}

	private void SetModeBlendBlocked(bool blocked)
	{
		if (Mode is UiCameraNormalMode uiCameraNormalMode)
		{
			uiCameraNormalMode.SetInputBlocked(EUiCameraInputBlockReason.Blend, blocked);
		}
	}

	private float GetAlpha()
	{
		float num = ((Duration > 0f) ? (Elapsed / Duration) : 1f);
		UCurveFloat? curve = Curve;
		if (curve != null && ((UnrealObject)curve).IsValid())
		{
			num = Curve.GetFloatValue(num);
		}
		return MathUtils.Instance.Clamp(num, 0f, 1f);
	}

	private float GetAttributeAlpha(EUiCameraAnimationAttributeType attributeType, float defaultAlpha)
	{
		UCurveFloat val = (UCurveFloat)(AttributeCurves.TryGetValue(attributeType, out UCurveFloat value) ? ((object)value) : ((object)CommonCurve));
		if (val != null && ((UnrealObject)val).IsValid())
		{
			return MathUtils.Instance.Clamp(val.GetFloatValue(Elapsed), 0f, 1f);
		}
		if (!UseAttributeCurves)
		{
			return defaultAlpha;
		}
		return 0f;
	}

	private void LoadBlendCurves(SUiCameraAnimationBlendSettings settings)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		int operationId = ++CurveLoadOperationId;
		LoadCurve(settings.CommonCurve, (UCurveFloat curve) =>
		{
			CommonCurve = curve;
		}, operationId);
		Enumerator<TEnumAsByte<EUiCameraAnimationAttributeType>, TSoftObjectPtr<UCurveFloat>> enumerator = settings.CurveMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val3, curveReference) = enumerator.Current;
				EUiCameraAnimationAttributeType attributeType = (EUiCameraAnimationAttributeType)TEnumAsByte<EUiCameraAnimationAttributeType>.op_Implicit(val3);
				LoadCurve(curveReference, (UCurveFloat curve) =>
				{
					AttributeCurves[attributeType] = curve;
				}, operationId);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void LoadCurve(TSoftObjectPtr<UCurveFloat> curveReference, Action<UCurveFloat> onLoaded, int operationId)
	{
		TSoftObjectPtr<UObject> val = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)curveReference);
		if (!UKismetSystemLibrary.IsValidSoftObjectReference(ref val))
		{
			return;
		}
		string text = ((FSoftObjectPtr)curveReference).ToAssetPathName();
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<UCurveFloat>(text, (Action<UCurveFloat, string>)((UCurveFloat? curve, string _) =>
		{
			if (operationId == CurveLoadOperationId && curve != null)
			{
				onLoaded(curve);
			}
		}), 100, "Ui.UiCamera");
	}

	private static float Lerp(float from, float to, float alpha)
	{
		return from + (to - from) * alpha;
	}

	private static FRotator LerpArmRotation(FRotator from, FRotator to, float alpha, bool pitch, bool yaw, bool roll)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		return new FRotator(pitch ? Lerp(from.Pitch, to.Pitch, alpha) : to.Pitch, yaw ? Lerp(from.Yaw, to.Yaw, alpha) : to.Yaw, roll ? Lerp(from.Roll, to.Roll, alpha) : to.Roll);
	}
}
