using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroEditorRuntime.ReadFileData")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FReadFileData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroEditorRuntime.ReadFileData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FilePath;

	internal static int __PropertyOffset_FileContent;

	public unsafe string FilePath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_FilePath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_FilePath), value);
		}
	}

	public unsafe string FileContent
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_FileContent));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_FileContent), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroEditorRuntime.ReadFileData", ref _ScriptStructPtr);
	}

	public FReadFileData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FReadFileData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FReadFileData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FReadFileData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FReadFileData(Pointer, MemoryOwner);
	}
}
