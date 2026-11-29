using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimNotifyState")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public abstract class UAnimNotifyState : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Received_NotifyTick_FunctionParams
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
	protected ref struct __Received_NotifyEnd_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComp;

		[FieldOffset(8)]
		public nint Animation;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Received_NotifyBegin_FunctionParams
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

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetNotifyName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.AnimNotifyState";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bOnlyTriggerInMainAnim;

	internal static int __PropertyOffset_NeedSimulateBegin;

	internal static int __PropertyOffset_NeedSimulateTick;

	internal static int __PropertyOffset_NeedSimulateEnd;

	internal static int __PropertyOffset_bRestartWithReplay;

	internal static int __PropertyOffset_CurrentTimeLength;

	public unsafe bool bOnlyTriggerInMainAnim
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOnlyTriggerInMainAnim);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOnlyTriggerInMainAnim) = value;
		}
	}

	public unsafe bool NeedSimulateBegin
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedSimulateBegin);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedSimulateBegin) = value;
		}
	}

	public unsafe bool NeedSimulateTick
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedSimulateTick);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedSimulateTick) = value;
		}
	}

	public unsafe bool NeedSimulateEnd
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedSimulateEnd);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedSimulateEnd) = value;
		}
	}

	public unsafe bool bRestartWithReplay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRestartWithReplay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRestartWithReplay) = value;
		}
	}

	public unsafe float CurrentTimeLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentTimeLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentTimeLength) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public virtual bool Received_NotifyTick(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float FrameDeltaTime)
	{
		return __Received_NotifyTick_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, FrameDeltaTime);
	}

	public virtual bool Received_NotifyEnd(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation)
	{
		return __Received_NotifyEnd_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero);
	}

	public virtual bool Received_NotifyBegin(USkeletalMeshComponent? MeshComp, UAnimSequenceBase? Animation, float TotalDuration)
	{
		return __Received_NotifyBegin_Internal(NativePtr, MeshComp?.NativePtr ?? IntPtr.Zero, Animation?.NativePtr ?? IntPtr.Zero, TotalDuration);
	}

	public unsafe virtual string GetNotifyName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetNotifyName_Internal(NativePtr));
	}

	protected unsafe virtual string GetNotifyName_Implementation()
	{
		return FString.ToStringAndDeleteNativePtr(__GetNotifyName_Implementation_Internal(NativePtr));
	}

	public float GetCurrentTriggerOffsetInThisNotifyTick()
	{
		return __GetCurrentTriggerOffsetInThisNotifyTick_Internal(NativePtr);
	}

	public float GetCurrentTimeLength()
	{
		return __GetCurrentTimeLength_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Received_NotifyTick_Internal(nint @this, nint MeshComp, nint Animation, float FrameDeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Received_NotifyEnd_Internal(nint @this, nint MeshComp, nint Animation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Received_NotifyBegin_Internal(nint @this, nint MeshComp, nint Animation, float TotalDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetNotifyName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetNotifyName_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentTriggerOffsetInThisNotifyTick_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCurrentTimeLength_Internal(nint @this);

	static UAnimNotifyState()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimNotifyState");
	}

	protected UAnimNotifyState()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UAnimNotifyState(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
