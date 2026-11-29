using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCrossSectionPlane.TsAnimNotifyStateCrossSectionPlane_C")]
public class TsAnimNotifyStateCrossSectionPlane : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	[StaticVariableRuleIgnore]
	private static readonly FName PlaneNormalParam = new FName("XS_PlaneNormal");

	[StaticVariableRuleIgnore]
	private static readonly FName PlaneOffsetParam = new FName("XS_PlaneOffset");

	[StaticVariableRuleIgnore]
	private static readonly FName PlaneEnableParam = EffectCrossSectionPlane.PlaneEnableParam;

	private const int AttachSearchDepth = 8;

	private Dictionary<USkeletalMeshComponent, int>? OwnerEntityIds;

	private Dictionary<USkeletalMeshComponent, Dictionary<int, bool>>? NiagaraHandleStates;

	private readonly EffectParameterNiagara NiagaraDisableParameter;

	private readonly Vector TmpFoot;

	private readonly Vector TmpUp;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCrossSectionPlane.TsAnimNotifyStateCrossSectionPlane_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_HeightCurveName;

	private static int __PropertyOffset_HeightOffset;

	private static int __PropertyOffset_PlaneRotation;

	private static int __PropertyOffset_ShowPlanePreview;

	private static int __PropertyOffset_PlanePreviewExtent;

	private static int __PropertyOffset_UseGravityUp;

	private static int __PropertyOffset_RemoveParamsOnEnd;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName HeightCurveName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightCurveName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightCurveName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float HeightOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeightOffset) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector PlaneRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneRotation), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ShowPlanePreview
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowPlanePreview);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShowPlanePreview) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector2D PlanePreviewExtent
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlanePreviewExtent));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlanePreviewExtent), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseGravityUp
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseGravityUp);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseGravityUp) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RemoveParamsOnEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RemoveParamsOnEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RemoveParamsOnEnd) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCrossSectionPlane) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (meshComp == null || val == null)
		{
			return SetConditionFail(meshComp);
		}
		if (OwnerEntityIds == null)
		{
			OwnerEntityIds = new Dictionary<USkeletalMeshComponent, int>();
		}
		OwnerEntityIds[meshComp] = FindOwnerEntityId(val);
		UKuroMaterialControllerComponent val2 = UKuroMaterialControllerComponent.AddOrGetMaterialControllerComponentFromActor(val);
		if (val2 != null)
		{
			val2.AddFloatUpdateParamPermanent(PlaneEnableParam, 1f, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		}
		UpdatePlane(meshComp, val2);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCrossSectionPlane) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		AActor val = ((meshComp != null) ? ((UActorComponent)meshComp).GetOwner() : null);
		if (meshComp == null || val == null)
		{
			return false;
		}
		UpdatePlane(meshComp, UKuroMaterialControllerComponent.AddOrGetMaterialControllerComponentFromActor(val));
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCrossSectionPlane) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (meshComp == null)
		{
			return false;
		}
		OwnerEntityIds?.Remove(meshComp);
		if (NiagaraHandleStates != null && NiagaraHandleStates.Remove(meshComp, out Dictionary<int, bool> value) && RemoveParamsOnEnd)
		{
			foreach (var (id, flag2) in value)
			{
				if (flag2)
				{
					EffectSystem.Instance.SetEffectParameterNiagara(id, NiagaraDisableParameter);
				}
			}
		}
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!RemoveParamsOnEnd || owner == null)
		{
			return true;
		}
		UKuroMaterialControllerComponent val = UKuroMaterialControllerComponent.AddOrGetMaterialControllerComponentFromActor(owner);
		if (val == null)
		{
			return true;
		}
		val.RemoveFloatUpdateParamPermanent(PlaneEnableParam, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		val.RemoveFloatUpdateParamPermanent(PlaneOffsetParam, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		val.RemoveColorUpdateParamPermanent(PlaneNormalParam, (EKuroCharBodySpecifiedType)0, (EKuroCharSlotSpecifiedType)0, (EKuroCharMeshPart)17);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCrossSectionPlane) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return $"截面平面(角色原点) [{HeightCurveName}]";
	}

	private int FindOwnerEntityId(AActor owner)
	{
		AEffectSystemActor val = (AEffectSystemActor)(object)((owner is AEffectSystemActor) ? owner : null);
		if (val != null)
		{
			int ownerEntityId = val.GetOwnerEntityId();
			if (ownerEntityId > 0 && EntitySystem.Instance.GetComponent<CharacterActorComponent>(ownerEntityId) != null)
			{
				return ownerEntityId;
			}
		}
		AActor val2 = owner;
		int num = 0;
		while (val2 != null && num < 8)
		{
			if (val2 is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
			{
				return ((characterActorComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)characterActorComponent).Entity?)).Id).GetValueOrDefault();
			}
			val2 = val2.GetAttachParentActor();
			num++;
		}
		return 0;
	}

	private void UpdatePlane(USkeletalMeshComponent meshComp, UKuroMaterialControllerComponent? controller)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		if (controller != null)
		{
			int num = 0;
			if (OwnerEntityIds != null && OwnerEntityIds.TryGetValue(meshComp, out var value))
			{
				num = value;
			}
			CharacterActorComponent characterActorComponent = ((num > 0) ? EntitySystem.Instance.GetComponent<CharacterActorComponent>(num) : null);
			if (characterActorComponent != null)
			{
				TmpFoot.DeepCopy(characterActorComponent.FloorLocation);
				TmpUp.DeepCopy((Vector)(UseGravityUp ? ((object)GravityUtils.Instance.GetGravityUpForActor(characterActorComponent)) : ((object)Vector.UpVectorProxy)));
			}
			else
			{
				Vector tmpFoot = TmpFoot;
				FVectorDouble val = ((USceneComponent)meshComp).D_K2_GetComponentLocation();
				tmpFoot.FromUeVector(ref val);
				TmpUp.DeepCopy(Vector.UpVectorProxy);
			}
			float num2 = GetHeightCurveValue(meshComp) + HeightOffset;
			if (!float.IsFinite(num2))
			{
				num2 = 0f;
			}
			FVectorDouble origin = new FVectorDouble(TmpFoot.X + TmpUp.X * (double)num2, TmpFoot.Y + TmpUp.Y * (double)num2, TmpFoot.Z + TmpUp.Z * (double)num2);
			FVector val2;
			if (characterActorComponent == null)
			{
				val2 = ((UActorComponent)meshComp).GetOwner().GetActorForwardVector();
			}
			else
			{
				FVectorDouble val = characterActorComponent.ActorForwardProxy.ToUeVector(false);
				val2 = FVectorDouble.op_Implicit(ref val);
			}
			FVector forward = val2;
			FVector normal = EffectCrossSectionPlane.RotatePlaneNormal(new FVector((float)TmpUp.X, (float)TmpUp.Y, (float)TmpUp.Z), forward, PlaneRotation);
			UpdateNiagaraPlane(meshComp, num, origin, normal);
			EffectCrossSectionPlane.WriteComponentSpacePlane(controller, meshComp, origin, normal);
		}
	}

	private void UpdateNiagaraPlane(USkeletalMeshComponent meshComp, int entityId, FVectorDouble origin, FVector normal)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (entityId <= 0 || !(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter))
		{
			return;
		}
		IReadOnlyCollection<int> effectHandlesFromEntity = EffectSystem.Instance.GetEffectHandlesFromEntity(entityId);
		if (effectHandlesFromEntity == null)
		{
			return;
		}
		if (NiagaraHandleStates == null)
		{
			NiagaraHandleStates = new Dictionary<USkeletalMeshComponent, Dictionary<int, bool>>();
		}
		if (!NiagaraHandleStates.TryGetValue(meshComp, out Dictionary<int, bool> value))
		{
			value = new Dictionary<int, bool>();
			NiagaraHandleStates.Add(meshComp, value);
		}
		EffectParameterNiagara effectParameterNiagara = null;
		foreach (int item in effectHandlesFromEntity)
		{
			if (!value.TryGetValue(item, out var value2))
			{
				UEffectModelBase effectModel = EffectSystem.Instance.GetEffectModel(item);
				if (effectModel == null)
				{
					continue;
				}
				value2 = EffectCrossSectionPlane.IsCrossSectionEffect(effectModel);
				value.Add(item, value2);
			}
			if (value2)
			{
				if (effectParameterNiagara == null)
				{
					effectParameterNiagara = EffectCrossSectionPlane.CreatePlaneParameter((UObject)(object)meshComp, origin, normal);
				}
				EffectSystem.Instance.SetEffectParameterNiagara(item, effectParameterNiagara);
			}
		}
	}

	private float GetHeightCurveValue(USkeletalMeshComponent meshComp)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FName heightCurveName = HeightCurveName;
		if (heightCurveName.IsNone())
		{
			return 0f;
		}
		UAnimInstance animInstance = meshComp.GetAnimInstance();
		if (animInstance == null)
		{
			return 0f;
		}
		return animInstance.GetCurveValue(HeightCurveName);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCrossSectionPlane.TsAnimNotifyStateCrossSectionPlane_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateCrossSectionPlane()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateCrossSectionPlane(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateCrossSectionPlane(nint NativeObjectPtr)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		EffectParameterNiagara effectParameterNiagara = new EffectParameterNiagara();
		int num = 1;
		List<(FName, float)> list = new List<(FName, float)>(num);
		CollectionsMarshal.SetCount(list, num);
		CollectionsMarshal.AsSpan(list)[0] = (EffectCrossSectionPlane.EnableUserParam, 0f);
		effectParameterNiagara.UserParameterFloat = list;
		NiagaraDisableParameter = effectParameterNiagara;
		TmpFoot = Vector.Create();
		TmpUp = Vector.Create();
		base._002Ector(NativeObjectPtr);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}

	static TsAnimNotifyStateCrossSectionPlane()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
	}
}
