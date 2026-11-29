using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroTencentCOSLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroTencentCOSLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroTencentCOSLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTencentCOSLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTencentCOSLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetSendLogZipName(string ZipFileName)
	{
		FString ZipFileName2 = FString.AllocTemp(ZipFileName);
		__SetSendLogZipName_Internal(in ZipFileName2);
		FString.NativeDestruct(&ZipFileName2);
	}

	public unsafe static void SetSendLogConfig(string SecretID, string SecretKey, string BucketName, string Region)
	{
		FString SecretID2 = FString.AllocTemp(SecretID);
		FString SecretKey2 = FString.AllocTemp(SecretKey);
		FString BucketName2 = FString.AllocTemp(BucketName);
		FString Region2 = FString.AllocTemp(Region);
		__SetSendLogConfig_Internal(in SecretID2, in SecretKey2, in BucketName2, in Region2);
		FString.NativeDestruct(&SecretID2);
		FString.NativeDestruct(&SecretKey2);
		FString.NativeDestruct(&BucketName2);
		FString.NativeDestruct(&Region2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetIsAutoSend(bool bIsAutoSend);

	public static void SetHandleFunc(in FOnPrepareSendDelegate? PrepareFunc, in FOnPostSended? PostSend)
	{
		__SetHandleFunc_Internal(PrepareFunc?.NativePtr ?? 0, PostSend?.NativePtr ?? 0);
	}

	public static void SetFilesToSend(in TArray<string>? FilePaths)
	{
		__SetFilesToSend_Internal((FilePaths ?? new TArray<string>()).NativePtr);
	}

	public unsafe static void SetCloudPath(string Name)
	{
		FString Name2 = FString.AllocTemp(Name);
		__SetCloudPath_Internal(in Name2);
		FString.NativeDestruct(&Name2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAdmissibleValue(int SingleLogSizeInMb);

	public static void SendLogToTencentCOS(in FOnProgress? OnProgress)
	{
		__SendLogToTencentCOS_Internal(OnProgress?.NativePtr ?? 0);
	}

	public unsafe static void SendFileToTencentCOS(string Path, string RemoteURI, string SecretID, string SecretKey, string BucketName, string Region)
	{
		FString Path2 = FString.AllocTemp(Path);
		FString RemoteURI2 = FString.AllocTemp(RemoteURI);
		FString SecretID2 = FString.AllocTemp(SecretID);
		FString SecretKey2 = FString.AllocTemp(SecretKey);
		FString BucketName2 = FString.AllocTemp(BucketName);
		FString Region2 = FString.AllocTemp(Region);
		__SendFileToTencentCOS_Internal(in Path2, in RemoteURI2, in SecretID2, in SecretKey2, in BucketName2, in Region2);
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&RemoteURI2);
		FString.NativeDestruct(&SecretID2);
		FString.NativeDestruct(&SecretKey2);
		FString.NativeDestruct(&BucketName2);
		FString.NativeDestruct(&Region2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsSending();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsAutoSendWhenExitRunning();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void InterruptSending();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetSendedFileNum();

	public unsafe static string GetEngineIniPath()
	{
		return FString.ToStringAndDeleteNativePtr(__GetEngineIniPath_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetAllFileNumNeedToSend();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableAutoSendWhenExit();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableAuthorization(bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearAllProgressCallback();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSendLogZipName_Internal(in FString ZipFileName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSendLogConfig_Internal(in FString SecretID, in FString SecretKey, in FString BucketName, in FString Region);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHandleFunc_Internal(nint PrepareFunc, nint PostSend);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFilesToSend_Internal(nint FilePaths);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCloudPath_Internal(in FString Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendLogToTencentCOS_Internal(nint OnProgress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendFileToTencentCOS_Internal(in FString Path, in FString RemoteURI, in FString SecretID, in FString SecretKey, in FString BucketName, in FString Region);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetEngineIniPath_Internal();

	static UKuroTencentCOSLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroTencentCOSLibrary");
	}

	protected UKuroTencentCOSLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
