using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SlateCore.SlateFontInfo")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 104)]
public class FSlateFontInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SlateCore.SlateFontInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FontObject;

	internal static int __PropertyOffset_FontMaterial;

	internal static int __PropertyOffset_TypefaceFontName;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_LetterSpacing;

	public unsafe UObject? FontObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_FontObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FontObject), value);
		}
	}

	public unsafe UObject? FontMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_FontMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FontMaterial), value);
		}
	}

	public unsafe FName TypefaceFontName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_TypefaceFontName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_TypefaceFontName) = value;
		}
	}

	public unsafe int Size
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Size) = value;
		}
	}

	public unsafe int LetterSpacing
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LetterSpacing);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LetterSpacing) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SlateCore.SlateFontInfo", ref _ScriptStructPtr);
	}

	public FSlateFontInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSlateFontInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSlateFontInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSlateFontInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSlateFontInfo(Pointer, MemoryOwner);
	}
}
