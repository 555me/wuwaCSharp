using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBackgroundDownload.KuroRequestDownloadInfo")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FKuroRequestDownloadInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroBackgroundDownload.KuroRequestDownloadInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FileName;

	internal static int __PropertyOffset_Url;

	internal static int __PropertyOffset_SavePath;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_HashString;

	public unsafe string FileName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_FileName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_FileName), value);
		}
	}

	public unsafe string Url
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Url));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Url), value);
		}
	}

	public unsafe string SavePath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_SavePath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_SavePath), value);
		}
	}

	public unsafe long Size
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_Size) = value;
		}
	}

	public unsafe string HashString
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_HashString));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_HashString), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBackgroundDownload.KuroRequestDownloadInfo", ref _ScriptStructPtr);
	}

	public FKuroRequestDownloadInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroRequestDownloadInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRequestDownloadInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroRequestDownloadInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroRequestDownloadInfo(Pointer, MemoryOwner);
	}
}
