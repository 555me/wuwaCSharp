using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_Entity_TeamPlayer")]
[UnrealStructLayout(1320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1320)]
public class AKSC_Shape2D_Entity_TeamPlayer : AKSC_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_TeamPlayer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KscShapeWorld;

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKSC_Shape2D_Entity_TeamPlayer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKSC_Shape2D_Entity_TeamPlayer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UseSkill(int SkillIndex, bool IsUseMainPlayerSkill)
	{
		__UseSkill_Internal(NativePtr, SkillIndex, IsUseMainPlayerSkill);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UseSkill_Internal(nint @this, int SkillIndex, bool IsUseMainPlayerSkill);

	static AKSC_Shape2D_Entity_TeamPlayer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Shape2D_Entity_TeamPlayer");
	}

	protected AKSC_Shape2D_Entity_TeamPlayer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
