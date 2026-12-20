#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBackgroundDownload.KuroBgPrefixDownload")]
[UnrealStructLayout(120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 120)]
public class UKuroBgPrefixDownload : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBackgroundDownload.KuroBgPrefixDownload";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AllCompleteDelegate;

	private FBackgroundDownloadAllCompleteDelegate? _AllCompleteDelegate;

	internal static int __PropertyOffset_ProgressDelegate;

	private FBackgroundDownloadProgressDelegate? _ProgressDelegate;

	internal static int __PropertyOffset_ProgressDelegateNew;

	private FBackgroundDownloadProgressDelegateNew? _ProgressDelegateNew;

	internal static int __PropertyOffset_FileCompleteDelegate;

	private FBackgroundDownloadFileCompleteDelegate? _FileCompleteDelegate;

	public FBackgroundDownloadAllCompleteDelegate AllCompleteDelegate
	{
		get
		{
			FastCheckIsValid();
			return _AllCompleteDelegate ?? (_AllCompleteDelegate = new FBackgroundDownloadAllCompleteDelegate(NativePtr + __PropertyOffset_AllCompleteDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_AllCompleteDelegate, value?.NativePtr ?? 0);
		}
	}

	public FBackgroundDownloadProgressDelegate ProgressDelegate
	{
		get
		{
			FastCheckIsValid();
			return _ProgressDelegate ?? (_ProgressDelegate = new FBackgroundDownloadProgressDelegate(NativePtr + __PropertyOffset_ProgressDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ProgressDelegate, value?.NativePtr ?? 0);
		}
	}

	public FBackgroundDownloadProgressDelegateNew ProgressDelegateNew
	{
		get
		{
			FastCheckIsValid();
			return _ProgressDelegateNew ?? (_ProgressDelegateNew = new FBackgroundDownloadProgressDelegateNew(NativePtr + __PropertyOffset_ProgressDelegateNew, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_ProgressDelegateNew, value?.NativePtr ?? 0);
		}
	}

	public FBackgroundDownloadFileCompleteDelegate FileCompleteDelegate
	{
		get
		{
			FastCheckIsValid();
			return _FileCompleteDelegate ?? (_FileCompleteDelegate = new FBackgroundDownloadFileCompleteDelegate(NativePtr + __PropertyOffset_FileCompleteDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_FileCompleteDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBgPrefixDownload()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBgPrefixDownload(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void Start(string Suffix, in TArray<string>? Prefixes, in TArray<FKuroRequestDownloadInfo>? Targets, int InRetryCount, float InTimeout, bool bNewIOSApi, bool bAllowCell)
	{
		FString Suffix2 = FString.AllocTemp(Suffix);
		__Start_Internal(NativePtr, in Suffix2, (Prefixes ?? new TArray<string>()).NativePtr, (Targets ?? new TArray<FKuroRequestDownloadInfo>()).NativePtr, InRetryCount, InTimeout, bNewIOSApi, bAllowCell);
		FString.NativeDestruct(&Suffix2);
	}

	public int GetBpsSpeed()
	{
		return __GetBpsSpeed_Internal(NativePtr);
	}

	public void Continue(bool bAllowCell)
	{
		__Continue_Internal(NativePtr, bAllowCell);
	}

	public void Cancel()
	{
		__Cancel_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Start_Internal(nint @this, in FString Suffix, nint Prefixes, nint Targets, int InRetryCount, float InTimeout, bool bNewIOSApi, bool bAllowCell);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetBpsSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Continue_Internal(nint @this, bool bAllowCell);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Cancel_Internal(nint @this);

	static UKuroBgPrefixDownload()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBackgroundDownload.KuroBgPrefixDownload");
	}

	protected UKuroBgPrefixDownload(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
