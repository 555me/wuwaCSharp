#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UINiagara")]
[UnrealStructLayout(3936, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3936)]
public class UUINiagara : UUIBaseRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UINiagara";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NiagaraSystemReference;

	internal static int __PropertyOffset_IsNiagaraActive;

	internal static int __PropertyOffset_StartTime;

	internal static int __PropertyOffset_LoopTime;

	internal static int __PropertyOffset_EndTime;

	internal static int __PropertyOffset_NiagaraLocation;

	private FKuroCurveVector? _NiagaraLocation;

	internal static int __PropertyOffset_NiagaraRotation;

	private FKuroCurveVector? _NiagaraRotation;

	internal static int __PropertyOffset_NiagaraScale;

	private FKuroCurveVector? _NiagaraScale;

	internal static int __PropertyOffset_IntParameter;

	private TMap<string, int>? _IntParameter;

	internal static int __PropertyOffset_FloatParameter;

	private TMap<string, FKuroCurveFloat>? _FloatParameter;

	internal static int __PropertyOffset_VectorParameter;

	private TMap<string, FKuroCurveVector>? _VectorParameter;

	internal static int __PropertyOffset_ColorParameter;

	private TMap<string, FKuroCurveLinearColor>? _ColorParameter;

	internal static int __PropertyOffset_bAdaptPosAndSizeChanged;

	internal static int __PropertyOffset_bEnableCircleClip;

	internal static int __PropertyOffset_NiagaraComponent;

	internal static int __PropertyOffset_bResetNiagara;

	internal static int __PropertyOffset_bIgnoreGlobalUINiagaraPause;

	internal static int __PropertyOffset_bAdvancedInitNiagaraComp;

	internal static int __PropertyOffset_StartEvent;

	internal static int __PropertyOffset_bCanInterupt;

	internal static int __PropertyOffset_FadeOutMs;

	public unsafe UNiagaraSystem? NiagaraSystemReference
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_NiagaraSystemReference));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraSystemReference), value);
		}
	}

	public unsafe bool IsNiagaraActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsNiagaraActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsNiagaraActive) = value;
		}
	}

	public unsafe float StartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartTime) = value;
		}
	}

	public unsafe float LoopTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LoopTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LoopTime) = value;
		}
	}

	public unsafe float EndTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EndTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EndTime) = value;
		}
	}

	public FKuroCurveVector NiagaraLocation
	{
		get
		{
			FastCheckIsValid();
			return _NiagaraLocation ?? (_NiagaraLocation = new FKuroCurveVector(NativePtr + __PropertyOffset_NiagaraLocation, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_NiagaraLocation, value.NativePtr);
		}
	}

	public FKuroCurveVector NiagaraRotation
	{
		get
		{
			FastCheckIsValid();
			return _NiagaraRotation ?? (_NiagaraRotation = new FKuroCurveVector(NativePtr + __PropertyOffset_NiagaraRotation, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_NiagaraRotation, value.NativePtr);
		}
	}

	public FKuroCurveVector NiagaraScale
	{
		get
		{
			FastCheckIsValid();
			return _NiagaraScale ?? (_NiagaraScale = new FKuroCurveVector(NativePtr + __PropertyOffset_NiagaraScale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_NiagaraScale, value.NativePtr);
		}
	}

	public TMap<string, int> IntParameter
	{
		get
		{
			FastCheckIsValid();
			return _IntParameter ?? (_IntParameter = new TMap<string, int>(NativePtr + __PropertyOffset_IntParameter, this));
		}
		set
		{
			IntParameter.CopyAssign(value);
		}
	}

	public TMap<string, FKuroCurveFloat> FloatParameter
	{
		get
		{
			FastCheckIsValid();
			return _FloatParameter ?? (_FloatParameter = new TMap<string, FKuroCurveFloat>(NativePtr + __PropertyOffset_FloatParameter, this));
		}
		set
		{
			FloatParameter.CopyAssign(value);
		}
	}

	public TMap<string, FKuroCurveVector> VectorParameter
	{
		get
		{
			FastCheckIsValid();
			return _VectorParameter ?? (_VectorParameter = new TMap<string, FKuroCurveVector>(NativePtr + __PropertyOffset_VectorParameter, this));
		}
		set
		{
			VectorParameter.CopyAssign(value);
		}
	}

	public TMap<string, FKuroCurveLinearColor> ColorParameter
	{
		get
		{
			FastCheckIsValid();
			return _ColorParameter ?? (_ColorParameter = new TMap<string, FKuroCurveLinearColor>(NativePtr + __PropertyOffset_ColorParameter, this));
		}
		set
		{
			ColorParameter.CopyAssign(value);
		}
	}

	public unsafe bool bAdaptPosAndSizeChanged
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAdaptPosAndSizeChanged);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAdaptPosAndSizeChanged) = value;
		}
	}

	public unsafe bool bEnableCircleClip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCircleClip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCircleClip) = value;
		}
	}

	public unsafe ULGUINiagaraComponent? NiagaraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUINiagaraComponent>((void**)(NativePtr + __PropertyOffset_NiagaraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraComponent), value);
		}
	}

	public unsafe bool bResetNiagara
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bResetNiagara);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bResetNiagara) = value;
		}
	}

	public unsafe bool bIgnoreGlobalUINiagaraPause
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreGlobalUINiagaraPause);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreGlobalUINiagaraPause) = value;
		}
	}

	public unsafe bool bAdvancedInitNiagaraComp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAdvancedInitNiagaraComp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAdvancedInitNiagaraComp) = value;
		}
	}

	public unsafe UAkAudioEvent? StartEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_StartEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StartEvent), value);
		}
	}

	public unsafe bool bCanInterupt
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCanInterupt);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCanInterupt) = value;
		}
	}

	public unsafe int FadeOutMs
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FadeOutMs);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FadeOutMs) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUINiagara()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUINiagara(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SwitchToStop()
	{
		__SwitchToStop_Internal(NativePtr);
	}

	public unsafe void SetNiagaraVarVector(string VarName, FVector Value)
	{
		FString VarName2 = FString.AllocTemp(VarName);
		__SetNiagaraVarVector_Internal(NativePtr, in VarName2, Value);
		FString.NativeDestruct(&VarName2);
	}

	public unsafe void SetNiagaraVarLinearColor(string VarName, FLinearColor Value)
	{
		FString VarName2 = FString.AllocTemp(VarName);
		__SetNiagaraVarLinearColor_Internal(NativePtr, in VarName2, Value);
		FString.NativeDestruct(&VarName2);
	}

	public unsafe void SetNiagaraVarInt(string VarName, int Value)
	{
		FString VarName2 = FString.AllocTemp(VarName);
		__SetNiagaraVarInt_Internal(NativePtr, in VarName2, Value);
		FString.NativeDestruct(&VarName2);
	}

	public unsafe void SetNiagaraVarFloat(string VarName, float Value)
	{
		FString VarName2 = FString.AllocTemp(VarName);
		__SetNiagaraVarFloat_Internal(NativePtr, in VarName2, Value);
		FString.NativeDestruct(&VarName2);
	}

	public void SetNiagaraUIActive(bool active, bool bInResetNiagara)
	{
		__SetNiagaraUIActive_Internal(NativePtr, active, bInResetNiagara);
	}

	public void SetNiagaraSystem(UNiagaraSystem? InSystem)
	{
		__SetNiagaraSystem_Internal(NativePtr, InSystem?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void SetNiagaraEmitterVectorParam(string InEmitterName, string InVariableName, FVector4 InVector)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InVector;
		__SetNiagaraEmitterVectorParam_Internal(NativePtr, in InEmitterName2, in InVariableName2, in reference);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraEmitterFloatParam(string InEmitterName, string InVariableName, float InValue)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraEmitterFloatParam_Internal(NativePtr, in InEmitterName2, in InVariableName2, InValue);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraEmitterCustomTexture(string InEmitterName, string InVariableName, UTexture? InTexture)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraEmitterCustomTexture_Internal(NativePtr, in InEmitterName2, in InVariableName2, InTexture?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public void SetCircleClipEnable(bool Enable)
	{
		__SetCircleClipEnable_Internal(NativePtr, Enable);
	}

	public void ResetOverrideParametersAndActivate()
	{
		__ResetOverrideParametersAndActivate_Internal(NativePtr);
	}

	public void ResetOverrideParameters()
	{
		__ResetOverrideParameters_Internal(NativePtr);
	}

	public void ReinitializeSystem()
	{
		__ReinitializeSystem_Internal(NativePtr);
	}

	public bool IsCircleClipEnable()
	{
		return __IsCircleClipEnable_Internal(NativePtr);
	}

	public ULGUINiagaraComponent? GetNiagaraComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUINiagaraComponent>(__GetNiagaraComponent_Internal(NativePtr));
	}

	public bool GetIsActive()
	{
		return __GetIsActive_Internal(NativePtr);
	}

	public void DeactivateSystem()
	{
		__DeactivateSystem_Internal(NativePtr);
	}

	public void ActivateSystem(bool Reset)
	{
		__ActivateSystem_Internal(NativePtr, Reset);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwitchToStop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVarVector_Internal(nint @this, in FString VarName, FVector Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVarLinearColor_Internal(nint @this, in FString VarName, FLinearColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVarInt_Internal(nint @this, in FString VarName, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVarFloat_Internal(nint @this, in FString VarName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraUIActive_Internal(nint @this, bool active, bool bInResetNiagara);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraSystem_Internal(nint @this, nint InSystem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraEmitterVectorParam_Internal(nint @this, in FString InEmitterName, in FString InVariableName, in FVector4 InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraEmitterFloatParam_Internal(nint @this, in FString InEmitterName, in FString InVariableName, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraEmitterCustomTexture_Internal(nint @this, in FString InEmitterName, in FString InVariableName, nint InTexture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCircleClipEnable_Internal(nint @this, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetOverrideParametersAndActivate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetOverrideParameters_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReinitializeSystem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCircleClipEnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeactivateSystem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActivateSystem_Internal(nint @this, bool Reset);

	static UUINiagara()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UINiagara");
	}

	protected UUINiagara(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
