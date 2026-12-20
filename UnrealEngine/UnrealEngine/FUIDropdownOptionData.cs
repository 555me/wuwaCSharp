using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIDropdownOptionData")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FUIDropdownOptionData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/LGUI.UIDropdownOptionData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TextOrConfigTableName;

	internal static int __PropertyOffset_Sprite;

	internal static int __PropertyOffset_TextId;

	internal static int __PropertyOffset_SecondText;

	public unsafe string TextOrConfigTableName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_TextOrConfigTableName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_TextOrConfigTableName), value);
		}
	}

	public unsafe ULGUISpriteData_BaseObject? Sprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUISpriteData_BaseObject>((void**)(NativePtr + __PropertyOffset_Sprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Sprite), value);
		}
	}

	public unsafe int TextId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TextId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TextId) = value;
		}
	}

	public unsafe string SecondText
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_SecondText));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_SecondText), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/LGUI.UIDropdownOptionData", ref _ScriptStructPtr);
	}

	public FUIDropdownOptionData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FUIDropdownOptionData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FUIDropdownOptionData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FUIDropdownOptionData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FUIDropdownOptionData(Pointer, MemoryOwner);
	}
}
