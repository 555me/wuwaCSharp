using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2DMove")]
[UnrealStructLayout(816, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 816)]
public class UKSC_Shape2DMove : UKSC_Move, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2DMove";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KscShapeWorld;

	internal static int __PropertyOffset_MovementCurve;

	public unsafe UKSC_Shape2D_World? KscShapeWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_Shape2D_World>((void**)(NativePtr + __PropertyOffset_KscShapeWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KscShapeWorld), value);
		}
	}

	public unsafe UCurveFloat? MovementCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_MovementCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MovementCurve), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_Shape2DMove()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_Shape2DMove(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Launch(float LaunchSpeed, FVector2D Direction, bool ResetFilter = false, bool PlayEffect = false)
	{
		__Launch_Internal(NativePtr, LaunchSpeed, Direction, ResetFilter, PlayEffect);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Launch_Internal(nint @this, float LaunchSpeed, FVector2D Direction, bool ResetFilter, bool PlayEffect);

	static UKSC_Shape2DMove()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Shape2DMove");
	}

	protected UKSC_Shape2DMove(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
