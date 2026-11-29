using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSequence")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UMovieSceneSequence : UMovieSceneSignedObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneSequence";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultCompletionMode;

	internal static int __PropertyOffset_bParentContextsAreSignificant;

	internal static int __PropertyOffset_bPlayableDirectly;

	internal static int __PropertyOffset_SequenceFlags;

	public unsafe EMovieSceneCompletionMode DefaultCompletionMode
	{
		get
		{
			return *(EMovieSceneCompletionMode*)(NativePtr + __PropertyOffset_DefaultCompletionMode);
		}
		set
		{
			*(EMovieSceneCompletionMode*)(NativePtr + __PropertyOffset_DefaultCompletionMode) = value;
		}
	}

	public unsafe bool bParentContextsAreSignificant
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bParentContextsAreSignificant);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bParentContextsAreSignificant) = value;
		}
	}

	public unsafe bool bPlayableDirectly
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayableDirectly);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayableDirectly) = value;
		}
	}

	public unsafe EMovieSceneSequenceFlags SequenceFlags
	{
		get
		{
			return *(EMovieSceneSequenceFlags*)(NativePtr + __PropertyOffset_SequenceFlags);
		}
		set
		{
			*(EMovieSceneSequenceFlags*)(NativePtr + __PropertyOffset_SequenceFlags) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneSequence()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneSequence(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool HasMasterTrackTag(FName InTrackTagName, bool IncludeSubSequence)
	{
		return __HasMasterTrackTag_Internal(NativePtr, InTrackTagName, IncludeSubSequence);
	}

	public bool HasBindingTag(FName InBindingName, bool IncludeSubSequence)
	{
		return __HasBindingTag_Internal(NativePtr, InBindingName, IncludeSubSequence);
	}

	public TArray<UMovieSceneTrack> FindMasterTracksByTag(FName InTrackTagName)
	{
		return new TArray<UMovieSceneTrack>(__FindMasterTracksByTag_Internal(NativePtr, InTrackTagName), null);
	}

	public TArray<UMovieSceneTrack> FindMasterTracksByBothTags(TArray<FName>? InTrackTagNames)
	{
		return new TArray<UMovieSceneTrack>(__FindMasterTracksByBothTags_Internal(NativePtr, (InTrackTagNames ?? new TArray<FName>()).NativePtr), null);
	}

	public UMovieSceneTrack? FindMasterTrackByTag(FName InTrackTagName)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMovieSceneTrack>(__FindMasterTrackByTag_Internal(NativePtr, InTrackTagName));
	}

	public TArray<FMovieSceneObjectBindingID> FindBindingsByTag(FName InBindingName)
	{
		return new TArray<FMovieSceneObjectBindingID>(__FindBindingsByTag_Internal(NativePtr, InBindingName), null);
	}

	public TArray<FMovieSceneObjectBindingID> FindBindingsByBothTags(TArray<FName>? InBindingNames)
	{
		return new TArray<FMovieSceneObjectBindingID>(__FindBindingsByBothTags_Internal(NativePtr, (InBindingNames ?? new TArray<FName>()).NativePtr), null);
	}

	public FMovieSceneObjectBindingID FindBindingByTag(FName InBindingName)
	{
		return new FMovieSceneObjectBindingID(__FindBindingByTag_Internal(NativePtr, InBindingName), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasMasterTrackTag_Internal(nint @this, FName InTrackTagName, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasBindingTag_Internal(nint @this, FName InBindingName, bool IncludeSubSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindMasterTracksByTag_Internal(nint @this, FName InTrackTagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindMasterTracksByBothTags_Internal(nint @this, nint InTrackTagNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindMasterTrackByTag_Internal(nint @this, FName InTrackTagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindBindingsByTag_Internal(nint @this, FName InBindingName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindBindingsByBothTags_Internal(nint @this, nint InBindingNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindBindingByTag_Internal(nint @this, FName InBindingName);

	static UMovieSceneSequence()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneSequence");
	}

	protected UMovieSceneSequence(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
