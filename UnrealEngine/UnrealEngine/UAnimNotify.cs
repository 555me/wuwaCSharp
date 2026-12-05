using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimNotify")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public abstract class UAnimNotify : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Received_Notify_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetNotifyName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.AnimNotify";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NeedSimulate;

	public unsafe bool NeedSimulate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedSimulate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedSimulate) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public virtual bool Received_Notify(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __Received_Notify_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe virtual string GetNotifyName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetNotifyName_Internal(NativePtr));
	}

	protected unsafe virtual string GetNotifyName_Implementation()
	{
		return FString.ToStringAndDeleteNativePtr(__GetNotifyName_Implementation_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Received_Notify_Internal(nint @this, nint MeshComp, nint Animation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetNotifyName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetNotifyName_Implementation_Internal(nint @this);

	static UAnimNotify()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimNotify");
	}

	protected UAnimNotify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UAnimNotify(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
