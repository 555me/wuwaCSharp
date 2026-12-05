using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.TraceSphereElement")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UTraceSphereElement : UTraceBaseElement, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.TraceSphereElement";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Radius;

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTraceSphereElement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTraceSphereElement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UTraceSphereElement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.TraceSphereElement");
	}

	protected UTraceSphereElement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
