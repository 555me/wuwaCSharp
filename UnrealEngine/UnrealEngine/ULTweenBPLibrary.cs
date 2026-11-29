using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LTween.LTweenBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class ULTweenBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LTween.LTweenBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULTweenBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULTweenBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static ULTweener? WorldRotatorTo_Sweep(USceneComponent? target, FRotator endValue, bool shortestPath, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldRotatorTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, shortestPath, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? WorldRotatorTo(USceneComponent? target, FRotator endValue, bool shortestPath, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldRotatorTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, shortestPath, duration, delay, ease));
	}

	public unsafe static ULTweener? WorldRotationQuaternionTo_Sweep(USceneComponent? target, in FQuat endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = endValue;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldRotationQuaternionTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, in reference, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public unsafe static ULTweener? WorldRotationQuaternionTo(USceneComponent? target, in FQuat endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = endValue;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldRotationQuaternionTo_Internal(target?.NativePtr ?? IntPtr.Zero, in reference, duration, delay, ease));
	}

	public static ULTweener? WorldRotateEulerAngleTo_Sweep(USceneComponent? target, FVector eulerAngle, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldRotateEulerAngleTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, eulerAngle, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? WorldRotateEulerAngleTo(USceneComponent? target, FVector eulerAngle, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldRotateEulerAngleTo_Internal(target?.NativePtr ?? IntPtr.Zero, eulerAngle, duration, delay, ease));
	}

	public static ULTweener? WorldPositionZTo_Sweep(USceneComponent? target, float endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionZTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? WorldPositionZTo(USceneComponent? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionZTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? WorldPositionYTo_Sweep(USceneComponent? target, float endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionYTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? WorldPositionYTo(USceneComponent? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionYTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? WorldPositionXTo_Sweep(USceneComponent? target, float endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionXTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? WorldPositionXTo(USceneComponent? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionXTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? WorldPositionTo_Sweep(USceneComponent? target, FVector endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? WorldPositionTo(USceneComponent? target, FVector endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__WorldPositionTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? VirtualCall(UObject? WorldContextObject, float duration, float delay, FTweenerSimpleDynamicDelegate? start, FTweenerFloatDynamicDelegate? update, FTweenerSimpleDynamicDelegate? complete)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__VirtualCall_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, duration, delay, start?.NativePtr ?? 0, update?.NativePtr ?? 0, complete?.NativePtr ?? 0));
	}

	public unsafe static ULTweener? Vector4To(UObject? WorldContextObject, FLTweenVector4SetterDynamic? setter, FVector4 startValue, FVector4 endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = startValue;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = endValue;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__Vector4To_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, in reference, in reference2, duration, delay, ease));
	}

	public static ULTweener? Vector3To(UObject? WorldContextObject, FLTweenVector3SetterDynamic? setter, FVector startValue, FVector endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__Vector3To_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, startValue, endValue, duration, delay, ease));
	}

	public static ULTweener? Vector2To(UObject? WorldContextObject, FLTweenVector2SetterDynamic? setter, FVector2D startValue, FVector2D endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__Vector2To_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, startValue, endValue, duration, delay, ease));
	}

	public static ULTweener? RotatorTo(UObject? WorldContextObject, FLTweenRotatorSetterDynamic? setter, FRotator startValue, FRotator endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__RotatorTo_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, startValue, endValue, duration, delay, ease));
	}

	public unsafe static ULTweener? QuaternionTo(UObject? WorldContextObject, FLTweenQuaternionSetterDynamic? setter, FQuat startValue, FQuat endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = startValue;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = endValue;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__QuaternionTo_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, in reference, in reference2, duration, delay, ease));
	}

	public static ULTweener? MeshMaterialVectorParameterTo(UMeshComponent? target, int materialIndex, FName parameterName, FLinearColor endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__MeshMaterialVectorParameterTo_Internal(target?.NativePtr ?? IntPtr.Zero, materialIndex, parameterName, endValue, duration, delay, ease));
	}

	public static ULTweener? MeshMaterialScalarParameterTo(UMeshComponent? target, int materialIndex, FName parameterName, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__MeshMaterialScalarParameterTo_Internal(target?.NativePtr ?? IntPtr.Zero, materialIndex, parameterName, endValue, duration, delay, ease));
	}

	public static ULTweener? MaterialVectorParameterTo(UMaterialInstanceDynamic? target, FName parameterName, FLinearColor endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__MaterialVectorParameterTo_Internal(target?.NativePtr ?? IntPtr.Zero, parameterName, endValue, duration, delay, ease));
	}

	public static ULTweener? MaterialScalarParameterTo(UMaterialInstanceDynamic? target, FName parameterName, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__MaterialScalarParameterTo_Internal(target?.NativePtr ?? IntPtr.Zero, parameterName, endValue, duration, delay, ease));
	}

	public static ULTweener? LocalScaleTo(USceneComponent? target, FVector? endValue = null, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalScaleTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue ?? new FVector(1f, 1f, 1f), duration, delay, ease));
	}

	public static ULTweener? LocalRotatorTo_Sweep(USceneComponent? target, FRotator endValue, bool shortestPath, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalRotatorTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, shortestPath, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? LocalRotatorTo(USceneComponent? target, FRotator endValue, bool shortestPath, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalRotatorTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, shortestPath, duration, delay, ease));
	}

	public unsafe static ULTweener? LocalRotationQuaternionTo_Sweep(USceneComponent? target, in FQuat endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = endValue;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalRotationQuaternionTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, in reference, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public unsafe static ULTweener? LocalRotationQuaternionTo(USceneComponent? target, in FQuat endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = endValue;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalRotationQuaternionTo_Internal(target?.NativePtr ?? IntPtr.Zero, in reference, duration, delay, ease));
	}

	public static ULTweener? LocalRotateEulerAngleTo_Sweep(USceneComponent? target, FVector eulerAngle, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalRotateEulerAngleTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, eulerAngle, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? LocalRotateEulerAngleTo(USceneComponent? target, FVector eulerAngle, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalRotateEulerAngleTo_Internal(target?.NativePtr ?? IntPtr.Zero, eulerAngle, duration, delay, ease));
	}

	public static ULTweener? LocalPositionZTo_Sweep(USceneComponent? target, float endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionZTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? LocalPositionZTo(USceneComponent? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionZTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? LocalPositionYTo_Sweep(USceneComponent? target, float endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionYTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? LocalPositionYTo(USceneComponent? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionYTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? LocalPositionXTo_Sweep(USceneComponent? target, float endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionXTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? LocalPositionXTo(USceneComponent? target, float endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionXTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? LocalPositionTo_Sweep(USceneComponent? target, FVector endValue, ref FHitResult? sweepHitResult, bool sweep, bool teleport, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionTo_Sweep_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, (sweepHitResult ?? new FHitResult()).NativePtr, sweep, teleport, duration, delay, ease));
	}

	public static ULTweener? LocalPositionTo(USceneComponent? target, FVector endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LocalPositionTo_Internal(target?.NativePtr ?? IntPtr.Zero, endValue, duration, delay, ease));
	}

	public static ULTweener? LinearColorTo(UObject? WorldContextObject, FLTweenLinearColorSetterDynamic? setter, FLinearColor startValue, FLinearColor endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LinearColorTo_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, startValue, endValue, duration, delay, ease));
	}

	public static void KillIfIsTweening(UObject? WorldContextObject, ULTweener? inTweener, bool callComplete = false)
	{
		__KillIfIsTweening_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, inTweener?.NativePtr ?? IntPtr.Zero, callComplete);
	}

	public static bool IsTweening(UObject? WorldContextObject, ULTweener? inTweener)
	{
		return __IsTweening_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, inTweener?.NativePtr ?? IntPtr.Zero);
	}

	public static ULTweener? IntTo(UObject? WorldContextObject, FLTweenIntSetterDynamic? setter, int startValue, int endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__IntTo_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, startValue, endValue, duration, delay, ease));
	}

	public static ULTweener? FloatTo(UObject? WorldContextObject, FLTweenFloatSetterDynamic? setter, float startValue = 0f, float endValue = 1f, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__FloatTo_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, startValue, endValue, duration, delay, ease));
	}

	public static ULTweener? DelayFrameCall(UObject? WorldContextObject, int frameCount, FTweenerSimpleDynamicDelegate? delayComplete)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__DelayFrameCall_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, frameCount, delayComplete?.NativePtr ?? 0));
	}

	public static ULTweener? DelayCall(UObject? WorldContextObject, float delayTime, FTweenerSimpleDynamicDelegate? delayComplete)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__DelayCall_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, delayTime, delayComplete?.NativePtr ?? 0));
	}

	public static ULTweener? ColorTo(UObject? WorldContextObject, FLTweenColorSetterDynamic? setter, FColor startValue, FColor endValue, float duration = 0.5f, float delay = 0f, LTweenEase ease = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__ColorTo_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, setter?.NativePtr ?? 0, startValue, endValue, duration, delay, ease));
	}

	public static void ArrayKillIfIsTweening(UObject? WorldContextObject, in TArray<ULTweener>? inTweenerArray, bool callComplete = false)
	{
		__ArrayKillIfIsTweening_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (inTweenerArray ?? new TArray<ULTweener>()).NativePtr, callComplete);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldRotatorTo_Sweep_Internal(nint target, FRotator endValue, bool shortestPath, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldRotatorTo_Internal(nint target, FRotator endValue, bool shortestPath, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldRotationQuaternionTo_Sweep_Internal(nint target, in FQuat endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldRotationQuaternionTo_Internal(nint target, in FQuat endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldRotateEulerAngleTo_Sweep_Internal(nint target, FVector eulerAngle, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldRotateEulerAngleTo_Internal(nint target, FVector eulerAngle, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionZTo_Sweep_Internal(nint target, float endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionZTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionYTo_Sweep_Internal(nint target, float endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionYTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionXTo_Sweep_Internal(nint target, float endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionXTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionTo_Sweep_Internal(nint target, FVector endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __WorldPositionTo_Internal(nint target, FVector endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __VirtualCall_Internal(nint WorldContextObject, float duration, float delay, nint start, nint update, nint complete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Vector4To_Internal(nint WorldContextObject, nint setter, in FVector4 startValue, in FVector4 endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Vector3To_Internal(nint WorldContextObject, nint setter, FVector startValue, FVector endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Vector2To_Internal(nint WorldContextObject, nint setter, FVector2D startValue, FVector2D endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RotatorTo_Internal(nint WorldContextObject, nint setter, FRotator startValue, FRotator endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __QuaternionTo_Internal(nint WorldContextObject, nint setter, in FQuat startValue, in FQuat endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MeshMaterialVectorParameterTo_Internal(nint target, int materialIndex, FName parameterName, FLinearColor endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MeshMaterialScalarParameterTo_Internal(nint target, int materialIndex, FName parameterName, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MaterialVectorParameterTo_Internal(nint target, FName parameterName, FLinearColor endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MaterialScalarParameterTo_Internal(nint target, FName parameterName, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalScaleTo_Internal(nint target, FVector endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalRotatorTo_Sweep_Internal(nint target, FRotator endValue, bool shortestPath, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalRotatorTo_Internal(nint target, FRotator endValue, bool shortestPath, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalRotationQuaternionTo_Sweep_Internal(nint target, in FQuat endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalRotationQuaternionTo_Internal(nint target, in FQuat endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalRotateEulerAngleTo_Sweep_Internal(nint target, FVector eulerAngle, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalRotateEulerAngleTo_Internal(nint target, FVector eulerAngle, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionZTo_Sweep_Internal(nint target, float endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionZTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionYTo_Sweep_Internal(nint target, float endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionYTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionXTo_Sweep_Internal(nint target, float endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionXTo_Internal(nint target, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionTo_Sweep_Internal(nint target, FVector endValue, nint sweepHitResult, bool sweep, bool teleport, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LocalPositionTo_Internal(nint target, FVector endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LinearColorTo_Internal(nint WorldContextObject, nint setter, FLinearColor startValue, FLinearColor endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KillIfIsTweening_Internal(nint WorldContextObject, nint inTweener, bool callComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsTweening_Internal(nint WorldContextObject, nint inTweener);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __IntTo_Internal(nint WorldContextObject, nint setter, int startValue, int endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FloatTo_Internal(nint WorldContextObject, nint setter, float startValue, float endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __DelayFrameCall_Internal(nint WorldContextObject, int frameCount, nint delayComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __DelayCall_Internal(nint WorldContextObject, float delayTime, nint delayComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ColorTo_Internal(nint WorldContextObject, nint setter, FColor startValue, FColor endValue, float duration, float delay, LTweenEase ease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ArrayKillIfIsTweening_Internal(nint WorldContextObject, nint inTweenerArray, bool callComplete);

	static ULTweenBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LTween.LTweenBPLibrary");
	}

	protected ULTweenBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
