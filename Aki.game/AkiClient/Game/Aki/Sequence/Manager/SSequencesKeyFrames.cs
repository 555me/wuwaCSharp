using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Sequence.Manager;

[UnrealObjectPath("/Game/Aki/Sequence/Manager/SSequencesKeyFrames.SSequencesKeyFrames")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSequencesKeyFrames : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Sequence/Manager/SSequencesKeyFrames.SSequencesKeyFrames";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SubtitleStartFrames;

	private TArray<int>? _SubtitleStartFrames;

	internal static int __PropertyOffset_SubtitleEndFrames;

	private TArray<int>? _SubtitleEndFrames;

	internal static int __PropertyOffset_ShotStartFrames;

	private TArray<int>? _ShotStartFrames;

	internal static int __PropertyOffset_ShotEndFrames;

	private TArray<int>? _ShotEndFrames;

	internal static int __PropertyOffset_FrameEventFrames;

	private TMap<string, int>? _FrameEventFrames;

	internal static int __PropertyOffset_KeyFrames;

	private TArray<int>? _KeyFrames;

	public TArray<int> SubtitleStartFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SubtitleStartFrames ?? (_SubtitleStartFrames = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SubtitleStartFrames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SubtitleStartFrames, value);
		}
	}

	public TArray<int> SubtitleEndFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SubtitleEndFrames ?? (_SubtitleEndFrames = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SubtitleEndFrames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SubtitleEndFrames, value);
		}
	}

	public TArray<int> ShotStartFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ShotStartFrames ?? (_ShotStartFrames = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_ShotStartFrames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(ShotStartFrames, value);
		}
	}

	public TArray<int> ShotEndFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ShotEndFrames ?? (_ShotEndFrames = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_ShotEndFrames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(ShotEndFrames, value);
		}
	}

	public TMap<string, int> FrameEventFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FrameEventFrames ?? (_FrameEventFrames = new TMap<string, int>(((UnrealObject)this).NativePtr + __PropertyOffset_FrameEventFrames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TMapExtensions.CopyAssign<string, int>(FrameEventFrames, value);
		}
	}

	public TArray<int> KeyFrames
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _KeyFrames ?? (_KeyFrames = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_KeyFrames, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(KeyFrames, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Sequence/Manager/SSequencesKeyFrames.SSequencesKeyFrames", ref _ScriptStructPtr));
	}

	public SSequencesKeyFrames()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSequencesKeyFrames(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSequencesKeyFrames(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSequencesKeyFrames(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSequencesKeyFrames(Pointer, MemoryOwner);
	}
}
