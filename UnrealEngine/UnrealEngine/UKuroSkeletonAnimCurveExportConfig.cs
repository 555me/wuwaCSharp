#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroSkeletonAnimCurveExportConfig")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UKuroSkeletonAnimCurveExportConfig : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroSkeletonAnimCurveExportConfig";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ReferenceBoneName;

	internal static int __PropertyOffset_BoneTranslationCurves;

	private TArray<FKuroBoneTranslationCurveExportInfo>? _BoneTranslationCurves;

	internal static int __PropertyOffset_SceneBattleInteractConfig;

	internal static int __PropertyOffset_FootprintTriggerHeight;

	public unsafe FName ReferenceBoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ReferenceBoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ReferenceBoneName) = value;
		}
	}

	public TArray<FKuroBoneTranslationCurveExportInfo> BoneTranslationCurves
	{
		get
		{
			FastCheckIsValid();
			return _BoneTranslationCurves ?? (_BoneTranslationCurves = new TArray<FKuroBoneTranslationCurveExportInfo>(NativePtr + __PropertyOffset_BoneTranslationCurves, this));
		}
		set
		{
			BoneTranslationCurves.CopyAssign(value);
		}
	}

	public TSoftObjectPtr<UPrimaryDataAsset> SceneBattleInteractConfig
	{
		get
		{
			return new TSoftObjectPtr<UPrimaryDataAsset>(NativePtr + __PropertyOffset_SceneBattleInteractConfig, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_SceneBattleInteractConfig, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe float FootprintTriggerHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FootprintTriggerHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FootprintTriggerHeight) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSkeletonAnimCurveExportConfig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSkeletonAnimCurveExportConfig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroSkeletonAnimCurveExportConfig()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroSkeletonAnimCurveExportConfig");
	}

	protected UKuroSkeletonAnimCurveExportConfig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
