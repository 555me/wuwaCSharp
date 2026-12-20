using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.SequencerBindingRuntimeProxy")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FSequencerBindingRuntimeProxy : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.SequencerBindingRuntimeProxy";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BindingID;

	internal static int __PropertyOffset_Sequence;

	public unsafe FGuid BindingID
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_BindingID);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_BindingID) = value;
		}
	}

	public unsafe UMovieSceneSequence? Sequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneSequence>((void**)(NativePtr + __PropertyOffset_Sequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Sequence), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.SequencerBindingRuntimeProxy", ref _ScriptStructPtr);
	}

	public FSequencerBindingRuntimeProxy()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSequencerBindingRuntimeProxy(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSequencerBindingRuntimeProxy(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSequencerBindingRuntimeProxy(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSequencerBindingRuntimeProxy(Pointer, MemoryOwner);
	}
}
