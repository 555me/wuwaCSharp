using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MatineeCameraShake")]
[UnrealStructLayout(416, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 416)]
public class UMatineeCameraShake : UCameraShakeBase, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveStopShake_FunctionParams
	{
		[FieldOffset(0)]
		public bool bImmediately;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceivePlayShake_FunctionParams
	{
		[FieldOffset(0)]
		public float Scale;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveIsFinished_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.MatineeCameraShake";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OscillationDuration;

	internal static int __PropertyOffset_OscillationBlendInTime;

	internal static int __PropertyOffset_OscillationBlendOutTime;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_Group;

	internal static int __PropertyOffset_AnimPlayRate;

	internal static int __PropertyOffset_AnimScale;

	internal static int __PropertyOffset_AnimBlendInTime;

	internal static int __PropertyOffset_AnimBlendOutTime;

	internal static int __PropertyOffset_RandomAnimSegmentDuration;

	internal static int __PropertyOffset_bRandomAnimSegment;

	internal static byte __PropertyMask_bRandomAnimSegment;

	internal static int __PropertyOffset_OscillatorTimeRemaining;

	internal static int __PropertyOffset_OscillatorEplasedTime;

	public unsafe float OscillationDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OscillationDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OscillationDuration) = value;
		}
	}

	public unsafe float OscillationBlendInTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OscillationBlendInTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OscillationBlendInTime) = value;
		}
	}

	public unsafe float OscillationBlendOutTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OscillationBlendOutTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OscillationBlendOutTime) = value;
		}
	}

	public unsafe int Priority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe int Group
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Group);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Group) = value;
		}
	}

	public unsafe float AnimPlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimPlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimPlayRate) = value;
		}
	}

	public unsafe float AnimScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimScale) = value;
		}
	}

	public unsafe float AnimBlendInTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimBlendInTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimBlendInTime) = value;
		}
	}

	public unsafe float AnimBlendOutTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimBlendOutTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimBlendOutTime) = value;
		}
	}

	public unsafe float RandomAnimSegmentDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RandomAnimSegmentDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RandomAnimSegmentDuration) = value;
		}
	}

	public unsafe bool bRandomAnimSegment
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRandomAnimSegment) & __PropertyMask_bRandomAnimSegment) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRandomAnimSegment) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRandomAnimSegment) & ~__PropertyMask_bRandomAnimSegment) | (value ? __PropertyMask_bRandomAnimSegment : 0));
		}
	}

	public unsafe float OscillatorTimeRemaining
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OscillatorTimeRemaining);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OscillatorTimeRemaining) = value;
		}
	}

	public unsafe float OscillatorEplasedTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OscillatorEplasedTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OscillatorEplasedTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMatineeCameraShake()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMatineeCameraShake(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public virtual void ReceiveStopShake(bool bImmediately)
	{
		__ReceiveStopShake_Internal(NativePtr, bImmediately);
	}

	public virtual void ReceivePlayShake(float Scale)
	{
		__ReceivePlayShake_Internal(NativePtr, Scale);
	}

	public virtual bool ReceiveIsFinished()
	{
		return __ReceiveIsFinished_Internal(NativePtr);
	}

	protected virtual bool ReceiveIsFinished_Implementation()
	{
		return __ReceiveIsFinished_Implementation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveStopShake_Internal(nint @this, bool bImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceivePlayShake_Internal(nint @this, float Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ReceiveIsFinished_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ReceiveIsFinished_Implementation_Internal(nint @this);

	static UMatineeCameraShake()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MatineeCameraShake");
	}

	protected UMatineeCameraShake(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
