using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class WidgetCameraBlendComponent : EntityComponent
{
	private float BlendTimeToGo;

	private float BlendTime;

	private EViewTargetBlendFunction BlendFunction;

	private EEasingFunc BlendExp;

	private readonly Vector TargetLocation = Vector.Create();

	private Nullable TargetRotation;

	private bool BlendLocation;

	private bool BlendRotation;

	private Nullable PreBlendRotation;

	private Nullable PreBlendLocation;

	private bool IsRelativeLocation;

	private bool IsRelativeRotation;

	private WidgetCameraDisplayComponent? DisplayComponent { get; set; }

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public void SetBlendParams(float blendTime, EViewTargetBlendFunction blendFunction, byte blendExp, bool blendLocation, bool isRelativeLocation, bool overrideLocation, FVectorDouble newLocation, bool blendRotation, bool isRelativeRotation, bool overrideRotation, FRotator newRotation)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		BlendTime = blendTime;
		BlendTimeToGo = blendTime;
		BlendFunction = blendFunction;
		BlendExp = (EEasingFunc)blendExp;
		BlendLocation = blendLocation;
		if (!BlendLocation)
		{
			return;
		}
		IsRelativeLocation = isRelativeLocation;
		BP_CineCamera_C cineCamera = DisplayComponent.CineCamera;
		if (IsRelativeLocation)
		{
			FVectorDouble value = UKismetMathLibrary.Conv_VectorToVectorDouble(((ACameraActor)cineCamera).SceneComponent.RelativeLocation);
			PreBlendLocation = value;
		}
		else
		{
			PreBlendLocation = ((AActor)cineCamera).D_K2_GetActorLocation();
		}
		if (overrideLocation)
		{
			TargetLocation.FromUeVector(ref newLocation);
		}
		else
		{
			Vector targetLocation = TargetLocation;
			FVectorDouble value2 = PreBlendLocation.Value;
			FVectorDouble val = (ref value2) + (ref newLocation);
			targetLocation.FromUeVector(ref val);
		}
		BlendRotation = blendRotation;
		if (!BlendRotation)
		{
			return;
		}
		IsRelativeRotation = isRelativeRotation;
		PreBlendRotation = (IsRelativeRotation ? ((ACameraActor)cineCamera).SceneComponent.RelativeRotation : ((AActor)cineCamera).K2_GetActorRotation());
		if (overrideRotation)
		{
			TargetRotation = newRotation;
			return;
		}
		FRotator val2 = newRotation;
		Nullable preBlendRotation = PreBlendRotation;
		Nullable targetRotation;
		if (!preBlendRotation.HasValue)
		{
			targetRotation = null;
		}
		else
		{
			FRotator valueOrDefault = preBlendRotation.GetValueOrDefault();
			targetRotation = (ref val2) + (ref valueOrDefault);
		}
		TargetRotation = targetRotation;
	}

	protected override bool OnStart()
	{
		DisplayComponent = ((EntityComponent)this).Entity.GetComponent<WidgetCameraDisplayComponent>();
		return ((EntityComponent)DisplayComponent).Valid;
	}

	protected override bool OnEnd()
	{
		DisplayComponent = null;
		return true;
	}

	protected override void OnTick(float deltaSeconds)
	{
		float val = BlendTimeToGo - deltaSeconds;
		float val2 = 0f;
		BlendTimeToGo = Math.Max(val, val2);
		float blendPercent = UpdateBlendPct();
		UpdateLocation(blendPercent);
		UpdateRotation(blendPercent);
	}

	private void UpdateLocation(float blendPercent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!BlendLocation)
		{
			return;
		}
		FVectorDouble val = UKismetMathLibrary.D_VLerp(PreBlendLocation.Value, TargetLocation.ToUeVector(false), (double)blendPercent);
		double num = 0.1;
		BP_CineCamera_C cineCamera = DisplayComponent.CineCamera;
		if (IsRelativeLocation)
		{
			FHitResult val2 = new FHitResult();
			((AActor)cineCamera).D_K2_SetActorRelativeLocation(val, false, ref val2, false);
			if (Vector.Create((IVector)(object)((ACameraActor)cineCamera).SceneComponent.RelativeLocation).Equals(TargetLocation, num))
			{
				BlendLocation = false;
			}
		}
		else
		{
			FHitResult val3 = new FHitResult();
			((AActor)cineCamera).D_K2_SetActorRelativeLocation(val, false, ref val3, false);
			if (Vector.Create((IVector)(object)((AActor)cineCamera).D_K2_GetActorLocation()).Equals(TargetLocation, num))
			{
				BlendLocation = false;
			}
		}
	}

	private void UpdateRotation(float blendPercent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!BlendRotation)
		{
			return;
		}
		FRotator val = UKismetMathLibrary.RLerp(PreBlendRotation.Value, TargetRotation.Value, blendPercent, true);
		float num = 0.1f;
		BP_CineCamera_C cineCamera = DisplayComponent.CineCamera;
		if (IsRelativeRotation)
		{
			FHitResult val2 = new FHitResult();
			((AActor)cineCamera).K2_SetActorRelativeRotation(val, false, ref val2, false);
			if (UKismetMathLibrary.EqualEqual_RotatorRotator(((ACameraActor)cineCamera).SceneComponent.RelativeRotation, TargetRotation.Value, num))
			{
				BlendLocation = false;
			}
		}
		else
		{
			FHitResult val3 = new FHitResult();
			((AActor)cineCamera).K2_SetActorRelativeRotation(val, false, ref val3, false);
			if (UKismetMathLibrary.EqualEqual_RotatorRotator(((AActor)cineCamera).K2_GetActorRotation(), TargetRotation.Value, num))
			{
				BlendLocation = false;
			}
		}
	}

	private float UpdateBlendPct()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)MathUtils.Instance.SafeDivide((double)(BlendTime - BlendTimeToGo), (double)BlendTime);
		float result = 0f;
		float num2 = 0f;
		float num3 = 1f;
		float num4 = 3f;
		EViewTargetBlendFunction blendFunction = BlendFunction;
		switch ((int)blendFunction)
		{
		case 1:
			result = UKismetMathLibrary.FInterpEaseInOut(num2, num3, num, num4);
			break;
		case 2:
			result = UKismetMathLibrary.Ease(num2, num3, num, BlendExp, 2f, 2);
			break;
		case 4:
			result = UKismetMathLibrary.Ease(num2, num3, num, BlendExp, 2f, 2);
			break;
		case 3:
			result = UKismetMathLibrary.Ease(num2, num3, num, BlendExp, 2f, 2);
			break;
		case 0:
			result = MathUtils.Instance.Lerp(num2, num3, num);
			break;
		}
		return result;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		WidgetCameraBlendComponent widgetCameraBlendComponent = (WidgetCameraBlendComponent)(object)componentTemplate;
		BlendTimeToGo = widgetCameraBlendComponent.BlendTimeToGo;
		BlendTime = widgetCameraBlendComponent.BlendTime;
		BlendFunction = widgetCameraBlendComponent.BlendFunction;
		BlendExp = widgetCameraBlendComponent.BlendExp;
		if (widgetCameraBlendComponent.TargetLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetLocation), "TargetLocation"))
		{
			return false;
		}
		TargetRotation = widgetCameraBlendComponent.TargetRotation;
		BlendLocation = widgetCameraBlendComponent.BlendLocation;
		BlendRotation = widgetCameraBlendComponent.BlendRotation;
		PreBlendRotation = widgetCameraBlendComponent.PreBlendRotation;
		PreBlendLocation = widgetCameraBlendComponent.PreBlendLocation;
		IsRelativeLocation = widgetCameraBlendComponent.IsRelativeLocation;
		IsRelativeRotation = widgetCameraBlendComponent.IsRelativeRotation;
		if (widgetCameraBlendComponent.DisplayComponent == null)
		{
			DisplayComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisplayComponent), "DisplayComponent"))
		{
			return false;
		}
		return true;
	}
}
