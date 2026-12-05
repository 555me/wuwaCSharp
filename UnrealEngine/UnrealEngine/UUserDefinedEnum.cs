#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.UserDefinedEnum")]
[UnrealStructLayout(216, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 216)]
public class UUserDefinedEnum : UEnum, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.UserDefinedEnum";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DisplayNameMap;

	private TMap<FName, FText>? _DisplayNameMap;

	public TMap<FName, FText> DisplayNameMap
	{
		get
		{
			FastCheckIsValid();
			return _DisplayNameMap ?? (_DisplayNameMap = new TMap<FName, FText>(NativePtr + __PropertyOffset_DisplayNameMap, this));
		}
		set
		{
			DisplayNameMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUserDefinedEnum()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUserDefinedEnum(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UUserDefinedEnum()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.UserDefinedEnum");
	}

	protected UUserDefinedEnum(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
