using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MaterialParameterCollection")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UMaterialParameterCollection : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.MaterialParameterCollection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StateId;

	public unsafe FGuid StateId
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_StateId);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_StateId) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMaterialParameterCollection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMaterialParameterCollection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMaterialParameterCollection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MaterialParameterCollection");
	}

	protected UMaterialParameterCollection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
