#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroAdjustableCapsuleComponent")]
[UnrealStructLayout(1744, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1744)]
public class UKuroAdjustableCapsuleComponent : UCapsuleComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroAdjustableCapsuleComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BindSocketNames;

	private TArray<FName>? _BindSocketNames;

	internal static int __PropertyOffset_AddRadius;

	internal static int __PropertyOffset_MinRadius;

	internal static int __PropertyOffset_MaxRadius;

	public TArray<FName> BindSocketNames
	{
		get
		{
			FastCheckIsValid();
			return _BindSocketNames ?? (_BindSocketNames = new TArray<FName>(NativePtr + __PropertyOffset_BindSocketNames, this));
		}
		set
		{
			BindSocketNames.CopyAssign(value);
		}
	}

	public unsafe float AddRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AddRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AddRadius) = value;
		}
	}

	public unsafe float MinRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinRadius) = value;
		}
	}

	public unsafe float MaxRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxRadius) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAdjustableCapsuleComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAdjustableCapsuleComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroAdjustableCapsuleComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroAdjustableCapsuleComponent");
	}

	protected UKuroAdjustableCapsuleComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
