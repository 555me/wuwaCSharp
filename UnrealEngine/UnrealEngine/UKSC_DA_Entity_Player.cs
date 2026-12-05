using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Entity_Player")]
[UnrealStructLayout(400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public class UKSC_DA_Entity_Player : UKSC_DA_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Entity_Player";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TurnRateScale;

	public unsafe float TurnRateScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TurnRateScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TurnRateScale) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_Entity_Player()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Entity_Player(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Entity_Player()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Entity_Player");
	}

	protected UKSC_DA_Entity_Player(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
