using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroAnimNotify")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKuroAnimNotify : UAnimNotify, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __K2_ValidateAssets_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __K2_PostChangeProperty_FunctionParams
	{
		[FieldOffset(0)]
		public FName PropertyName;

		[FieldOffset(12)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_NotifyConditionCheck_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_Notify_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroAnimNotify";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_exportIndex;

	public unsafe int exportIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_exportIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_exportIndex) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAnimNotify()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimNotify(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual bool K2_ValidateAssets()
	{
		return __K2_ValidateAssets_Internal(NativePtr);
	}

	public virtual bool K2_PostChangeProperty(FName PropertyName)
	{
		return __K2_PostChangeProperty_Internal(NativePtr, PropertyName);
	}

	public virtual bool K2_NotifyConditionCheck(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __K2_NotifyConditionCheck_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual bool K2_NotifyConditionCheck_Implementation(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __K2_NotifyConditionCheck_Implementation_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	public virtual bool K2_Notify(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __K2_Notify_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_ValidateAssets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_PostChangeProperty_Internal(nint @this, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyConditionCheck_Internal(nint @this, nint MeshComp, nint Animation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyConditionCheck_Implementation_Internal(nint @this, nint MeshComp, nint Animation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_Notify_Internal(nint @this, nint MeshComp, nint Animation);

	static UKuroAnimNotify()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroAnimNotify");
	}

	protected UKuroAnimNotify(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
