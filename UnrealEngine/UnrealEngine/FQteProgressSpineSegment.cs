#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.QteProgressSpineSegment")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FQteProgressSpineSegment : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SequenceDialogue.QteProgressSpineSegment";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Spines;

	private TArray<FSpineData>? _Spines;

	internal static int __PropertyOffset_QteStartPercent;

	internal static int __PropertyOffset_QteEndPercent;

	internal static int __PropertyOffset_SpineStartPercent;

	internal static int __PropertyOffset_SpineEndPercent;

	internal static int __PropertyOffset_BlendInTime;

	internal static int __PropertyOffset_BlendOutTime;

	public TArray<FSpineData> Spines
	{
		get
		{
			FastCheckIsValid();
			return _Spines ?? (_Spines = new TArray<FSpineData>(NativePtr + __PropertyOffset_Spines, MemoryOwner ?? this));
		}
		set
		{
			Spines.CopyAssign(value);
		}
	}

	public unsafe float QteStartPercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QteStartPercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QteStartPercent) = value;
		}
	}

	public unsafe float QteEndPercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_QteEndPercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_QteEndPercent) = value;
		}
	}

	public unsafe float SpineStartPercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpineStartPercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpineStartPercent) = value;
		}
	}

	public unsafe float SpineEndPercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpineEndPercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpineEndPercent) = value;
		}
	}

	public unsafe float BlendInTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendInTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendInTime) = value;
		}
	}

	public unsafe float BlendOutTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendOutTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendOutTime) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.QteProgressSpineSegment", ref _ScriptStructPtr);
	}

	public FQteProgressSpineSegment()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FQteProgressSpineSegment(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FQteProgressSpineSegment(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FQteProgressSpineSegment(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FQteProgressSpineSegment(Pointer, MemoryOwner);
	}
}
