using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MobilePatchingUtils.MobilePendingContent")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UMobilePendingContent : UMobileInstalledContent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/MobilePatchingUtils.MobilePendingContent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMobilePendingContent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMobilePendingContent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StartInstall(FOnContentInstallSucceeded? OnSucceeded, FOnContentInstallFailed? OnFailed)
	{
		__StartInstall_Internal(NativePtr, OnSucceeded?.NativePtr ?? 0, OnFailed?.NativePtr ?? 0);
	}

	public float GetTotalDownloadedSize()
	{
		return __GetTotalDownloadedSize_Internal(NativePtr);
	}

	public float GetRequiredDiskSpace()
	{
		return __GetRequiredDiskSpace_Internal(NativePtr);
	}

	public float GetInstallProgress()
	{
		return __GetInstallProgress_Internal(NativePtr);
	}

	public FText GetDownloadStatusText()
	{
		return new FText(__GetDownloadStatusText_Internal(NativePtr), null);
	}

	public float GetDownloadSpeed()
	{
		return __GetDownloadSpeed_Internal(NativePtr);
	}

	public float GetDownloadSize()
	{
		return __GetDownloadSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartInstall_Internal(nint @this, nint OnSucceeded, nint OnFailed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTotalDownloadedSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRequiredDiskSpace_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstallProgress_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDownloadStatusText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDownloadSpeed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDownloadSize_Internal(nint @this);

	static UMobilePendingContent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/MobilePatchingUtils.MobilePendingContent");
	}

	protected UMobilePendingContent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
