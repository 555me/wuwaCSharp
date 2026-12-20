#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameJudgement")]
[UnrealStructLayout(496, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 496)]
public class UKuroRhythmGameJudgement : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmGameJudgement";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnTunnelFlickSwitch;

	private FOnTunnelFlickSwitch? _OnTunnelFlickSwitch;

	internal static int __PropertyOffset_OnLineHitTrigger;

	private FOnLineHitTrigger? _OnLineHitTrigger;

	internal static int __PropertyOffset_OnHoldScoreUpdate;

	private FOnHoldScoreUpdate? _OnHoldScoreUpdate;

	internal static int __PropertyOffset_OnAutoJudgeCountChange;

	private FOnAutoJudgeCountChange? _OnAutoJudgeCountChange;

	internal static int __PropertyOffset_OnHoldNoteTimeout;

	private FOnHoldNoteTimeout? _OnHoldNoteTimeout;

	internal static int __PropertyOffset_OnHoldNoteInputReleased;

	private FOnHoldNoteInputReleased? _OnHoldNoteInputReleased;

	public FOnTunnelFlickSwitch OnTunnelFlickSwitch
	{
		get
		{
			FastCheckIsValid();
			return _OnTunnelFlickSwitch ?? (_OnTunnelFlickSwitch = new FOnTunnelFlickSwitch(NativePtr + __PropertyOffset_OnTunnelFlickSwitch, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTunnelFlickSwitch, value?.NativePtr ?? 0);
		}
	}

	public FOnLineHitTrigger OnLineHitTrigger
	{
		get
		{
			FastCheckIsValid();
			return _OnLineHitTrigger ?? (_OnLineHitTrigger = new FOnLineHitTrigger(NativePtr + __PropertyOffset_OnLineHitTrigger, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLineHitTrigger, value?.NativePtr ?? 0);
		}
	}

	public FOnHoldScoreUpdate OnHoldScoreUpdate
	{
		get
		{
			FastCheckIsValid();
			return _OnHoldScoreUpdate ?? (_OnHoldScoreUpdate = new FOnHoldScoreUpdate(NativePtr + __PropertyOffset_OnHoldScoreUpdate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHoldScoreUpdate, value?.NativePtr ?? 0);
		}
	}

	public FOnAutoJudgeCountChange OnAutoJudgeCountChange
	{
		get
		{
			FastCheckIsValid();
			return _OnAutoJudgeCountChange ?? (_OnAutoJudgeCountChange = new FOnAutoJudgeCountChange(NativePtr + __PropertyOffset_OnAutoJudgeCountChange, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAutoJudgeCountChange, value?.NativePtr ?? 0);
		}
	}

	public FOnHoldNoteTimeout OnHoldNoteTimeout
	{
		get
		{
			FastCheckIsValid();
			return _OnHoldNoteTimeout ?? (_OnHoldNoteTimeout = new FOnHoldNoteTimeout(NativePtr + __PropertyOffset_OnHoldNoteTimeout, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHoldNoteTimeout, value?.NativePtr ?? 0);
		}
	}

	public FOnHoldNoteInputReleased OnHoldNoteInputReleased
	{
		get
		{
			FastCheckIsValid();
			return _OnHoldNoteInputReleased ?? (_OnHoldNoteInputReleased = new FOnHoldNoteInputReleased(NativePtr + __PropertyOffset_OnHoldNoteInputReleased, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHoldNoteInputReleased, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRhythmGameJudgement()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRhythmGameJudgement(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool IsDisableRecordUpLoad()
	{
		return __IsDisableRecordUpLoad_Internal(NativePtr);
	}

	public void Initialize(in FKuroRhythmGameConfig? InGameConfig)
	{
		__Initialize_Internal(NativePtr, (InGameConfig ?? new FKuroRhythmGameConfig()).NativePtr);
	}

	public int GetScorePerfect()
	{
		return __GetScorePerfect_Internal(NativePtr);
	}

	public int GetScoreMiss()
	{
		return __GetScoreMiss_Internal(NativePtr);
	}

	public int GetScoreGreat()
	{
		return __GetScoreGreat_Internal(NativePtr);
	}

	public int GetScoreGood()
	{
		return __GetScoreGood_Internal(NativePtr);
	}

	public int GetScoreBad()
	{
		return __GetScoreBad_Internal(NativePtr);
	}

	public int GetRemainUpgradeRatingCount()
	{
		return __GetRemainUpgradeRatingCount_Internal(NativePtr);
	}

	public int GetHoldingNoteIndex()
	{
		return __GetHoldingNoteIndex_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDisableRecordUpLoad_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Initialize_Internal(nint @this, nint InGameConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetScorePerfect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetScoreMiss_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetScoreGreat_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetScoreGood_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetScoreBad_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRemainUpgradeRatingCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHoldingNoteIndex_Internal(nint @this);

	static UKuroRhythmGameJudgement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRhythmGame.KuroRhythmGameJudgement");
	}

	protected UKuroRhythmGameJudgement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
