#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.SequencerManager")]
[UnrealStructLayout(432, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 432)]
public class USequencerManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.SequencerManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BatchPlayContexts;

	private TArray<USequencePlayContext>? _BatchPlayContexts;

	internal static int __PropertyOffset_TransientSyncParamContext;

	public TArray<USequencePlayContext> BatchPlayContexts
	{
		get
		{
			FastCheckIsValid();
			return _BatchPlayContexts ?? (_BatchPlayContexts = new TArray<USequencePlayContext>(NativePtr + __PropertyOffset_BatchPlayContexts, this));
		}
		set
		{
			BatchPlayContexts.CopyAssign(value);
		}
	}

	public unsafe USequencePlayContext? TransientSyncParamContext
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USequencePlayContext>((void**)(NativePtr + __PropertyOffset_TransientSyncParamContext));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TransientSyncParamContext), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USequencerManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USequencerManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetGlobalPlayRate(float NewPlayRate)
	{
		__SetGlobalPlayRate_Internal(NativePtr, NewPlayRate);
	}

	public static void LoadSequenceAssetAsync(UObject? Context, in FSoftObjectPath? Path, in FSequenceLoadedEvent? OnLoad)
	{
		__LoadSequenceAssetAsync_Internal(Context?.NativePtr ?? IntPtr.Zero, (Path ?? new FSoftObjectPath()).NativePtr, OnLoad?.NativePtr ?? 0);
	}

	public float GetGlobalPlayRate()
	{
		return __GetGlobalPlayRate_Internal(NativePtr);
	}

	public static USequencePlayContext? GetBatchPlayContext(UObject? Context)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USequencePlayContext>(__GetBatchPlayContext_Internal(Context?.NativePtr ?? IntPtr.Zero));
	}

	public void ClearInvalidBind(ALevelSequenceActor? SeqActor)
	{
		__ClearInvalidBind_Internal(NativePtr, SeqActor?.NativePtr ?? IntPtr.Zero);
	}

	public static ALevelSequenceActor? BatchPlaySequenceOnActors(UObject? Context, in FSoftObjectPath? SequencePath, in TArray<AUIBaseActor>? BatchRoots, in FMovieSceneSequencePlaybackSettings? PlaySetting)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ALevelSequenceActor>(__BatchPlaySequenceOnActors_Internal(Context?.NativePtr ?? IntPtr.Zero, (SequencePath ?? new FSoftObjectPath()).NativePtr, (BatchRoots ?? new TArray<AUIBaseActor>()).NativePtr, (PlaySetting ?? new FMovieSceneSequencePlaybackSettings()).NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalPlayRate_Internal(nint @this, float NewPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LoadSequenceAssetAsync_Internal(nint Context, nint Path, nint OnLoad);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGlobalPlayRate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBatchPlayContext_Internal(nint Context);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearInvalidBind_Internal(nint @this, nint SeqActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __BatchPlaySequenceOnActors_Internal(nint Context, nint SequencePath, nint BatchRoots, nint PlaySetting);

	static USequencerManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.SequencerManager");
	}

	protected USequencerManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
