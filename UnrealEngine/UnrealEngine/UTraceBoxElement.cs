using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.TraceBoxElement")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UTraceBoxElement : UTraceBaseElement, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.TraceBoxElement";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_HalfSizeX;

	internal static int __PropertyOffset_HalfSizeY;

	internal static int __PropertyOffset_HalfSizeZ;

	internal static int __PropertyOffset_OrientationPitch;

	internal static int __PropertyOffset_OrientationYaw;

	internal static int __PropertyOffset_OrientationRoll;

	public unsafe float HalfSizeX
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfSizeX);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfSizeX) = value;
		}
	}

	public unsafe float HalfSizeY
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfSizeY);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfSizeY) = value;
		}
	}

	public unsafe float HalfSizeZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfSizeZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfSizeZ) = value;
		}
	}

	public unsafe float OrientationPitch
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrientationPitch);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrientationPitch) = value;
		}
	}

	public unsafe float OrientationYaw
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrientationYaw);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrientationYaw) = value;
		}
	}

	public unsafe float OrientationRoll
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrientationRoll);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrientationRoll) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTraceBoxElement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTraceBoxElement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetBoxOrientation(float Pitch, float Yaw, float Roll)
	{
		__SetBoxOrientation_Internal(NativePtr, Pitch, Yaw, Roll);
	}

	public void SetBoxHalfSize(float X, float Y, float Z)
	{
		__SetBoxHalfSize_Internal(NativePtr, X, Y, Z);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoxOrientation_Internal(nint @this, float Pitch, float Yaw, float Roll);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoxHalfSize_Internal(nint @this, float X, float Y, float Z);

	static UTraceBoxElement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.TraceBoxElement");
	}

	protected UTraceBoxElement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
