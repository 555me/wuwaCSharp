#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.SequencePlayContext")]
[UnrealStructLayout(424, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 424)]
public class USequencePlayContext : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.SequencePlayContext";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PlayInfo;

	private FSequenceInfo? _PlayInfo;

	internal static int __PropertyOffset_bReverse;

	internal static int __PropertyOffset_bJumpToLastFrame;

	internal static int __PropertyOffset_bIsAsync;

	internal static int __PropertyOffset_OnLoaded;

	private FSimpleSequenceEvent? _OnLoaded;

	internal static int __PropertyOffset_OnPlay;

	private FSimpleSequenceEvent? _OnPlay;

	internal static int __PropertyOffset_OnFinish;

	private FSimpleSequenceEvent? _OnFinish;

	internal static int __PropertyOffset_OnPlayReverse;

	private FSimpleSequenceEvent? _OnPlayReverse;

	internal static int __PropertyOffset_OnStop;

	private FSimpleSequenceEvent? _OnStop;

	internal static int __PropertyOffset_OnPause;

	private FSimpleSequenceEvent? _OnPause;

	internal static int __PropertyOffset_OnInterrupt;

	private FSimpleSequenceEvent? _OnInterrupt;

	internal static int __PropertyOffset_Roots;

	private TArray<AUIBaseActor>? _Roots;

	public FSequenceInfo PlayInfo
	{
		get
		{
			FastCheckIsValid();
			return _PlayInfo ?? (_PlayInfo = new FSequenceInfo(NativePtr + __PropertyOffset_PlayInfo, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSequenceInfo.StaticStruct(), NativePtr + __PropertyOffset_PlayInfo, value.NativePtr);
		}
	}

	public unsafe bool bReverse
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReverse);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReverse) = value;
		}
	}

	public unsafe bool bJumpToLastFrame
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bJumpToLastFrame);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bJumpToLastFrame) = value;
		}
	}

	public unsafe bool bIsAsync
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAsync);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAsync) = value;
		}
	}

	public FSimpleSequenceEvent OnLoaded
	{
		get
		{
			FastCheckIsValid();
			return _OnLoaded ?? (_OnLoaded = new FSimpleSequenceEvent(NativePtr + __PropertyOffset_OnLoaded, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLoaded, value?.NativePtr ?? 0);
		}
	}

	public FSimpleSequenceEvent OnPlay
	{
		get
		{
			FastCheckIsValid();
			return _OnPlay ?? (_OnPlay = new FSimpleSequenceEvent(NativePtr + __PropertyOffset_OnPlay, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPlay, value?.NativePtr ?? 0);
		}
	}

	public FSimpleSequenceEvent OnFinish
	{
		get
		{
			FastCheckIsValid();
			return _OnFinish ?? (_OnFinish = new FSimpleSequenceEvent(NativePtr + __PropertyOffset_OnFinish, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnFinish, value?.NativePtr ?? 0);
		}
	}

	public FSimpleSequenceEvent OnPlayReverse
	{
		get
		{
			FastCheckIsValid();
			return _OnPlayReverse ?? (_OnPlayReverse = new FSimpleSequenceEvent(NativePtr + __PropertyOffset_OnPlayReverse, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPlayReverse, value?.NativePtr ?? 0);
		}
	}

	public FSimpleSequenceEvent OnStop
	{
		get
		{
			FastCheckIsValid();
			return _OnStop ?? (_OnStop = new FSimpleSequenceEvent(NativePtr + __PropertyOffset_OnStop, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStop, value?.NativePtr ?? 0);
		}
	}

	public FSimpleSequenceEvent OnPause
	{
		get
		{
			FastCheckIsValid();
			return _OnPause ?? (_OnPause = new FSimpleSequenceEvent(NativePtr + __PropertyOffset_OnPause, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPause, value?.NativePtr ?? 0);
		}
	}

	public FSimpleSequenceEvent OnInterrupt
	{
		get
		{
			FastCheckIsValid();
			return _OnInterrupt ?? (_OnInterrupt = new FSimpleSequenceEvent(NativePtr + __PropertyOffset_OnInterrupt, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInterrupt, value?.NativePtr ?? 0);
		}
	}

	public TArray<AUIBaseActor> Roots
	{
		get
		{
			FastCheckIsValid();
			return _Roots ?? (_Roots = new TArray<AUIBaseActor>(NativePtr + __PropertyOffset_Roots, this));
		}
		set
		{
			Roots.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USequencePlayContext()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USequencePlayContext(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TryStop()
	{
		__TryStop_Internal(NativePtr);
	}

	public void SetBatchRoots(in TArray<AUIBaseActor>? BatchRoots)
	{
		__SetBatchRoots_Internal(NativePtr, (BatchRoots ?? new TArray<AUIBaseActor>()).NativePtr);
	}

	public void ExecutePlay()
	{
		__ExecutePlay_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TryStop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBatchRoots_Internal(nint @this, nint BatchRoots);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ExecutePlay_Internal(nint @this);

	static USequencePlayContext()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.SequencePlayContext");
	}

	protected USequencePlayContext(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
