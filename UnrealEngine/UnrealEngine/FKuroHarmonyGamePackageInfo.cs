using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroHarmonyGamePackageInfo")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FKuroHarmonyGamePackageInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.KuroHarmonyGamePackageInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MessageType;

	internal static int __PropertyOffset_BundleName;

	internal static int __PropertyOffset_AppVersion;

	internal static int __PropertyOffset_EngineType;

	internal static int __PropertyOffset_EngineVersion;

	internal static int __PropertyOffset_GameType;

	internal static int __PropertyOffset_bVulkanSupported;

	public unsafe int MessageType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MessageType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MessageType) = value;
		}
	}

	public unsafe string BundleName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_BundleName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_BundleName), value);
		}
	}

	public unsafe string AppVersion
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AppVersion));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AppVersion), value);
		}
	}

	public unsafe int EngineType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EngineType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EngineType) = value;
		}
	}

	public unsafe string EngineVersion
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_EngineVersion));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_EngineVersion), value);
		}
	}

	public unsafe int GameType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GameType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GameType) = value;
		}
	}

	public unsafe bool bVulkanSupported
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bVulkanSupported);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bVulkanSupported) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.KuroHarmonyGamePackageInfo", ref _ScriptStructPtr);
	}

	public FKuroHarmonyGamePackageInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroHarmonyGamePackageInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroHarmonyGamePackageInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroHarmonyGamePackageInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroHarmonyGamePackageInfo(Pointer, MemoryOwner);
	}
}
