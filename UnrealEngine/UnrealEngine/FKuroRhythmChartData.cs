#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmChartData")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FKuroRhythmChartData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmChartData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ChartName;

	internal static int __PropertyOffset_BPM;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_MusicPath;

	internal static int __PropertyOffset_Notes;

	private TArray<FKuroRhythmGameNote>? _Notes;

	public unsafe string ChartName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ChartName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ChartName), value);
		}
	}

	public unsafe float BPM
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BPM);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BPM) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe string MusicPath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_MusicPath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_MusicPath), value);
		}
	}

	public TArray<FKuroRhythmGameNote> Notes
	{
		get
		{
			FastCheckIsValid();
			return _Notes ?? (_Notes = new TArray<FKuroRhythmGameNote>(NativePtr + __PropertyOffset_Notes, MemoryOwner ?? this));
		}
		set
		{
			Notes.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRhythmGame.KuroRhythmChartData", ref _ScriptStructPtr);
	}

	public FKuroRhythmChartData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroRhythmChartData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRhythmChartData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroRhythmChartData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroRhythmChartData(Pointer, MemoryOwner);
	}
}
