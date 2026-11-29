using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroRecorderLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroRecorderLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroRecorderLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRecorderLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRecorderLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void FixTrackRowIndices(ULevelSequence? TargetSequence)
	{
		__FixTrackRowIndices_Internal(TargetSequence?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static FGuid CopyLevelSequence(ULevelSequence? SourceSequence, ULevelSequence? TargetSequence, float TimeOffset, TMap<FName, FGuid>? RetargetAttached, TSet<UClass>? IgnoreClasses, FTransform StartTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = StartTransform;
		return __CopyLevelSequence_Internal(SourceSequence?.NativePtr ?? IntPtr.Zero, TargetSequence?.NativePtr ?? IntPtr.Zero, TimeOffset, (RetargetAttached ?? new TMap<FName, FGuid>()).NativeMapPtr, (IgnoreClasses ?? new TSet<UClass>()).NativeSetPtr, in reference);
	}

	public static void ChangeAttachTrack(ULevelSequence? TargetSequence, FGuid From, FGuid To, float Time)
	{
		__ChangeAttachTrack_Internal(TargetSequence?.NativePtr ?? IntPtr.Zero, From, To, Time);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FixTrackRowIndices_Internal(nint TargetSequence);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FGuid __CopyLevelSequence_Internal(nint SourceSequence, nint TargetSequence, float TimeOffset, nint RetargetAttached, nint IgnoreClasses, in FTransform StartTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeAttachTrack_Internal(nint TargetSequence, FGuid From, FGuid To, float Time);

	static UKuroRecorderLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroRecorderLibrary");
	}

	protected UKuroRecorderLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
