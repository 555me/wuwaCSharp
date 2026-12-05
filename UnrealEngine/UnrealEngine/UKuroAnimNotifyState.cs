using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroAnimNotifyState")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKuroAnimNotifyState : UAnimNotifyState, IUnrealUObject, IUnrealObject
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
	protected ref struct __K2_NotifyTickConditionCheck_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public float FrameDeltaTime;

		[FieldOffset(20)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_NotifyTick_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public float FrameDeltaTime;

		[FieldOffset(20)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_NotifyEndConditionCheck_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_NotifyEnd_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_NotifyBeginConditionCheck_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public float TotalDuration;

		[FieldOffset(20)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_NotifyBegin_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public float TotalDuration;

		[FieldOffset(20)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroAnimNotifyState";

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

	public UKuroAnimNotifyState()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAnimNotifyState(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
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

	public virtual bool K2_NotifyTickConditionCheck(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float FrameDeltaTime)
	{
		return __K2_NotifyTickConditionCheck_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, FrameDeltaTime);
	}

	protected virtual bool K2_NotifyTickConditionCheck_Implementation(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float FrameDeltaTime)
	{
		return __K2_NotifyTickConditionCheck_Implementation_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, FrameDeltaTime);
	}

	public virtual bool K2_NotifyTick(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float FrameDeltaTime)
	{
		return __K2_NotifyTick_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, FrameDeltaTime);
	}

	public virtual bool K2_NotifyEndConditionCheck(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __K2_NotifyEndConditionCheck_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	protected virtual bool K2_NotifyEndConditionCheck_Implementation(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __K2_NotifyEndConditionCheck_Implementation_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	public virtual bool K2_NotifyEnd(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __K2_NotifyEnd_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	public virtual bool K2_NotifyBeginConditionCheck(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float TotalDuration)
	{
		return __K2_NotifyBeginConditionCheck_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, TotalDuration);
	}

	protected virtual bool K2_NotifyBeginConditionCheck_Implementation(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float TotalDuration)
	{
		return __K2_NotifyBeginConditionCheck_Implementation_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, TotalDuration);
	}

	public virtual bool K2_NotifyBegin(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float TotalDuration)
	{
		return __K2_NotifyBegin_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, TotalDuration);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_ValidateAssets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_PostChangeProperty_Internal(nint @this, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyTickConditionCheck_Internal(nint @this, nint MeshComp, nint Animation, float FrameDeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyTickConditionCheck_Implementation_Internal(nint @this, nint MeshComp, nint Animation, float FrameDeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyTick_Internal(nint @this, nint MeshComp, nint Animation, float FrameDeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyEndConditionCheck_Internal(nint @this, nint MeshComp, nint Animation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyEndConditionCheck_Implementation_Internal(nint @this, nint MeshComp, nint Animation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyEnd_Internal(nint @this, nint MeshComp, nint Animation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyBeginConditionCheck_Internal(nint @this, nint MeshComp, nint Animation, float TotalDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyBeginConditionCheck_Implementation_Internal(nint @this, nint MeshComp, nint Animation, float TotalDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_NotifyBegin_Internal(nint @this, nint MeshComp, nint Animation, float TotalDuration);

	static UKuroAnimNotifyState()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroAnimNotifyState");
	}

	protected UKuroAnimNotifyState(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
