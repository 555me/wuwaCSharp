using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroTencentCOSLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroTencentCOSLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetSendLogZipName_FunctionParams
	{
		[FieldOffset(0)]
		public FString ZipFileName;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetSendLogConfig_FunctionParams
	{
		[FieldOffset(0)]
		public FString SecretID;

		[FieldOffset(16)]
		public FString SecretKey;

		[FieldOffset(32)]
		public FString BucketName;

		[FieldOffset(48)]
		public FString Region;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetIsAutoSend_FunctionParams
	{
		[FieldOffset(0)]
		public bool bIsAutoSend;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetHandleFunc_FunctionParams
	{
		[FieldOffset(0)]
		public byte PrepareFunc;

		[FieldOffset(40)]
		public byte PostSend;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetFilesToSend_FunctionParams
	{
		[FieldOffset(0)]
		public byte FilePaths;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCloudPath_FunctionParams
	{
		[FieldOffset(0)]
		public FString Name;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetAdmissibleValue_FunctionParams
	{
		[FieldOffset(0)]
		public int SingleLogSizeInMb;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __SendFileToTencentCOS_FunctionParams
	{
		[FieldOffset(0)]
		public FString Path;

		[FieldOffset(16)]
		public FString RemoteURI;

		[FieldOffset(32)]
		public FString SecretID;

		[FieldOffset(48)]
		public FString SecretKey;

		[FieldOffset(64)]
		public FString BucketName;

		[FieldOffset(80)]
		public FString Region;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsSending_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsAutoSendWhenExitRunning_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetSendedFileNum_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetEngineIniPath_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetAllFileNumNeedToSend_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __EnableAuthorization_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroTencentCOSLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetSendLogZipName_NativeFunctionPtr;

	private static nint __SetSendLogConfig_NativeFunctionPtr;

	private static nint __SetIsAutoSend_NativeFunctionPtr;

	private static nint __SetHandleFunc_NativeFunctionPtr;

	private static nint __SetFilesToSend_NativeFunctionPtr;

	private static nint __SetCloudPath_NativeFunctionPtr;

	private static nint __SetAdmissibleValue_NativeFunctionPtr;

	private static nint __SendFileToTencentCOS_NativeFunctionPtr;

	private static nint __IsSending_NativeFunctionPtr;

	private static nint __IsAutoSendWhenExitRunning_NativeFunctionPtr;

	private static nint __InterruptSending_NativeFunctionPtr;

	private static nint __GetSendedFileNum_NativeFunctionPtr;

	private static nint __GetEngineIniPath_NativeFunctionPtr;

	private static nint __GetAllFileNumNeedToSend_NativeFunctionPtr;

	private static nint __EnableAutoSendWhenExit_NativeFunctionPtr;

	private static nint __EnableAuthorization_NativeFunctionPtr;

	private static nint __ClearAllProgressCallback_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void SetSendLogZipName(string ZipFileName)
	{
		__SetSendLogZipName_FunctionParams* ptr = (__SetSendLogZipName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSendLogZipName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->ZipFileName, ZipFileName);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetSendLogZipName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSendLogZipName_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetSendLogConfig(string SecretID, string SecretKey, string BucketName, string Region)
	{
		__SetSendLogConfig_FunctionParams* ptr = (__SetSendLogConfig_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSendLogConfig_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->SecretID, SecretID);
		FString.CopyFrom(&ptr->SecretKey, SecretKey);
		FString.CopyFrom(&ptr->BucketName, BucketName);
		FString.CopyFrom(&ptr->Region, Region);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetSendLogConfig_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetSendLogConfig_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetIsAutoSend(bool bIsAutoSend)
	{
		__SetIsAutoSend_FunctionParams* ptr = (__SetIsAutoSend_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetIsAutoSend_NativeFunctionPtr, ptr);
		ptr->bIsAutoSend = bIsAutoSend;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetIsAutoSend_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetHandleFunc(in FOnPrepareSendDelegate? PrepareFunc, in FOnPostSended? PostSend)
	{
		__SetHandleFunc_FunctionParams* ptr = (__SetHandleFunc_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetHandleFunc_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->PrepareFunc), PrepareFunc?.NativePtr ?? 0);
		FScriptDelegate.NativeCopy((nint)(&ptr->PostSend), PostSend?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetHandleFunc_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetHandleFunc_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetFilesToSend(in TArray<string>? FilePaths)
	{
		__SetFilesToSend_FunctionParams* ptr = (__SetFilesToSend_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetFilesToSend_NativeFunctionPtr, ptr);
		TArray<string>? obj = FilePaths;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->FilePaths));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetFilesToSend_NativeFunctionPtr, ptr);
		FilePaths?.MoveAssign((nint)(&ptr->FilePaths));
		UnrealReflectionUtils.DestroyStruct(__SetFilesToSend_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCloudPath(string Name)
	{
		__SetCloudPath_FunctionParams* ptr = (__SetCloudPath_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCloudPath_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Name, Name);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCloudPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetCloudPath_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetAdmissibleValue(int SingleLogSizeInMb)
	{
		__SetAdmissibleValue_FunctionParams* ptr = (__SetAdmissibleValue_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAdmissibleValue_NativeFunctionPtr, ptr);
		ptr->SingleLogSizeInMb = SingleLogSizeInMb;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetAdmissibleValue_NativeFunctionPtr, ptr);
	}

	public static void SendLogToTencentCOS(in FOnProgress? OnProgress)
	{
		__SendLogToTencentCOS_Internal(OnProgress?.NativePtr ?? 0);
	}

	[SkipLocalsInit]
	public unsafe static void SendFileToTencentCOS(string Path, string RemoteURI, string SecretID, string SecretKey, string BucketName, string Region)
	{
		__SendFileToTencentCOS_FunctionParams* ptr = (__SendFileToTencentCOS_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendFileToTencentCOS_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Path, Path);
		FString.CopyFrom(&ptr->RemoteURI, RemoteURI);
		FString.CopyFrom(&ptr->SecretID, SecretID);
		FString.CopyFrom(&ptr->SecretKey, SecretKey);
		FString.CopyFrom(&ptr->BucketName, BucketName);
		FString.CopyFrom(&ptr->Region, Region);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SendFileToTencentCOS_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SendFileToTencentCOS_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool IsSending()
	{
		__IsSending_FunctionParams* ptr = (__IsSending_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsSending_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsSending_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsAutoSendWhenExitRunning()
	{
		__IsAutoSendWhenExitRunning_FunctionParams* ptr = (__IsAutoSendWhenExitRunning_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsAutoSendWhenExitRunning_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsAutoSendWhenExitRunning_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void InterruptSending()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InterruptSending_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static int GetSendedFileNum()
	{
		__GetSendedFileNum_FunctionParams* ptr = (__GetSendedFileNum_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSendedFileNum_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSendedFileNum_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetEngineIniPath()
	{
		__GetEngineIniPath_FunctionParams* ptr = (__GetEngineIniPath_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEngineIniPath_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetEngineIniPath_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetEngineIniPath_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static int GetAllFileNumNeedToSend()
	{
		__GetAllFileNumNeedToSend_FunctionParams* ptr = (__GetAllFileNumNeedToSend_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllFileNumNeedToSend_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAllFileNumNeedToSend_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void EnableAutoSendWhenExit()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __EnableAutoSendWhenExit_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void EnableAuthorization(bool Enable)
	{
		__EnableAuthorization_FunctionParams* ptr = (__EnableAuthorization_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EnableAuthorization_NativeFunctionPtr, ptr);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __EnableAuthorization_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ClearAllProgressCallback()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearAllProgressCallback_NativeFunctionPtr, null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendLogToTencentCOS_Internal(nint OnProgress);

	static UKuroTencentCOSLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroTencentCOSLibrary");
	}

	protected UKuroTencentCOSLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
