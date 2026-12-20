#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.KuroBulletPatternDataAsset")]
[UnrealStructLayout(112, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 112)]
public class UKuroBulletPatternDataAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.KuroBulletPatternDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PatternDuration;

	internal static int __PropertyOffset_bTimeScaleWithAttacker;

	internal static int __PropertyOffset_EmitterNodes;

	private TArray<FEmitterNode>? _EmitterNodes;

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

	public unsafe bool bTimeScaleWithAttacker
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTimeScaleWithAttacker);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTimeScaleWithAttacker) = value;
		}
	}

	public TArray<FEmitterNode> EmitterNodes
	{
		get
		{
			FastCheckIsValid();
			return _EmitterNodes ?? (_EmitterNodes = new TArray<FEmitterNode>(NativePtr + __PropertyOffset_EmitterNodes, this));
		}
		set
		{
			EmitterNodes.CopyAssign(value);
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
