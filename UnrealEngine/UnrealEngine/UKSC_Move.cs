using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Move")]
[UnrealStructLayout(488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 488)]
public abstract class UKSC_Move : UKSC_BaseObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Move";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Owner_;

	public unsafe AKSC_Entity? Owner_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AKSC_Entity>((void**)(NativePtr + __PropertyOffset_Owner_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Owner_), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UKSC_Move()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Move");
	}

	protected UKSC_Move()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKSC_Move(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
