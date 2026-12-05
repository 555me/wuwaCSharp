using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Shape2D_WorldBounds")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UKSC_DA_Shape2D_WorldBounds : UKSC_DA_WorldBounds, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Shape2D_WorldBounds";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WorldCenterOffset;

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

	public UKSC_DA_Shape2D_WorldBounds()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Shape2D_WorldBounds(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Shape2D_WorldBounds()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Shape2D_WorldBounds");
	}

	protected UKSC_DA_Shape2D_WorldBounds(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
