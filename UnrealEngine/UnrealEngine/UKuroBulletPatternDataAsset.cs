using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.KuroBulletPatternDataAsset")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UKuroBulletPatternDataAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.KuroBulletPatternDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PatternDuration;

	public unsafe float PatternDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PatternDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PatternDuration) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBulletPatternDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBulletPatternDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroBulletPatternDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBulletCore.KuroBulletPatternDataAsset");
	}

	protected UKuroBulletPatternDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
