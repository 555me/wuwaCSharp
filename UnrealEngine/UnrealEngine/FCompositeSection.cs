using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CompositeSection")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FCompositeSection : FAnimLinkableElement, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CompositeSection";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SectionName;

	internal static int __PropertyOffset_StartTime_DEPRECATED;

	internal static int __PropertyOffset_NextSectionName;

	public unsafe FName SectionName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SectionName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SectionName) = value;
		}
	}

	public unsafe float StartTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartTime_DEPRECATED) = value;
		}
	}

	public unsafe FName NextSectionName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_NextSectionName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_NextSectionName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.CompositeSection", ref _ScriptStructPtr);
	}

	public FCompositeSection()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCompositeSection(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCompositeSection(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCompositeSection(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCompositeSection(Pointer, MemoryOwner);
	}
}
