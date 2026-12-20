using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxAchievementInfo")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FXboxAchievementInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxAchievementInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_bIsAchieved;

	internal static int __PropertyOffset_ProgressState;

	public unsafe string Id
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Id));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Id), value);
		}
	}

	public unsafe bool bIsAchieved
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAchieved);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAchieved) = value;
		}
	}

	public unsafe int ProgressState
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ProgressState);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ProgressState) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxAchievementInfo", ref _ScriptStructPtr);
	}

	public FXboxAchievementInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxAchievementInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxAchievementInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxAchievementInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxAchievementInfo(Pointer, MemoryOwner);
	}
}
