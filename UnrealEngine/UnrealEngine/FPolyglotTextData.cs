#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.PolyglotTextData")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 184)]
public class FPolyglotTextData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.PolyglotTextData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Category;

	internal static int __PropertyOffset_NativeCulture;

	internal static int __PropertyOffset_Namespace;

	internal static int __PropertyOffset_Key;

	internal static int __PropertyOffset_NativeString;

	internal static int __PropertyOffset_LocalizedStrings;

	private TMap<string, string>? _LocalizedStrings;

	internal static int __PropertyOffset_bIsMinimalPatch;

	internal static int __PropertyOffset_CachedText;

	private FText? _CachedText;

	public unsafe ELocalizedTextSourceCategory Category
	{
		get
		{
			return *(ELocalizedTextSourceCategory*)(NativePtr + __PropertyOffset_Category);
		}
		set
		{
			*(ELocalizedTextSourceCategory*)(NativePtr + __PropertyOffset_Category) = value;
		}
	}

	public unsafe string NativeCulture
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_NativeCulture));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_NativeCulture), value);
		}
	}

	public unsafe string Namespace
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Namespace));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Namespace), value);
		}
	}

	public unsafe string Key
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Key));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Key), value);
		}
	}

	public unsafe string NativeString
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_NativeString));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_NativeString), value);
		}
	}

	public TMap<string, string> LocalizedStrings
	{
		get
		{
			FastCheckIsValid();
			return _LocalizedStrings ?? (_LocalizedStrings = new TMap<string, string>(NativePtr + __PropertyOffset_LocalizedStrings, MemoryOwner ?? this));
		}
		set
		{
			LocalizedStrings.CopyAssign(value);
		}
	}

	public unsafe bool bIsMinimalPatch
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsMinimalPatch);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsMinimalPatch) = value;
		}
	}

	public unsafe FText CachedText
	{
		get
		{
			FastCheckIsValid();
			return _CachedText ?? (_CachedText = new FText(NativePtr + __PropertyOffset_CachedText, MemoryOwner ?? this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_CachedText), (void*)value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.PolyglotTextData", ref _ScriptStructPtr);
	}

	public FPolyglotTextData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FPolyglotTextData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPolyglotTextData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FPolyglotTextData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FPolyglotTextData(Pointer, MemoryOwner);
	}
}
