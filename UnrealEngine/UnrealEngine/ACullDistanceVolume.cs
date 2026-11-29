using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CullDistanceVolume")]
[UnrealStructLayout(1128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1128)]
public class ACullDistanceVolume : AVolume, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CullDistanceVolume";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bEnabled;

	internal static byte __PropertyMask_bEnabled;

	public unsafe bool bEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnabled) & __PropertyMask_bEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnabled) & ~__PropertyMask_bEnabled) | (value ? __PropertyMask_bEnabled : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ACullDistanceVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ACullDistanceVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ACullDistanceVolume()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CullDistanceVolume");
	}

	protected ACullDistanceVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
