using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroHotPatch.DownloaderProxy")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UDownloaderProxy : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroHotPatch.DownloaderProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDownloaderProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDownloaderProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnbindCallback()
	{
		__UnbindCallback_Internal(NativePtr);
	}

	public unsafe void Start(string Url, string SavePath, string Suffix, long InFileSize, float InLimitTime, bool bForceNew, bool InCache, string Sha1, float InTimeout, bool bNewTick)
	{
		FString Url2 = FString.AllocTemp(Url);
		FString SavePath2 = FString.AllocTemp(SavePath);
		FString Suffix2 = FString.AllocTemp(Suffix);
		FString Sha2 = FString.AllocTemp(Sha1);
		__Start_Internal(NativePtr, in Url2, in SavePath2, in Suffix2, InFileSize, InLimitTime, bForceNew, InCache, in Sha2, InTimeout, bNewTick);
		FString.NativeDestruct(&Url2);
		FString.NativeDestruct(&SavePath2);
		FString.NativeDestruct(&Suffix2);
		FString.NativeDestruct(&Sha2);
	}

	public void SetProgressCallback(FKuroDownloadProgress? InCb)
	{
		__SetProgressCallback_Internal(NativePtr, InCb?.NativePtr ?? 0);
	}

	public void SetCompleteCallback(FKuroDownloadComplete? InCb)
	{
		__SetCompleteCallback_Internal(NativePtr, InCb?.NativePtr ?? 0);
	}

	public bool HasComplete()
	{
		return __HasComplete_Internal(NativePtr);
	}

	public float GetTotalDownloadTime()
	{
		return __GetTotalDownloadTime_Internal(NativePtr);
	}

	public long GetSavedSize()
	{
		return __GetSavedSize_Internal(NativePtr);
	}

	public long GetReceivedSize()
	{
		return __GetReceivedSize_Internal(NativePtr);
	}

	public long GetContentLength()
	{
		return __GetContentLength_Internal(NativePtr);
	}

	public void Cancel()
	{
		__Cancel_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnbindCallback_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Start_Internal(nint @this, in FString Url, in FString SavePath, in FString Suffix, long InFileSize, float InLimitTime, bool bForceNew, bool InCache, in FString Sha1, float InTimeout, bool bNewTick);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetProgressCallback_Internal(nint @this, nint InCb);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCompleteCallback_Internal(nint @this, nint InCb);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasComplete_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTotalDownloadTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetSavedSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetReceivedSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetContentLength_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Cancel_Internal(nint @this);

	static UDownloaderProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroHotPatch.DownloaderProxy");
	}

	protected UDownloaderProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
