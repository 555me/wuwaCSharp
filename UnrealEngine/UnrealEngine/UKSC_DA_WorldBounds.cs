using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_WorldBounds")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UKSC_DA_WorldBounds : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_WorldBounds";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GroundPositionZ;

	public unsafe float GroundPositionZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundPositionZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundPositionZ) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_WorldBounds()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_WorldBounds(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_WorldBounds()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_WorldBounds");
	}

	protected UKSC_DA_WorldBounds(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
