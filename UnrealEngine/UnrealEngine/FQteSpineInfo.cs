#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.QteSpineInfo")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 120)]
public class FQteSpineInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SequenceDialogue.QteSpineInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_StartLoopSpines;

	private TArray<FSpineData>? _StartLoopSpines;

	internal static int __PropertyOffset_ProgressSpine;

	private TArray<FSpineData>? _ProgressSpine;

	internal static int __PropertyOffset_ProgressSpineSegments;

	private TArray<FQteProgressSpineSegment>? _ProgressSpineSegments;

	internal static int __PropertyOffset_EndSpine;

	private TArray<FSpineData>? _EndSpine;

	internal static int __PropertyOffset_SuccessSpine;

	private TArray<FSpineData>? _SuccessSpine;

	internal static int __PropertyOffset_FailSpine;

	private TArray<FSpineData>? _FailSpine;

	internal static int __PropertyOffset_WaitEndSpineFinish;

	internal static int __PropertyOffset_NiagaraParamNames;

	private TArray<string>? _NiagaraParamNames;

	public TArray<FSpineData> StartLoopSpines
	{
		get
		{
			FastCheckIsValid();
			return _StartLoopSpines ?? (_StartLoopSpines = new TArray<FSpineData>(NativePtr + __PropertyOffset_StartLoopSpines, MemoryOwner ?? this));
		}
		set
		{
			StartLoopSpines.CopyAssign(value);
		}
	}

	public TArray<FSpineData> ProgressSpine
	{
		get
		{
			FastCheckIsValid();
			return _ProgressSpine ?? (_ProgressSpine = new TArray<FSpineData>(NativePtr + __PropertyOffset_ProgressSpine, MemoryOwner ?? this));
		}
		set
		{
			ProgressSpine.CopyAssign(value);
		}
	}

	public TArray<FQteProgressSpineSegment> ProgressSpineSegments
	{
		get
		{
			FastCheckIsValid();
			return _ProgressSpineSegments ?? (_ProgressSpineSegments = new TArray<FQteProgressSpineSegment>(NativePtr + __PropertyOffset_ProgressSpineSegments, MemoryOwner ?? this));
		}
		set
		{
			ProgressSpineSegments.CopyAssign(value);
		}
	}

	public TArray<FSpineData> EndSpine
	{
		get
		{
			FastCheckIsValid();
			return _EndSpine ?? (_EndSpine = new TArray<FSpineData>(NativePtr + __PropertyOffset_EndSpine, MemoryOwner ?? this));
		}
		set
		{
			EndSpine.CopyAssign(value);
		}
	}

	public TArray<FSpineData> SuccessSpine
	{
		get
		{
			FastCheckIsValid();
			return _SuccessSpine ?? (_SuccessSpine = new TArray<FSpineData>(NativePtr + __PropertyOffset_SuccessSpine, MemoryOwner ?? this));
		}
		set
		{
			SuccessSpine.CopyAssign(value);
		}
	}

	public TArray<FSpineData> FailSpine
	{
		get
		{
			FastCheckIsValid();
			return _FailSpine ?? (_FailSpine = new TArray<FSpineData>(NativePtr + __PropertyOffset_FailSpine, MemoryOwner ?? this));
		}
		set
		{
			FailSpine.CopyAssign(value);
		}
	}

	public unsafe bool WaitEndSpineFinish
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_WaitEndSpineFinish);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_WaitEndSpineFinish) = value;
		}
	}

	public TArray<string> NiagaraParamNames
	{
		get
		{
			FastCheckIsValid();
			return _NiagaraParamNames ?? (_NiagaraParamNames = new TArray<string>(NativePtr + __PropertyOffset_NiagaraParamNames, MemoryOwner ?? this));
		}
		set
		{
			NiagaraParamNames.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.QteSpineInfo", ref _ScriptStructPtr);
	}

	public FQteSpineInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FQteSpineInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FQteSpineInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FQteSpineInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FQteSpineInfo(Pointer, MemoryOwner);
	}
}
