using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSDK.AchievementStruct")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FAchievementStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSDK.AchievementStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AchievementId;

	internal static int __PropertyOffset_Progress;

	public unsafe string AchievementId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_AchievementId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_AchievementId), value);
		}
	}

	public unsafe float Progress
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Progress);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Progress) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSDK.AchievementStruct", ref _ScriptStructPtr);
	}

	public FAchievementStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAchievementStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAchievementStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAchievementStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAchievementStruct(Pointer, MemoryOwner);
	}
}
