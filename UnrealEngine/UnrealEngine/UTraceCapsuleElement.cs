using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.TraceCapsuleElement")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UTraceCapsuleElement : UTraceBaseElement, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.TraceCapsuleElement";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_HalfHeight;

	internal static int __PropertyOffset_OrientationPitch;

	internal static int __PropertyOffset_OrientationYaw;

	internal static int __PropertyOffset_OrientationRoll;

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe float HalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfHeight) = value;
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

	public UTraceCapsuleElement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTraceCapsuleElement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetCapsuleOrientation(float Pitch, float Yaw, float Roll)
	{
		__SetCapsuleOrientation_Internal(NativePtr, Pitch, Yaw, Roll);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCapsuleOrientation_Internal(nint @this, float Pitch, float Yaw, float Roll);

	static UTraceCapsuleElement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.TraceCapsuleElement");
	}

	protected UTraceCapsuleElement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
