using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimLinkableElement")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FAnimLinkableElement : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.AnimLinkableElement";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LinkedMontage;

	internal static int __PropertyOffset_SlotIndex;

	internal static int __PropertyOffset_SegmentIndex;

	internal static int __PropertyOffset_LinkMethod;

	internal static int __PropertyOffset_CachedLinkMethod;

	internal static int __PropertyOffset_SegmentBeginTime;

	internal static int __PropertyOffset_SegmentLength;

	internal static int __PropertyOffset_LinkValue;

	internal static int __PropertyOffset_LinkedSequence;

	public unsafe UAnimMontage? LinkedMontage
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(NativePtr + __PropertyOffset_LinkedMontage));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LinkedMontage), value);
		}
	}

	public unsafe int SlotIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SlotIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SlotIndex) = value;
		}
	}

	public unsafe int SegmentIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SegmentIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SegmentIndex) = value;
		}
	}

	public unsafe TEnumAsByte<EAnimLinkMethod> LinkMethod
	{
		get
		{
			return *(TEnumAsByte<EAnimLinkMethod>*)(NativePtr + __PropertyOffset_LinkMethod);
		}
		set
		{
			*(TEnumAsByte<EAnimLinkMethod>*)(NativePtr + __PropertyOffset_LinkMethod) = value;
		}
	}

	public unsafe TEnumAsByte<EAnimLinkMethod> CachedLinkMethod
	{
		get
		{
			return *(TEnumAsByte<EAnimLinkMethod>*)(NativePtr + __PropertyOffset_CachedLinkMethod);
		}
		set
		{
			*(TEnumAsByte<EAnimLinkMethod>*)(NativePtr + __PropertyOffset_CachedLinkMethod) = value;
		}
	}

	public unsafe float SegmentBeginTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SegmentBeginTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SegmentBeginTime) = value;
		}
	}

	public unsafe float SegmentLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SegmentLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SegmentLength) = value;
		}
	}

	public unsafe float LinkValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LinkValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LinkValue) = value;
		}
	}

	public unsafe UAnimSequenceBase? LinkedSequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequenceBase>((void**)(NativePtr + __PropertyOffset_LinkedSequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LinkedSequence), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.AnimLinkableElement", ref _ScriptStructPtr);
	}

	public FAnimLinkableElement()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAnimLinkableElement(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAnimLinkableElement(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAnimLinkableElement(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAnimLinkableElement(Pointer, MemoryOwner);
	}
}
