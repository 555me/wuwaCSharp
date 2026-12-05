#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPrefab")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class ULGUIPrefab : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPrefab";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ReferenceAssetList;

	private TArray<UObject>? _ReferenceAssetList;

	internal static int __PropertyOffset_ReferenceStringList;

	private TArray<string>? _ReferenceStringList;

	internal static int __PropertyOffset_ReferenceNameList;

	private TArray<FName>? _ReferenceNameList;

	internal static int __PropertyOffset_ReferenceTextList;

	private TArray<FText>? _ReferenceTextList;

	internal static int __PropertyOffset_ReferenceClassList;

	private TArray<UClass>? _ReferenceClassList;

	internal static int __PropertyOffset_AllSoftObjectReferences;

	private TArray<FSoftObjectPath>? _AllSoftObjectReferences;

	internal static int __PropertyOffset_PrefabVersion;

	internal static int __PropertyOffset_EngineMajorVersion;

	internal static int __PropertyOffset_EngineMinorVersion;

	internal static int __PropertyOffset_BinaryDataForBuild;

	private TArray<byte>? _BinaryDataForBuild;

	public TArray<UObject> ReferenceAssetList
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceAssetList ?? (_ReferenceAssetList = new TArray<UObject>(NativePtr + __PropertyOffset_ReferenceAssetList, this));
		}
		set
		{
			ReferenceAssetList.CopyAssign(value);
		}
	}

	public TArray<string> ReferenceStringList
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceStringList ?? (_ReferenceStringList = new TArray<string>(NativePtr + __PropertyOffset_ReferenceStringList, this));
		}
		set
		{
			ReferenceStringList.CopyAssign(value);
		}
	}

	public TArray<FName> ReferenceNameList
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceNameList ?? (_ReferenceNameList = new TArray<FName>(NativePtr + __PropertyOffset_ReferenceNameList, this));
		}
		set
		{
			ReferenceNameList.CopyAssign(value);
		}
	}

	public TArray<FText> ReferenceTextList
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceTextList ?? (_ReferenceTextList = new TArray<FText>(NativePtr + __PropertyOffset_ReferenceTextList, this));
		}
		set
		{
			ReferenceTextList.CopyAssign(value);
		}
	}

	public TArray<UClass> ReferenceClassList
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceClassList ?? (_ReferenceClassList = new TArray<UClass>(NativePtr + __PropertyOffset_ReferenceClassList, this));
		}
		set
		{
			ReferenceClassList.CopyAssign(value);
		}
	}

	public TArray<FSoftObjectPath> AllSoftObjectReferences
	{
		get
		{
			FastCheckIsValid();
			return _AllSoftObjectReferences ?? (_AllSoftObjectReferences = new TArray<FSoftObjectPath>(NativePtr + __PropertyOffset_AllSoftObjectReferences, this));
		}
		set
		{
			AllSoftObjectReferences.CopyAssign(value);
		}
	}

	public unsafe ushort PrefabVersion
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_PrefabVersion);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_PrefabVersion) = value;
		}
	}

	public unsafe ushort EngineMajorVersion
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_EngineMajorVersion);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_EngineMajorVersion) = value;
		}
	}

	public unsafe ushort EngineMinorVersion
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_EngineMinorVersion);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_EngineMinorVersion) = value;
		}
	}

	public TArray<byte> BinaryDataForBuild
	{
		get
		{
			FastCheckIsValid();
			return _BinaryDataForBuild ?? (_BinaryDataForBuild = new TArray<byte>(NativePtr + __PropertyOffset_BinaryDataForBuild, this));
		}
		set
		{
			BinaryDataForBuild.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIPrefab()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIPrefab(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUIPrefab()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPrefab");
	}

	protected ULGUIPrefab(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
