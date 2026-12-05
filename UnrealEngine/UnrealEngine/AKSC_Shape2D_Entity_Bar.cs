using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Bar")]
[UnrealStructLayout(1552, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1552)]
public class AKSC_Shape2D_Entity_Bar : AKSC_Shape2D_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Bar";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Side;

	internal static int __PropertyOffset_IsShowLaunchDirection;

	internal static int __PropertyOffset_LaunchStartPoint;

	internal static int __PropertyOffset_LaunchRotation;

	internal static int __PropertyOffset_DirectionCurve;

	public unsafe EKSC_ShapeBarSide Side
	{
		get
		{
			return *(EKSC_ShapeBarSide*)(NativePtr + __PropertyOffset_Side);
		}
		set
		{
			*(EKSC_ShapeBarSide*)(NativePtr + __PropertyOffset_Side) = value;
		}
	}

	public unsafe bool IsShowLaunchDirection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsShowLaunchDirection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsShowLaunchDirection) = value;
		}
	}

	public unsafe FVector LaunchStartPoint
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LaunchStartPoint);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LaunchStartPoint) = value;
		}
	}

	public unsafe float LaunchRotation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LaunchRotation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LaunchRotation) = value;
		}
	}

	public unsafe UCurveFloat? DirectionCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_DirectionCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DirectionCurve), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Shape2D_Entity_Bar()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Shape2D_Entity_Bar(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TriggerBar()
	{
		__TriggerBar_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TriggerBar_Internal(nint @this);

	static AKSC_Shape2D_Entity_Bar()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_Bar");
	}

	protected AKSC_Shape2D_Entity_Bar(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
