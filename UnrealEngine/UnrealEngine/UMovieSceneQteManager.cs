#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.MovieSceneQteManager")]
[UnrealStructLayout(592, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 592)]
public class UMovieSceneQteManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/SequenceDialogue.MovieSceneQteManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnQteAnimEnd;

	private FOnQteAnimEnd? _OnQteAnimEnd;

	internal static int __PropertyOffset_OnQteSectionEnd;

	private FOnQteSectionEnd? _OnQteSectionEnd;

	internal static int __PropertyOffset_OnQteStart;

	private FOnQteStart? _OnQteStart;

	internal static int __PropertyOffset_QteSeqActor;

	internal static int __PropertyOffset_MontageToAnimInstance;

	private TMap<UAnimMontage, UAnimInstance>? _MontageToAnimInstance;

	internal static int __PropertyOffset_ClickMontageToAnimInstance;

	private TMap<UAnimMontage, UAnimInstance>? _ClickMontageToAnimInstance;

	internal static int __PropertyOffset_PendingClickAnimInstances;

	private TSet<UAnimInstance>? _PendingClickAnimInstances;

	public FOnQteAnimEnd OnQteAnimEnd
	{
		get
		{
			FastCheckIsValid();
			return _OnQteAnimEnd ?? (_OnQteAnimEnd = new FOnQteAnimEnd(NativePtr + __PropertyOffset_OnQteAnimEnd, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnQteAnimEnd, value?.NativePtr ?? 0);
		}
	}

	public FOnQteSectionEnd OnQteSectionEnd
	{
		get
		{
			FastCheckIsValid();
			return _OnQteSectionEnd ?? (_OnQteSectionEnd = new FOnQteSectionEnd(NativePtr + __PropertyOffset_OnQteSectionEnd, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnQteSectionEnd, value?.NativePtr ?? 0);
		}
	}

	public FOnQteStart OnQteStart
	{
		get
		{
			FastCheckIsValid();
			return _OnQteStart ?? (_OnQteStart = new FOnQteStart(NativePtr + __PropertyOffset_OnQteStart, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnQteStart, value?.NativePtr ?? 0);
		}
	}

	public unsafe ALevelSequenceActor? QteSeqActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ALevelSequenceActor>((void**)(NativePtr + __PropertyOffset_QteSeqActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_QteSeqActor), value);
		}
	}

	public TMap<UAnimMontage, UAnimInstance> MontageToAnimInstance
	{
		get
		{
			FastCheckIsValid();
			return _MontageToAnimInstance ?? (_MontageToAnimInstance = new TMap<UAnimMontage, UAnimInstance>(NativePtr + __PropertyOffset_MontageToAnimInstance, this));
		}
		set
		{
			MontageToAnimInstance.CopyAssign(value);
		}
	}

	public TMap<UAnimMontage, UAnimInstance> ClickMontageToAnimInstance
	{
		get
		{
			FastCheckIsValid();
			return _ClickMontageToAnimInstance ?? (_ClickMontageToAnimInstance = new TMap<UAnimMontage, UAnimInstance>(NativePtr + __PropertyOffset_ClickMontageToAnimInstance, this));
		}
		set
		{
			ClickMontageToAnimInstance.CopyAssign(value);
		}
	}

	public TSet<UAnimInstance> PendingClickAnimInstances
	{
		get
		{
			FastCheckIsValid();
			return _PendingClickAnimInstances ?? (_PendingClickAnimInstances = new TSet<UAnimInstance>(NativePtr + __PropertyOffset_PendingClickAnimInstances, this));
		}
		set
		{
			PendingClickAnimInstances.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneQteManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneQteManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateQte(int Id, bool bProgress, float ProgressPercentage)
	{
		__UpdateQte_Internal(NativePtr, Id, bProgress, ProgressPercentage);
	}

	public void QteTriggerInput(int Id)
	{
		__QteTriggerInput_Internal(NativePtr, Id);
	}

	public void OnSequencePaused()
	{
		__OnSequencePaused_Internal(NativePtr);
	}

	public void OnMontageBlendingOut(UAnimMontage? Montage, bool bInterrupted)
	{
		__OnMontageBlendingOut_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero, bInterrupted);
	}

	public void OnClickMontageEnded(UAnimMontage? Montage, bool bInterrupted)
	{
		__OnClickMontageEnded_Internal(NativePtr, Montage?.NativePtr ?? IntPtr.Zero, bInterrupted);
	}

	public void FinishQte(int Id)
	{
		__FinishQte_Internal(NativePtr, Id);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateQte_Internal(nint @this, int Id, bool bProgress, float ProgressPercentage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __QteTriggerInput_Internal(nint @this, int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnSequencePaused_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnMontageBlendingOut_Internal(nint @this, nint Montage, bool bInterrupted);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnClickMontageEnded_Internal(nint @this, nint Montage, bool bInterrupted);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FinishQte_Internal(nint @this, int Id);

	static UMovieSceneQteManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SequenceDialogue.MovieSceneQteManager");
	}

	protected UMovieSceneQteManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
