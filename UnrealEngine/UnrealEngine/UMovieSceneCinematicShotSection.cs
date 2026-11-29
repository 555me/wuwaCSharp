#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneCinematicShotSection")]
[UnrealStructLayout(512, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 512)]
public class UMovieSceneCinematicShotSection : UMovieSceneSubSection, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneCinematicShotSection";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ShotDisplayName;

	internal static int __PropertyOffset_DisplayName_DEPRECATED;

	private FText? _DisplayName_DEPRECATED;

	public unsafe string ShotDisplayName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ShotDisplayName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ShotDisplayName), value);
		}
	}

	public unsafe FText DisplayName_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _DisplayName_DEPRECATED ?? (_DisplayName_DEPRECATED = new FText(NativePtr + __PropertyOffset_DisplayName_DEPRECATED, this));
		}
		set
		{
			FText.NativeCopy((void*)(NativePtr + __PropertyOffset_DisplayName_DEPRECATED), (void*)value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMovieSceneCinematicShotSection()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMovieSceneCinematicShotSection(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetShotDisplayName(string InShotDisplayName)
	{
		FString InShotDisplayName2 = FString.AllocTemp(InShotDisplayName);
		__SetShotDisplayName_Internal(NativePtr, in InShotDisplayName2);
		FString.NativeDestruct(&InShotDisplayName2);
	}

	public unsafe string GetShotDisplayName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetShotDisplayName_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShotDisplayName_Internal(nint @this, in FString InShotDisplayName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetShotDisplayName_Internal(nint @this);

	static UMovieSceneCinematicShotSection()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MovieSceneTracks.MovieSceneCinematicShotSection");
	}

	protected UMovieSceneCinematicShotSection(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
