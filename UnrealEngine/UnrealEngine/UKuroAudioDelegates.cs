using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAudio.KuroAudioDelegates")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroAudioDelegates : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAudio.KuroAudioDelegates";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroAudioDelegates()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroAudioDelegates(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnbindAudioResumeDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnbindAudioPauseDelegate();

	public static void SetAudioResumeDelegate(in FKuroAudioResumeDelegate? InDelegate)
	{
		__SetAudioResumeDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public static void SetAudioPauseDelegate(in FKuroAudioPauseDelegate? InDelegate)
	{
		__SetAudioPauseDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAudioResumeDelegate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAudioPauseDelegate_Internal(nint InDelegate);

	static UKuroAudioDelegates()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAudio.KuroAudioDelegates");
	}

	protected UKuroAudioDelegates(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
