#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroHotPatch.KuroLauncherLibrary")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKuroLauncherLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroHotPatch.KuroLauncherLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PreloadBp;

	private TSet<UObject>? _PreloadBp;

	public TSet<UObject> PreloadBp
	{
		get
		{
			FastCheckIsValid();
			return _PreloadBp ?? (_PreloadBp = new TSet<UObject>(NativePtr + __PropertyOffset_PreloadBp, this));
		}
		set
		{
			PreloadBp.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroLauncherLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroLauncherLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void WillClearPatchPaks();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ShouldDestroyCSharpEnvOnClearPatch();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetRestartApp(byte RestartType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetPrecompileShaderBatchMode(int Mode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResumeCompileShader();

	public unsafe static void RestartApplication(string ScriptContent)
	{
		FString ScriptContent2 = FString.AllocTemp(ScriptContent);
		__RestartApplication_Internal(in ScriptContent2);
		FString.NativeDestruct(&ScriptContent2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool RestartAfterClearPatch();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetLauncher();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ReloadShaderLibrary();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void PreloadRequiredBp();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte NeedRestartApp();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NeedHotPatch();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NeedClearPatchPaks();

	public unsafe static bool MoveFile(string DstPath, string SrcPath)
	{
		FString DstPath2 = FString.AllocTemp(DstPath);
		FString SrcPath2 = FString.AllocTemp(SrcPath);
		bool result = __MoveFile_Internal(in DstPath2, in SrcPath2);
		FString.NativeDestruct(&DstPath2);
		FString.NativeDestruct(&SrcPath2);
		return result;
	}

	public unsafe static bool MakeDirectory(string DirPath)
	{
		FString DirPath2 = FString.AllocTemp(DirPath);
		bool result = __MakeDirectory_Internal(in DirPath2);
		FString.NativeDestruct(&DirPath2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LogoutToLauncher();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsStartupMountSuccess();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsSeparateVideo();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsLocalPackaging();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsFirstIntoLauncher();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEnableOptionalPackage();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetTotalPrecompileShaders();

	public unsafe static long GetTotalAndFreeSpace(string CheckPath, ref long FreeSize)
	{
		FString CheckPath2 = FString.AllocTemp(CheckPath);
		fixed (long* ptr = &FreeSize)
		{
			void* ptr2 = ptr;
			long result = __GetTotalAndFreeSpace_Internal(in CheckPath2, ref FreeSize);
			FString.NativeDestruct(&CheckPath2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetRemainPrecompileShaders();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte GetNetworkConnectionType();

	public static void GetMountedPaks(ref TArray<string>? OutPakFilenames)
	{
		__GetMountedPaks_Internal((OutPakFilenames ?? new TArray<string>()).NativePtr);
	}

	public unsafe static bool GetGConfigString(string Section, string Key, ref string OutStr)
	{
		FString Section2 = FString.AllocTemp(Section);
		FString Key2 = FString.AllocTemp(Key);
		FString OutStr2 = FString.AllocTemp(OutStr);
		bool result = __GetGConfigString_Internal(in Section2, in Key2, ref OutStr2);
		FString.NativeDestruct(&Section2);
		FString.NativeDestruct(&Key2);
		OutStr = FString.ToString(in OutStr2);
		FString.NativeDestruct(&OutStr2);
		return result;
	}

	public unsafe static long GetFileSize(string FilePath)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		long result = __GetFileSize_Internal(in FilePath2);
		FString.NativeDestruct(&FilePath2);
		return result;
	}

	public unsafe static bool GetConfig(string Key, string DefaultValue, ref string OutStr)
	{
		FString Key2 = FString.AllocTemp(Key);
		FString DefaultValue2 = FString.AllocTemp(DefaultValue);
		FString OutStr2 = FString.AllocTemp(OutStr);
		bool result = __GetConfig_Internal(in Key2, in DefaultValue2, ref OutStr2);
		FString.NativeDestruct(&Key2);
		FString.NativeDestruct(&DefaultValue2);
		OutStr = FString.ToString(in OutStr2);
		FString.NativeDestruct(&OutStr2);
		return result;
	}

	public unsafe static string GetAppVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppVersion_Internal());
	}

	public unsafe static string GetAppReleaseType()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppReleaseType_Internal());
	}

	public unsafe static string GetAppParallel()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppParallel_Internal());
	}

	public unsafe static string GetAppInternalUseType()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppInternalUseType_Internal());
	}

	public unsafe static string GetAppChangeList()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAppChangeList_Internal());
	}

	public unsafe static string GameSavedDir()
	{
		return FString.ToStringAndDeleteNativePtr(__GameSavedDir_Internal());
	}

	public unsafe static bool Encrypt(string InPlain, ref string OutCipher)
	{
		FString InPlain2 = FString.AllocTemp(InPlain);
		FString OutCipher2 = FString.AllocTemp(OutCipher);
		bool result = __Encrypt_Internal(in InPlain2, ref OutCipher2);
		FString.NativeDestruct(&InPlain2);
		OutCipher = FString.ToString(in OutCipher2);
		FString.NativeDestruct(&OutCipher2);
		return result;
	}

	public unsafe static bool DoesDiskHaveEnoughSpace(string CheckPath, long CheckSize)
	{
		FString CheckPath2 = FString.AllocTemp(CheckPath);
		bool result = __DoesDiskHaveEnoughSpace_Internal(in CheckPath2, CheckSize);
		FString.NativeDestruct(&CheckPath2);
		return result;
	}

	public unsafe static bool DeleteFile(string FilePath)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		bool result = __DeleteFile_Internal(in FilePath2);
		FString.NativeDestruct(&FilePath2);
		return result;
	}

	public unsafe static bool DeleteDirectory(string DirPath)
	{
		FString DirPath2 = FString.AllocTemp(DirPath);
		bool result = __DeleteDirectory_Internal(in DirPath2);
		FString.NativeDestruct(&DirPath2);
		return result;
	}

	public unsafe static bool Decrypt(string InCipher, ref string OutPlain)
	{
		FString InCipher2 = FString.AllocTemp(InCipher);
		FString OutPlain2 = FString.AllocTemp(OutPlain);
		bool result = __Decrypt_Internal(in InCipher2, ref OutPlain2);
		FString.NativeDestruct(&InCipher2);
		OutPlain = FString.ToString(in OutPlain2);
		FString.NativeDestruct(&OutPlain2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CreateRestartFile();

	public unsafe static bool CopyFile(string DstPath, string SrcPath)
	{
		FString DstPath2 = FString.AllocTemp(DstPath);
		FString SrcPath2 = FString.AllocTemp(SrcPath);
		bool result = __CopyFile_Internal(in DstPath2, in SrcPath2);
		FString.NativeDestruct(&DstPath2);
		FString.NativeDestruct(&SrcPath2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CloseShaderLibrary();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearPatchPaks();

	public unsafe static bool CheckFileSha1(string FilePath, string CheckSha1Hash)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		FString CheckSha1Hash2 = FString.AllocTemp(CheckSha1Hash);
		bool result = __CheckFileSha1_Internal(in FilePath2, in CheckSha1Hash2);
		FString.NativeDestruct(&FilePath2);
		FString.NativeDestruct(&CheckSha1Hash2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartApplication_Internal(in FString ScriptContent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MoveFile_Internal(in FString DstPath, in FString SrcPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MakeDirectory_Internal(in FString DirPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetTotalAndFreeSpace_Internal(in FString CheckPath, ref long FreeSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetMountedPaks_Internal(nint OutPakFilenames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetGConfigString_Internal(in FString Section, in FString Key, ref FString OutStr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetFileSize_Internal(in FString FilePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetConfig_Internal(in FString Key, in FString DefaultValue, ref FString OutStr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppReleaseType_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppParallel_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppInternalUseType_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAppChangeList_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GameSavedDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Encrypt_Internal(in FString InPlain, ref FString OutCipher);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DoesDiskHaveEnoughSpace_Internal(in FString CheckPath, long CheckSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeleteFile_Internal(in FString FilePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeleteDirectory_Internal(in FString DirPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Decrypt_Internal(in FString InCipher, ref FString OutPlain);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CopyFile_Internal(in FString DstPath, in FString SrcPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckFileSha1_Internal(in FString FilePath, in FString CheckSha1Hash);

	static UKuroLauncherLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroHotPatch.KuroLauncherLibrary");
	}

	protected UKuroLauncherLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
