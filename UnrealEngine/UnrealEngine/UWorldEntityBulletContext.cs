#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBullet.WorldEntityBulletContext")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UWorldEntityBulletContext : UCustomBulletContext, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBullet.WorldEntityBulletContext";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ExtraParam;

	private FWorldEntityBulletParam? _ExtraParam;

	public FWorldEntityBulletParam ExtraParam
	{
		get
		{
			FastCheckIsValid();
			return _ExtraParam ?? (_ExtraParam = new FWorldEntityBulletParam(NativePtr + __PropertyOffset_ExtraParam, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FWorldEntityBulletParam.StaticStruct(), NativePtr + __PropertyOffset_ExtraParam, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWorldEntityBulletContext()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWorldEntityBulletContext(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UWorldEntityBulletContext()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBullet.WorldEntityBulletContext");
	}

	protected UWorldEntityBulletContext(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
