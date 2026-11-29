#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/PrefabSystem.PrefabAsset")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public class UPrefabAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/PrefabSystem.PrefabAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NextFileID;

	internal static int __PropertyOffset_Version;

	internal static int __PropertyOffset_Guid;

	internal static int __PropertyOffset_ReferenceAssets;

	private TArray<UObject>? _ReferenceAssets;

	internal static int __PropertyOffset_ReferenceFNames;

	private TArray<FName>? _ReferenceFNames;

	internal static int __PropertyOffset_ReferenceClasses;

	private TArray<UClass>? _ReferenceClasses;

	internal static int __PropertyOffset_SoftReferenceData;

	private TArray<FSoftObjectPath>? _SoftReferenceData;

	public unsafe int NextFileID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NextFileID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NextFileID) = value;
		}
	}

	public unsafe ushort Version
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_Version);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_Version) = value;
		}
	}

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

	public TArray<UObject> ReferenceAssets
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceAssets ?? (_ReferenceAssets = new TArray<UObject>(NativePtr + __PropertyOffset_ReferenceAssets, this));
		}
		set
		{
			ReferenceAssets.CopyAssign(value);
		}
	}

	public TArray<FName> ReferenceFNames
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceFNames ?? (_ReferenceFNames = new TArray<FName>(NativePtr + __PropertyOffset_ReferenceFNames, this));
		}
		set
		{
			ReferenceFNames.CopyAssign(value);
		}
	}

	public TArray<UClass> ReferenceClasses
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceClasses ?? (_ReferenceClasses = new TArray<UClass>(NativePtr + __PropertyOffset_ReferenceClasses, this));
		}
		set
		{
			ReferenceClasses.CopyAssign(value);
		}
	}

	public TArray<FSoftObjectPath> SoftReferenceData
	{
		get
		{
			FastCheckIsValid();
			return _SoftReferenceData ?? (_SoftReferenceData = new TArray<FSoftObjectPath>(NativePtr + __PropertyOffset_SoftReferenceData, this));
		}
		set
		{
			SoftReferenceData.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPrefabAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPrefabAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UPrefabAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/PrefabSystem.PrefabAsset");
	}

	protected UPrefabAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
