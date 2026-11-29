#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneFolder")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UMovieSceneFolder : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneFolder";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FolderName;

	internal static int __PropertyOffset_ChildFolders;

	private TArray<UMovieSceneFolder>? _ChildFolders;

	internal static int __PropertyOffset_ChildMasterTracks;

	private TArray<UMovieSceneTrack>? _ChildMasterTracks;

	internal static int __PropertyOffset_ChildObjectBindingStrings;

	private TArray<string>? _ChildObjectBindingStrings;

	public unsafe FName FolderName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_FolderName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_FolderName) = value;
		}
	}

	public TArray<UMovieSceneFolder> ChildFolders
	{
		get
		{
			FastCheckIsValid();
			return _ChildFolders ?? (_ChildFolders = new TArray<UMovieSceneFolder>(NativePtr + __PropertyOffset_ChildFolders, this));
		}
		set
		{
			ChildFolders.CopyAssign(value);
		}
	}

	public TArray<UMovieSceneTrack> ChildMasterTracks
	{
		get
		{
			FastCheckIsValid();
			return _ChildMasterTracks ?? (_ChildMasterTracks = new TArray<UMovieSceneTrack>(NativePtr + __PropertyOffset_ChildMasterTracks, this));
		}
		set
		{
			ChildMasterTracks.CopyAssign(value);
		}
	}

	public TArray<string> ChildObjectBindingStrings
	{
		get
		{
			FastCheckIsValid();
			return _ChildObjectBindingStrings ?? (_ChildObjectBindingStrings = new TArray<string>(NativePtr + __PropertyOffset_ChildObjectBindingStrings, this));
		}
		set
		{
			ChildObjectBindingStrings.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneFolder()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneFolder(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMovieSceneFolder()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneFolder");
	}

	protected UMovieSceneFolder(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
