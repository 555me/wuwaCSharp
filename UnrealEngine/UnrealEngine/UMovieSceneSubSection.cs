#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieScene.MovieSceneSubSection")]
[UnrealStructLayout(464, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 464)]
public class UMovieSceneSubSection : UMovieSceneSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieScene.MovieSceneSubSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Parameters;

	private FMovieSceneSectionParameters? _Parameters;

	internal static int __PropertyOffset_StartOffset_DEPRECATED;

	internal static int __PropertyOffset_TimeScale_DEPRECATED;

	internal static int __PropertyOffset_PrerollTime_DEPRECATED;

	internal static int __PropertyOffset_SubSequence;

	internal static int __PropertyOffset_ActorToRecord;

	internal static int __PropertyOffset_TargetSequenceName;

	public FMovieSceneSectionParameters Parameters
	{
		get
		{
			FastCheckIsValid();
			return _Parameters ?? (_Parameters = new FMovieSceneSectionParameters(NativePtr + __PropertyOffset_Parameters, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMovieSceneSectionParameters.StaticStruct(), NativePtr + __PropertyOffset_Parameters, value.NativePtr);
		}
	}

	public unsafe float StartOffset_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StartOffset_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StartOffset_DEPRECATED) = value;
		}
	}

	public unsafe float TimeScale_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TimeScale_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TimeScale_DEPRECATED) = value;
		}
	}

	public unsafe float PrerollTime_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrerollTime_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrerollTime_DEPRECATED) = value;
		}
	}

	public unsafe UMovieSceneSequence? SubSequence
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMovieSceneSequence>((void**)(NativePtr + __PropertyOffset_SubSequence));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SubSequence), value);
		}
	}

	public unsafe TLazyObjectPtr<AActor> ActorToRecord
	{
		get
		{
			return *(TLazyObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ActorToRecord);
		}
		set
		{
			*(TLazyObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ActorToRecord) = value;
		}
	}

	public unsafe string TargetSequenceName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_TargetSequenceName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_TargetSequenceName), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneSubSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneSubSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSequence(UMovieSceneSequence? Sequence)
	{
		__SetSequence_Internal(NativePtr, Sequence?.NativePtr ?? IntPtr.Zero);
	}

	public UMovieSceneSequence? GetSequence()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMovieSceneSequence>(__GetSequence_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSequence_Internal(nint @this, nint Sequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSequence_Internal(nint @this);

	static UMovieSceneSubSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieScene.MovieSceneSubSection");
	}

	protected UMovieSceneSubSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
