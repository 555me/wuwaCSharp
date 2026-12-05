#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LevelSequence.LevelSequenceActor")]
[UnrealStructLayout(1192, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1192)]
public class ALevelSequenceActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LevelSequence.LevelSequenceActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnLevelSequenceLoaded__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_PlaybackSettings;

	private FMovieSceneSequencePlaybackSettings? _PlaybackSettings;

	internal static int __PropertyOffset_SequencePlayer;

	internal static int __PropertyOffset_LevelSequence;

	private FSoftObjectPath? _LevelSequence;

	internal static int __PropertyOffset_bAutoPlay_DEPRECATED;

	internal static byte __PropertyMask_bAutoPlay_DEPRECATED;

	internal static int __PropertyOffset_bOverrideInstanceData;

	internal static byte __PropertyMask_bOverrideInstanceData;

	internal static int __PropertyOffset_bReplicatePlayback;

	internal static byte __PropertyMask_bReplicatePlayback;

	internal static int __PropertyOffset_DefaultInstanceData;

	internal static int __PropertyOffset_bShowBurnin;

	public FMovieSceneSequencePlaybackSettings PlaybackSettings
	{
		get
		{
			FastCheckIsValid();
			return _PlaybackSettings ?? (_PlaybackSettings = new FMovieSceneSequencePlaybackSettings(NativePtr + __PropertyOffset_PlaybackSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneSequencePlaybackSettings.StaticStruct(), NativePtr + __PropertyOffset_PlaybackSettings, value.NativePtr);
		}
	}

	public unsafe ULevelSequencePlayer? SequencePlayer
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelSequencePlayer>((void**)(NativePtr + __PropertyOffset_SequencePlayer));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SequencePlayer), value);
		}
	}

	public FSoftObjectPath LevelSequence
	{
		get
		{
			FastCheckIsValid();
			return _LevelSequence ?? (_LevelSequence = new FSoftObjectPath(NativePtr + __PropertyOffset_LevelSequence, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_LevelSequence, value.NativePtr);
		}
	}

	public unsafe bool bAutoPlay_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoPlay_DEPRECATED) & __PropertyMask_bAutoPlay_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoPlay_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoPlay_DEPRECATED) & ~__PropertyMask_bAutoPlay_DEPRECATED) | (value ? __PropertyMask_bAutoPlay_DEPRECATED : 0));
		}
	}

	public unsafe bool bOverrideInstanceData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideInstanceData) & __PropertyMask_bOverrideInstanceData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideInstanceData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideInstanceData) & ~__PropertyMask_bOverrideInstanceData) | (value ? __PropertyMask_bOverrideInstanceData : 0));
		}
	}

	public unsafe bool bReplicatePlayback
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReplicatePlayback) & __PropertyMask_bReplicatePlayback) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReplicatePlayback) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReplicatePlayback) & ~__PropertyMask_bReplicatePlayback) | (value ? __PropertyMask_bReplicatePlayback : 0));
		}
	}

	public unsafe UObject? DefaultInstanceData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_DefaultInstanceData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultInstanceData), value);
		}
	}

	public unsafe bool bShowBurnin
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShowBurnin);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShowBurnin) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ALevelSequenceActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ALevelSequenceActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ShowBurnin()
	{
		__ShowBurnin_Internal(NativePtr);
	}

	public void SetTickOptimize(bool Enable, bool InCheckBindingActorVisibility, bool InSeekTicks)
	{
		__SetTickOptimize_Internal(NativePtr, Enable, InCheckBindingActorVisibility, InSeekTicks);
	}

	public void SetShouldLatentDestroy(bool bInShouldLatentDestroy)
	{
		__SetShouldLatentDestroy_Internal(NativePtr, bInShouldLatentDestroy);
	}

	public void SetSequence(ULevelSequence? InSequence)
	{
		__SetSequence_Internal(NativePtr, InSequence?.NativePtr ?? IntPtr.Zero);
	}

	public void SetReplicatePlayback(bool ReplicatePlayback)
	{
		__SetReplicatePlayback_Internal(NativePtr, ReplicatePlayback);
	}

	public void SetBindingByTag(FName BindingTag, in TArray<AActor>? Actors, bool bAllowBindingsFromAsset = false, bool IncludeSubSequence = false)
	{
		__SetBindingByTag_Internal(NativePtr, BindingTag, (Actors ?? new TArray<AActor>()).NativePtr, bAllowBindingsFromAsset, IncludeSubSequence);
	}

	public void SetBinding(FMovieSceneObjectBindingID? Binding, in TArray<AActor>? Actors, bool bAllowBindingsFromAsset = false)
	{
		__SetBinding_Internal(NativePtr, (Binding ?? new FMovieSceneObjectBindingID()).NativePtr, (Actors ?? new TArray<AActor>()).NativePtr, bAllowBindingsFromAsset);
	}

	public void ResetBindings()
	{
		__ResetBindings_Internal(NativePtr);
	}

	public void ResetBinding(FMovieSceneObjectBindingID? Binding)
	{
		__ResetBinding_Internal(NativePtr, (Binding ?? new FMovieSceneObjectBindingID()).NativePtr);
	}

	public void RemoveBindingByTag(FName Tag, AActor? Actor, bool IncludeSubSequence = false)
	{
		__RemoveBindingByTag_Internal(NativePtr, Tag, Actor?.NativePtr ?? IntPtr.Zero, IncludeSubSequence);
	}

	public void RemoveBinding(FMovieSceneObjectBindingID? Binding, AActor? Actor)
	{
		__RemoveBinding_Internal(NativePtr, (Binding ?? new FMovieSceneObjectBindingID()).NativePtr, Actor?.NativePtr ?? IntPtr.Zero);
	}

	public ULevelSequence? LoadSequence()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__LoadSequence_Internal(NativePtr));
	}

	public void HideBurnin()
	{
		__HideBurnin_Internal(NativePtr);
	}

	public bool HasBindingByTag(FName BindingTag, bool IncludeSubSequence = false)
	{
		return __HasBindingByTag_Internal(NativePtr, BindingTag, IncludeSubSequence);
	}

	public ULevelSequencePlayer? GetSequencePlayer()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequencePlayer>(__GetSequencePlayer_Internal(NativePtr));
	}

	public ULevelSequence? GetSequence()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__GetSequence_Internal(NativePtr));
	}

	public TArray<UObject> GetBindingByTagInTemplate(FName BindingTag, bool IncludeSubSequence)
	{
		return new TArray<UObject>(__GetBindingByTagInTemplate_Internal(NativePtr, BindingTag, IncludeSubSequence), null);
	}

	public TArray<UObject> GetBindingByTag(FName BindingTag, bool IncludeSubSequence = false)
	{
		return new TArray<UObject>(__GetBindingByTag_Internal(NativePtr, BindingTag, IncludeSubSequence), null);
	}

	public TArray<FMovieSceneObjectBindingID> FindNamedBindings(FName Tag)
	{
		return new TArray<FMovieSceneObjectBindingID>(__FindNamedBindings_Internal(NativePtr, Tag), null);
	}

	public FMovieSceneObjectBindingID FindNamedBinding(FName Tag)
	{
		return new FMovieSceneObjectBindingID(__FindNamedBinding_Internal(NativePtr, Tag), null);
	}

	public void AddBindingByTag(FName BindingTag, AActor? Actor, bool bAllowBindingsFromAsset = false, bool IncludeSubSequence = false)
	{
		__AddBindingByTag_Internal(NativePtr, BindingTag, Actor?.NativePtr ?? IntPtr.Zero, bAllowBindingsFromAsset, IncludeSubSequence);
	}

	public void AddBinding(FMovieSceneObjectBindingID? Binding, AActor? Actor, bool bAllowBindingsFromAsset = false)
	{
		__AddBinding_Internal(NativePtr, (Binding ?? new FMovieSceneObjectBindingID()).NativePtr, Actor?.NativePtr ?? IntPtr.Zero, bAllowBindingsFromAsset);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowBurnin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickOptimize_Internal(nint @this, bool Enable, bool InCheckBindingActorVisibility, bool InSeekTicks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShouldLatentDestroy_Internal(nint @this, bool bInShouldLatentDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSequence_Internal(nint @this, nint InSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReplicatePlayback_Internal(nint @this, bool ReplicatePlayback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBindingByTag_Internal(nint @this, FName BindingTag, nint Actors, bool bAllowBindingsFromAsset, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBinding_Internal(nint @this, nint Binding, nint Actors, bool bAllowBindingsFromAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetBindings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetBinding_Internal(nint @this, nint Binding);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveBindingByTag_Internal(nint @this, FName Tag, nint Actor, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveBinding_Internal(nint @this, nint Binding, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadSequence_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HideBurnin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasBindingByTag_Internal(nint @this, FName BindingTag, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSequencePlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSequence_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBindingByTagInTemplate_Internal(nint @this, FName BindingTag, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBindingByTag_Internal(nint @this, FName BindingTag, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindNamedBindings_Internal(nint @this, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindNamedBinding_Internal(nint @this, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddBindingByTag_Internal(nint @this, FName BindingTag, nint Actor, bool bAllowBindingsFromAsset, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddBinding_Internal(nint @this, nint Binding, nint Actor, bool bAllowBindingsFromAsset);

	static ALevelSequenceActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LevelSequence.LevelSequenceActor");
	}

	protected ALevelSequenceActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
