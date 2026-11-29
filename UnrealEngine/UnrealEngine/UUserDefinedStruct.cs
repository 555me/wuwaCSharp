using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.UserDefinedStruct")]
[UnrealStructLayout(312, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 312)]
public class UUserDefinedStruct : UScriptStruct, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.UserDefinedStruct";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Guid;

	public unsafe FGuid Guid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_Guid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_Guid) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUserDefinedStruct()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUserDefinedStruct(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUserDefinedStruct()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.UserDefinedStruct");
	}

	protected UUserDefinedStruct(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
