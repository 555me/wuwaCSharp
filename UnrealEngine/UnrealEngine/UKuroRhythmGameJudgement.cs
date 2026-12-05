#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameJudgement")]
[UnrealStructLayout(496, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 496)]
public class UKuroRhythmGameJudgement : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsDisableRecordUpLoad_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 272)]
	protected ref struct __Initialize_FunctionParams
	{
		[FieldOffset(0)]
		public byte InGameConfig;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetScorePerfect_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetScoreMiss_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetScoreGreat_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetScoreGood_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetScoreBad_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetRemainUpgradeRatingCount_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetHoldingNoteIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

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

	private static nint __IsDisableRecordUpLoad_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __GetScorePerfect_NativeFunctionPtr;

	private static nint __GetScoreMiss_NativeFunctionPtr;

	private static nint __GetScoreGreat_NativeFunctionPtr;

	private static nint __GetScoreGood_NativeFunctionPtr;

	private static nint __GetScoreBad_NativeFunctionPtr;

	private static nint __GetRemainUpgradeRatingCount_NativeFunctionPtr;

	private static nint __GetHoldingNoteIndex_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe bool IsDisableRecordUpLoad()
	{
		__IsDisableRecordUpLoad_FunctionParams* ptr = (__IsDisableRecordUpLoad_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsDisableRecordUpLoad_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsDisableRecordUpLoad_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void Initialize(in FKuroRhythmGameConfig? InGameConfig)
	{
		__Initialize_FunctionParams* ptr = (__Initialize_FunctionParams*)(((long)stackalloc byte[287] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Initialize_NativeFunctionPtr, ptr);
		if (InGameConfig != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmGameConfig.StaticStruct(), (nint)(&ptr->InGameConfig), InGameConfig.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __Initialize_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe int GetScorePerfect()
	{
		__GetScorePerfect_FunctionParams* ptr = (__GetScorePerfect_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetScorePerfect_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetScorePerfect_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetScoreMiss()
	{
		__GetScoreMiss_FunctionParams* ptr = (__GetScoreMiss_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetScoreMiss_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetScoreMiss_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetScoreGreat()
	{
		__GetScoreGreat_FunctionParams* ptr = (__GetScoreGreat_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetScoreGreat_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetScoreGreat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetScoreGood()
	{
		__GetScoreGood_FunctionParams* ptr = (__GetScoreGood_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetScoreGood_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetScoreGood_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetScoreBad()
	{
		__GetScoreBad_FunctionParams* ptr = (__GetScoreBad_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetScoreBad_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetScoreBad_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetRemainUpgradeRatingCount()
	{
		__GetRemainUpgradeRatingCount_FunctionParams* ptr = (__GetRemainUpgradeRatingCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRemainUpgradeRatingCount_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRemainUpgradeRatingCount_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe int GetHoldingNoteIndex()
	{
		__GetHoldingNoteIndex_FunctionParams* ptr = (__GetHoldingNoteIndex_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetHoldingNoteIndex_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetHoldingNoteIndex_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroRhythmGameJudgement()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRhythmGame.KuroRhythmGameJudgement");
	}

	protected UKuroRhythmGameJudgement(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
