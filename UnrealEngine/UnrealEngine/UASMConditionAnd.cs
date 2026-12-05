#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.ASMConditionAnd")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UASMConditionAnd : UASMConditionBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SMSystem.ASMConditionAnd";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Conditions;

	private TArray<UASMConditionBase>? _Conditions;

	public TArray<UASMConditionBase> Conditions
	{
		get
		{
			FastCheckIsValid();
			return _Conditions ?? (_Conditions = new TArray<UASMConditionBase>(NativePtr + __PropertyOffset_Conditions, this));
		}
		set
		{
			Conditions.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UASMConditionAnd()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UASMConditionAnd(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UASMConditionAnd()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.ASMConditionAnd");
	}

	protected UASMConditionAnd(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
