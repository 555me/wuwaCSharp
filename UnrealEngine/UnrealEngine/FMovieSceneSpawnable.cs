#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSpawnable")]
[UnrealStructLayout(160, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 160)]
public class FMovieSceneSpawnable : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieScene.MovieSceneSpawnable";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SpawnTransform;

	internal static int __PropertyOffset_Tags;

	private TArray<FName>? _Tags;

	internal static int __PropertyOffset_bContinuouslyRespawn;

	internal static int __PropertyOffset_bEvaluateTracksWhenNotSpawned;

	internal static int __PropertyOffset_Guid;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_ObjectTemplate;

	internal static int __PropertyOffset_ChildPossessables;

	private TArray<FGuid>? _ChildPossessables;

	internal static int __PropertyOffset_LevelName;

	public unsafe FTransform SpawnTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_SpawnTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_SpawnTransform) = value;
		}
	}

	public TArray<FName> Tags
	{
		get
		{
			FastCheckIsValid();
			return _Tags ?? (_Tags = new TArray<FName>(NativePtr + __PropertyOffset_Tags, MemoryOwner ?? this));
		}
		set
		{
			Tags.CopyAssign(value);
		}
	}

	public unsafe bool bContinuouslyRespawn
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bContinuouslyRespawn);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bContinuouslyRespawn) = value;
		}
	}

	public unsafe bool bEvaluateTracksWhenNotSpawned
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEvaluateTracksWhenNotSpawned);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEvaluateTracksWhenNotSpawned) = value;
		}
	}

	public unsafe FGuid Guid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_Guid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_Guid) = value;
		}
	}

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe UObject? ObjectTemplate
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_ObjectTemplate));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ObjectTemplate), value);
		}
	}

	public TArray<FGuid> ChildPossessables
	{
		get
		{
			FastCheckIsValid();
			return _ChildPossessables ?? (_ChildPossessables = new TArray<FGuid>(NativePtr + __PropertyOffset_ChildPossessables, MemoryOwner ?? this));
		}
		set
		{
			ChildPossessables.CopyAssign(value);
		}
	}

	public unsafe FName LevelName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_LevelName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_LevelName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieScene.MovieSceneSpawnable", ref _ScriptStructPtr);
	}

	public FMovieSceneSpawnable()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneSpawnable(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneSpawnable(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneSpawnable(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneSpawnable(Pointer, MemoryOwner);
	}
}
