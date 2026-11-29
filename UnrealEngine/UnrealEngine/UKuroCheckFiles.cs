#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroHotPatch.KuroCheckFiles")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UKuroCheckFiles : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroHotPatch.KuroCheckFiles";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CheckList;

	private TArray<FKuroCheckInfoEntry>? _CheckList;

	internal static int __PropertyOffset_TmpSuffix;

	internal static int __PropertyOffset_ProgressDelegate;

	private FKuroCheckProgress? _ProgressDelegate;

	internal static int __PropertyOffset_CompleteDelegate;

	private FKuroCheckComplete? _CompleteDelegate;

	public TArray<FKuroCheckInfoEntry> CheckList
	{
		get
		{
			FastCheckIsValid();
			return _CheckList ?? (_CheckList = new TArray<FKuroCheckInfoEntry>(NativePtr + __PropertyOffset_CheckList, this));
		}
		set
		{
			CheckList.CopyAssign(value);
		}
	}

	public unsafe string TmpSuffix
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_TmpSuffix));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_TmpSuffix), value);
		}
	}

	public FKuroCheckProgress ProgressDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ProgressDelegate ?? (_ProgressDelegate = new FKuroCheckProgress(NativePtr + __PropertyOffset_ProgressDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ProgressDelegate, value?.NativePtr ?? 0);
		}
	}

	public FKuroCheckComplete CompleteDelegate
	{
		get
		{
			FastCheckIsValid();
			return _CompleteDelegate ?? (_CompleteDelegate = new FKuroCheckComplete(NativePtr + __PropertyOffset_CompleteDelegate, this));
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

	public UKuroCheckFiles()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCheckFiles(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Clear()
	{
		__Clear_Internal(NativePtr);
	}

	public void Check()
	{
		__Check_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Clear_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Check_Internal(nint @this);

	static UKuroCheckFiles()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroHotPatch.KuroCheckFiles");
	}

	protected UKuroCheckFiles(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
