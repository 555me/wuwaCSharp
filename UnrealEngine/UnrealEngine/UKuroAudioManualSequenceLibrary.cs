using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudio.KuroAudioManualSequenceLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAudioManualSequenceLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudio.KuroAudioManualSequenceLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAudioManualSequenceLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAudioManualSequenceLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void TearDown(UMovieSceneSequencePlayer? Player)
	{
		__TearDown_Internal(Player?.NativePtr ?? IntPtr.Zero);
	}

	public static void Pause(UMovieSceneSequencePlayer? Player)
	{
		__Pause_Internal(Player?.NativePtr ?? IntPtr.Zero);
	}

	public static void Execute(UMovieSceneSequencePlayer? Player, bool bIsAdvancing)
	{
		__Execute_Internal(Player?.NativePtr ?? IntPtr.Zero, bIsAdvancing);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TearDown_Internal(nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Pause_Internal(nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Execute_Internal(nint Player, bool bIsAdvancing);

	static UKuroAudioManualSequenceLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudio.KuroAudioManualSequenceLibrary");
	}

	protected UKuroAudioManualSequenceLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
