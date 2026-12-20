using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimSegment")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FAnimSegment : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.AnimSegment";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AnimReference;

	internal static int __PropertyOffset_StartPos;

	internal static int __PropertyOffset_AnimStartTime;

	internal static int __PropertyOffset_AnimEndTime;

	internal static int __PropertyOffset_AnimPlayRate;

	internal static int __PropertyOffset_LoopingCount;

	public unsafe UAnimSequenceBase? AnimReference
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimSequenceBase>((void**)(NativePtr + __PropertyOffset_AnimReference));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimReference), value);
		}
	}

	public unsafe float StartPos
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartPos);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartPos) = value;
		}
	}

	public unsafe float AnimStartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimStartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimStartTime) = value;
		}
	}

	public unsafe float AnimEndTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimEndTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimEndTime) = value;
		}
	}

	public unsafe float AnimPlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimPlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimPlayRate) = value;
		}
	}

	public unsafe int LoopingCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LoopingCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LoopingCount) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.AnimSegment", ref _ScriptStructPtr);
	}

	public FAnimSegment()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAnimSegment(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAnimSegment(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAnimSegment(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAnimSegment(Pointer, MemoryOwner);
	}
}
