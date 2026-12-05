#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroHotPatch.KuroBinPatch")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 96)]
public class UKuroBinPatch : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __BeginPatch_FunctionParams
	{
		[FieldOffset(0)]
		public FString Diff;

		[FieldOffset(16)]
		public FString OldDir;

		[FieldOffset(32)]
		public FString NewDir;
	}

	public new const string __ObjectPath = "/Script/KuroHotPatch.KuroBinPatch";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ProgressDelegate;

	private FKuroBinPatchProgress? _ProgressDelegate;

	internal static int __PropertyOffset_CompleteDelegate;

	private FKuroBinPatchComplete? _CompleteDelegate;

	private static nint __BeginPatch_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe void BeginPatch(string Diff, string OldDir, string NewDir)
	{
		__BeginPatch_FunctionParams* ptr = (__BeginPatch_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BeginPatch_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Diff, Diff);
		FString.CopyFrom(&ptr->OldDir, OldDir);
		FString.CopyFrom(&ptr->NewDir, NewDir);
		UnrealReflectionUtils.CallUFunction(NativePtr, __BeginPatch_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__BeginPatch_NativeFunctionPtr, ptr);
	}

	static UKuroBinPatch()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroHotPatch.KuroBinPatch");
	}

	protected UKuroBinPatch(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
