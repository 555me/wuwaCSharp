using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroLoopTeleportVolume")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class AKuroLoopTeleportVolume : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroLoopTeleportVolume";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_VolumeId;

	internal static int __PropertyOffset_BoundsVolume;

	internal static int __PropertyOffset_DynamicStreamingSource;

	internal static int __PropertyOffset_BufferDistance;

	internal static int __PropertyOffset_bEnabled;

	internal static int __PropertyOffset_bLoopAxisX;

	internal static int __PropertyOffset_bLoopAxisY;

	internal static int __PropertyOffset_bLoopAxisZ;

	public unsafe int VolumeId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VolumeId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VolumeId) = value;
		}
	}

	public unsafe AVolume? BoundsVolume
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AVolume>((void**)(NativePtr + __PropertyOffset_BoundsVolume));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BoundsVolume), value);
		}
	}

	public unsafe ALoopVolumeDynamicStreamingSource? DynamicStreamingSource
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ALoopVolumeDynamicStreamingSource>((void**)(NativePtr + __PropertyOffset_DynamicStreamingSource));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DynamicStreamingSource), value);
		}
	}

	public unsafe float BufferDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BufferDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BufferDistance) = value;
		}
	}

	public unsafe bool bEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnabled) = value;
		}
	}

	public unsafe bool bLoopAxisX
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLoopAxisX);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLoopAxisX) = value;
		}
	}

	public unsafe bool bLoopAxisY
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLoopAxisY);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLoopAxisY) = value;
		}
	}

	public unsafe bool bLoopAxisZ
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLoopAxisZ);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLoopAxisZ) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroLoopTeleportVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroLoopTeleportVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool IsLoopEnabled()
	{
		return __IsLoopEnabled_Internal(NativePtr);
	}

	public bool IsLoopAxisZ()
	{
		return __IsLoopAxisZ_Internal(NativePtr);
	}

	public bool IsLoopAxisY()
	{
		return __IsLoopAxisY_Internal(NativePtr);
	}

	public bool IsLoopAxisX()
	{
		return __IsLoopAxisX_Internal(NativePtr);
	}

	public int GetVolumeId()
	{
		return __GetVolumeId_Internal(NativePtr);
	}

	public ALoopVolumeDynamicStreamingSource? GetDynamicStreamingSource()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ALoopVolumeDynamicStreamingSource>(__GetDynamicStreamingSource_Internal(NativePtr));
	}

	public float GetBufferDistance()
	{
		return __GetBufferDistance_Internal(NativePtr);
	}

	public AVolume? GetBoundsVolume()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AVolume>(__GetBoundsVolume_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLoopEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLoopAxisZ_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLoopAxisY_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLoopAxisX_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetVolumeId_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDynamicStreamingSource_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetBufferDistance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBoundsVolume_Internal(nint @this);

	static AKuroLoopTeleportVolume()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroLoopTeleportVolume");
	}

	protected AKuroLoopTeleportVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
