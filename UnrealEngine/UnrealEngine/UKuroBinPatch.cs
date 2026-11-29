#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroHotPatch.KuroBinPatch")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public class UKuroBinPatch : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroHotPatch.KuroBinPatch";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ProgressDelegate;

	private FKuroBinPatchProgress? _ProgressDelegate;

	internal static int __PropertyOffset_CompleteDelegate;

	private FKuroBinPatchComplete? _CompleteDelegate;

	public FKuroBinPatchProgress ProgressDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ProgressDelegate ?? (_ProgressDelegate = new FKuroBinPatchProgress(NativePtr + __PropertyOffset_ProgressDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ProgressDelegate, value?.NativePtr ?? 0);
		}
	}

	public FKuroBinPatchComplete CompleteDelegate
	{
		get
		{
			FastCheckIsValid();
			return _CompleteDelegate ?? (_CompleteDelegate = new FKuroBinPatchComplete(NativePtr + __PropertyOffset_CompleteDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_CompleteDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBinPatch()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBinPatch(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void BeginPatch(string Diff, string OldDir, string NewDir)
	{
		FString Diff2 = FString.AllocTemp(Diff);
		FString OldDir2 = FString.AllocTemp(OldDir);
		FString NewDir2 = FString.AllocTemp(NewDir);
		__BeginPatch_Internal(NativePtr, in Diff2, in OldDir2, in NewDir2);
		FString.NativeDestruct(&Diff2);
		FString.NativeDestruct(&OldDir2);
		FString.NativeDestruct(&NewDir2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BeginPatch_Internal(nint @this, in FString Diff, in FString OldDir, in FString NewDir);

	static UKuroBinPatch()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroHotPatch.KuroBinPatch");
	}

	protected UKuroBinPatch(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
