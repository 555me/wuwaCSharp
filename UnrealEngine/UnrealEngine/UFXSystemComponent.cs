using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.FXSystemComponent")]
[UnrealStructLayout(1648, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1648)]
public abstract class UFXSystemComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.FXSystemComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetVectorParameter(FName ParameterName, FVector Param)
	{
		__SetVectorParameter_Internal(NativePtr, ParameterName, Param);
	}

	public void SetUseAutoManageAttachment(bool bAutoManage)
	{
		__SetUseAutoManageAttachment_Internal(NativePtr, bAutoManage);
	}

	public void SetIntParameter(FName ParameterName, int Param)
	{
		__SetIntParameter_Internal(NativePtr, ParameterName, Param);
	}

	public void SetFloatParameter(FName ParameterName, float Param)
	{
		__SetFloatParameter_Internal(NativePtr, ParameterName, Param);
	}

	public void SetEmitterEnable(FName EmitterName, bool bNewEnableState)
	{
		__SetEmitterEnable_Internal(NativePtr, EmitterName, bNewEnableState);
	}

	public void SetColorParameter(FName ParameterName, FLinearColor Param)
	{
		__SetColorParameter_Internal(NativePtr, ParameterName, Param);
	}

	public void SetBoolParameter(FName ParameterName, bool Param)
	{
		__SetBoolParameter_Internal(NativePtr, ParameterName, Param);
	}

	public void SetAutoAttachmentParameters(USceneComponent? Parent, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule)
	{
		__SetAutoAttachmentParameters_Internal(NativePtr, Parent?.NativePtr ?? IntPtr.Zero, SocketName, LocationRule, RotationRule, ScaleRule);
	}

	public void SetActorParameter(FName ParameterName, AActor? Param)
	{
		__SetActorParameter_Internal(NativePtr, ParameterName, Param?.NativePtr ?? IntPtr.Zero);
	}

	public void ReleaseToPool()
	{
		__ReleaseToPool_Internal(NativePtr);
	}

	public UFXSystemAsset? GetFXSystemAsset()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UFXSystemAsset>(__GetFXSystemAsset_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorParameter_Internal(nint @this, FName ParameterName, FVector Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseAutoManageAttachment_Internal(nint @this, bool bAutoManage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIntParameter_Internal(nint @this, FName ParameterName, int Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFloatParameter_Internal(nint @this, FName ParameterName, float Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEmitterEnable_Internal(nint @this, FName EmitterName, bool bNewEnableState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColorParameter_Internal(nint @this, FName ParameterName, FLinearColor Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoolParameter_Internal(nint @this, FName ParameterName, bool Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoAttachmentParameters_Internal(nint @this, nint Parent, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorParameter_Internal(nint @this, FName ParameterName, nint Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseToPool_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFXSystemAsset_Internal(nint @this);

	static UFXSystemComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.FXSystemComponent");
	}

	protected UFXSystemComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UFXSystemComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
