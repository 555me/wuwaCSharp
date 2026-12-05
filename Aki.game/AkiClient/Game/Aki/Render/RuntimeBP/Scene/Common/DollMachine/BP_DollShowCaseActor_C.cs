using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollShowCaseActor.BP_DollShowCaseActor_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DollShowCaseActor_C : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SwitchLightState_FunctionParams
	{
		[FieldOffset(0)]
		public int ActiveItemIdLength;

		[FieldOffset(4)]
		public bool IsComplete;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollShowCaseActor.BP_DollShowCaseActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_PointLight;

	internal static int __PropertyOffset_DollElementId;

	internal static int __PropertyOffset_SkeletalMeshMap;

	private TMap<int, USkeletalMeshComponent>? _SkeletalMeshMap;

	internal static int __PropertyOffset_PlayEffectIntervalTime;

	internal static int __PropertyOffset_CompleteEffectDurationTime;

	internal static int __PropertyOffset_SetMaterialDelayTime;

	internal static int __PropertyOffset_EffectOffsetLocationList;

	private TArray<FVectorDouble>? _EffectOffsetLocationList;

	internal static int __PropertyOffset_PartDollScaleList;

	private TArray<FVector>? _PartDollScaleList;

	private static nint __SwitchLightState_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	public unsafe USkeletalMeshComponent? SkeletalMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UPointLightComponent? PointLight
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPointLightComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointLight), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int DollElementId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DollElementId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DollElementId) = value;
		}
	}

	public TMap<int, USkeletalMeshComponent> SkeletalMeshMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkeletalMeshMap ?? (_SkeletalMeshMap = new TMap<int, USkeletalMeshComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_SkeletalMeshMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, USkeletalMeshComponent>(SkeletalMeshMap, value);
		}
	}

	public unsafe float PlayEffectIntervalTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayEffectIntervalTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayEffectIntervalTime) = value;
		}
	}

	public unsafe float CompleteEffectDurationTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompleteEffectDurationTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CompleteEffectDurationTime) = value;
		}
	}

	public unsafe float SetMaterialDelayTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetMaterialDelayTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SetMaterialDelayTime) = value;
		}
	}

	public TArray<FVectorDouble> EffectOffsetLocationList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectOffsetLocationList ?? (_EffectOffsetLocationList = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectOffsetLocationList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(EffectOffsetLocationList, value);
		}
	}

	public TArray<FVector> PartDollScaleList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _PartDollScaleList ?? (_PartDollScaleList = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_PartDollScaleList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(PartDollScaleList, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollShowCaseActor.BP_DollShowCaseActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DollShowCaseActor_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DollShowCaseActor_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SwitchLightState(int ActiveItemIdLength, bool IsComplete)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SwitchLightState_FunctionParams* ptr = (__SwitchLightState_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SwitchLightState_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ActiveItemIdLength = ActiveItemIdLength;
		ptr->IsComplete = IsComplete;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SwitchLightState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	protected BP_DollShowCaseActor_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
