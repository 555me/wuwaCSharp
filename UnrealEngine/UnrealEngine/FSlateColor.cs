using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SlateCore.SlateColor")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FSlateColor : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SlateCore.SlateColor";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SpecifiedColor;

	internal static int __PropertyOffset_ColorUseRule;

	public unsafe FLinearColor SpecifiedColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_SpecifiedColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_SpecifiedColor) = value;
		}
	}

	public unsafe TEnumAsByte<ESlateColorStylingMode> ColorUseRule
	{
		get
		{
			return *(TEnumAsByte<ESlateColorStylingMode>*)(NativePtr + __PropertyOffset_ColorUseRule);
		}
		set
		{
			*(TEnumAsByte<ESlateColorStylingMode>*)(NativePtr + __PropertyOffset_ColorUseRule) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SlateCore.SlateColor", ref _ScriptStructPtr);
	}

	public FSlateColor()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSlateColor(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSlateColor(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSlateColor(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSlateColor(Pointer, MemoryOwner);
	}
}
