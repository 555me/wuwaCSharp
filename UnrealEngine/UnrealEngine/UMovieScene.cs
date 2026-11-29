#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieScene")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public class UMovieScene : UMovieSceneSignedObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieScene";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Spawnables;

	private TArray<FMovieSceneSpawnable>? _Spawnables;

	internal static int __PropertyOffset_Possessables;

	private TArray<FMovieScenePossessable>? _Possessables;

	internal static int __PropertyOffset_ObjectBindings;

	private TArray<FMovieSceneBinding>? _ObjectBindings;

	internal static int __PropertyOffset_BindingGroups;

	private TMap<FName, FMovieSceneObjectBindingIDs>? _BindingGroups;

	internal static int __PropertyOffset_MasterTracks;

	private TArray<UMovieSceneTrack>? _MasterTracks;

	internal static int __PropertyOffset_CameraCutTrack;

	internal static int __PropertyOffset_TickResolution;

	internal static int __PropertyOffset_DisplayRate;

	internal static int __PropertyOffset_CustomClockSourcePath;

	private FSoftObjectPath? _CustomClockSourcePath;

	internal static int __PropertyOffset_MarkedFrames;

	private TArray<FMovieSceneMarkedFrame>? _MarkedFrames;

	public TArray<FMovieSceneSpawnable> Spawnables
	{
		get
		{
			FastCheckIsValid();
			return _Spawnables ?? (_Spawnables = new TArray<FMovieSceneSpawnable>(NativePtr + __PropertyOffset_Spawnables, this));
		}
		set
		{
			Spawnables.CopyAssign(value);
		}
	}

	public TArray<FMovieScenePossessable> Possessables
	{
		get
		{
			FastCheckIsValid();
			return _Possessables ?? (_Possessables = new TArray<FMovieScenePossessable>(NativePtr + __PropertyOffset_Possessables, this));
		}
		set
		{
			Possessables.CopyAssign(value);
		}
	}

	public TArray<FMovieSceneBinding> ObjectBindings
	{
		get
		{
			FastCheckIsValid();
			return _ObjectBindings ?? (_ObjectBindings = new TArray<FMovieSceneBinding>(NativePtr + __PropertyOffset_ObjectBindings, this));
		}
		set
		{
			ObjectBindings.CopyAssign(value);
		}
	}

	public TMap<FName, FMovieSceneObjectBindingIDs> BindingGroups
	{
		get
		{
			FastCheckIsValid();
			return _BindingGroups ?? (_BindingGroups = new TMap<FName, FMovieSceneObjectBindingIDs>(NativePtr + __PropertyOffset_BindingGroups, this));
		}
		set
		{
			BindingGroups.CopyAssign(value);
		}
	}

	public TArray<UMovieSceneTrack> MasterTracks
	{
		get
		{
			FastCheckIsValid();
			return _MasterTracks ?? (_MasterTracks = new TArray<UMovieSceneTrack>(NativePtr + __PropertyOffset_MasterTracks, this));
		}
		set
		{
			MasterTracks.CopyAssign(value);
		}
	}

	public unsafe UMovieSceneTrack? CameraCutTrack
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneTrack>((void**)(NativePtr + __PropertyOffset_CameraCutTrack));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CameraCutTrack), value);
		}
	}

	public unsafe FFrameRate TickResolution
	{
		get
		{
			return *(FFrameRate*)(NativePtr + __PropertyOffset_TickResolution);
		}
		set
		{
			*(FFrameRate*)(NativePtr + __PropertyOffset_TickResolution) = value;
		}
	}

	public unsafe FFrameRate DisplayRate
	{
		get
		{
			return *(FFrameRate*)(NativePtr + __PropertyOffset_DisplayRate);
		}
		set
		{
			*(FFrameRate*)(NativePtr + __PropertyOffset_DisplayRate) = value;
		}
	}

	public FSoftObjectPath CustomClockSourcePath
	{
		get
		{
			FastCheckIsValid();
			return _CustomClockSourcePath ?? (_CustomClockSourcePath = new FSoftObjectPath(NativePtr + __PropertyOffset_CustomClockSourcePath, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_CustomClockSourcePath, value.NativePtr);
		}
	}

	public TArray<FMovieSceneMarkedFrame> MarkedFrames
	{
		get
		{
			FastCheckIsValid();
			return _MarkedFrames ?? (_MarkedFrames = new TArray<FMovieSceneMarkedFrame>(NativePtr + __PropertyOffset_MarkedFrames, this));
		}
		set
		{
			MarkedFrames.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieScene()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieScene(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public TArray<FName> AllTrackTags()
	{
		return new TArray<FName>(__AllTrackTags_Internal(NativePtr), null);
	}

	public TArray<FName> AllTags()
	{
		return new TArray<FName>(__AllTags_Internal(NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AllTrackTags_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AllTags_Internal(nint @this);

	static UMovieScene()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieScene");
	}

	protected UMovieScene(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
