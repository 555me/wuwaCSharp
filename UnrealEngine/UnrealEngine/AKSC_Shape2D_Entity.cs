using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_Entity")]
[UnrealStructLayout(1472, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1472)]
public class AKSC_Shape2D_Entity : AKSC_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_Entity";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KscShapeWorld;

	internal static int __PropertyOffset_MoveComp_;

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

	public unsafe UKSC_Shape2DMove? MoveComp_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_Shape2DMove>((void**)(NativePtr + __PropertyOffset_MoveComp_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MoveComp_), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Shape2D_Entity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Shape2D_Entity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void AssignSkillStateChange(in FOnShape2DSkillStateChange? InDelegate)
	{
		__AssignSkillStateChange_Internal(NativePtr, InDelegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AssignSkillStateChange_Internal(nint @this, nint InDelegate);

	static AKSC_Shape2D_Entity()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Shape2D_Entity");
	}

	protected AKSC_Shape2D_Entity(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
