using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_WorldBoundsRound")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 112)]
public class UKSC_DA_WorldBoundsRound : UKSC_DA_WorldBounds, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_WorldBoundsRound";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WorldRadius;

	internal static int __PropertyOffset_WorldCenterOffset;

	public unsafe float WorldRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WorldRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WorldRadius) = value;
		}
	}

	public unsafe FVectorDouble WorldCenterOffset
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_WorldCenterOffset);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_WorldCenterOffset) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_WorldBoundsRound()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_WorldBoundsRound(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_WorldBoundsRound()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_WorldBoundsRound");
	}

	protected UKSC_DA_WorldBoundsRound(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
