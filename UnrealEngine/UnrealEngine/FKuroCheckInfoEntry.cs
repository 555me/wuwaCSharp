using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroHotPatch.KuroCheckInfoEntry")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FKuroCheckInfoEntry : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroHotPatch.KuroCheckInfoEntry";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FileName;

	internal static int __PropertyOffset_FilePath;

	internal static int __PropertyOffset_Hash;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_Url;

	internal static int __PropertyOffset_NeedRestart;

	internal static int __PropertyOffset_Result;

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

	public unsafe string Hash
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Hash));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Hash), value);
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

	public unsafe bool NeedRestart
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedRestart);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedRestart) = value;
		}
	}

	public unsafe int Result
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Result);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Result) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroHotPatch.KuroCheckInfoEntry", ref _ScriptStructPtr);
	}

	public FKuroCheckInfoEntry()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroCheckInfoEntry(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroCheckInfoEntry(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroCheckInfoEntry(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroCheckInfoEntry(Pointer, MemoryOwner);
	}
}
