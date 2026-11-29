using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BlueprintPathsLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UBlueprintPathsLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BlueprintPathsLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBlueprintPathsLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBlueprintPathsLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static string VideoCaptureDir()
	{
		return FString.ToStringAndDeleteNativePtr(__VideoCaptureDir_Internal());
	}

	public unsafe static void ValidatePath(string InPath, ref bool bDidSucceed, ref FText OutReason)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		fixed (bool* ptr = &bDidSucceed)
		{
			void* ptr2 = ptr;
			__ValidatePath_Internal(in InPath2, ref bDidSucceed, OutReason?.NativePtr ?? IntPtr.Zero);
			FString.NativeDestruct(&InPath2);
		}
	}

	public unsafe static void Split(string InPath, ref string PathPart, ref string FilenamePart, ref string ExtensionPart)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString PathPart2 = FString.AllocTemp(PathPart);
		FString FilenamePart2 = FString.AllocTemp(FilenamePart);
		FString ExtensionPart2 = FString.AllocTemp(ExtensionPart);
		__Split_Internal(in InPath2, ref PathPart2, ref FilenamePart2, ref ExtensionPart2);
		FString.NativeDestruct(&InPath2);
		PathPart = FString.ToString(in PathPart2);
		FString.NativeDestruct(&PathPart2);
		FilenamePart = FString.ToString(in FilenamePart2);
		FString.NativeDestruct(&FilenamePart2);
		ExtensionPart = FString.ToString(in ExtensionPart2);
		FString.NativeDestruct(&ExtensionPart2);
	}

	public unsafe static string SourceConfigDir()
	{
		return FString.ToStringAndDeleteNativePtr(__SourceConfigDir_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ShouldSaveToUserDir();

	public unsafe static string ShaderWorkingDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ShaderWorkingDir_Internal());
	}

	public unsafe static void SetProjectFilePath(string NewGameProjectFilePath)
	{
		FString NewGameProjectFilePath2 = FString.AllocTemp(NewGameProjectFilePath);
		__SetProjectFilePath_Internal(in NewGameProjectFilePath2);
		FString.NativeDestruct(&NewGameProjectFilePath2);
	}

	public unsafe static string SetExtension(string InPath, string InNewExtension)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString InNewExtension2 = FString.AllocTemp(InNewExtension);
		string result = FString.ToStringAndDeleteNativePtr(__SetExtension_Internal(in InPath2, in InNewExtension2));
		FString.NativeDestruct(&InPath2);
		FString.NativeDestruct(&InNewExtension2);
		return result;
	}

	public unsafe static string ScreenShotDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ScreenShotDir_Internal());
	}

	public unsafe static string SandboxesDir()
	{
		return FString.ToStringAndDeleteNativePtr(__SandboxesDir_Internal());
	}

	public unsafe static string RootDir()
	{
		return FString.ToStringAndDeleteNativePtr(__RootDir_Internal());
	}

	public unsafe static void RemoveDuplicateSlashes(string InPath, ref string OutPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString OutPath2 = FString.AllocTemp(OutPath);
		__RemoveDuplicateSlashes_Internal(in InPath2, ref OutPath2);
		FString.NativeDestruct(&InPath2);
		OutPath = FString.ToString(in OutPath2);
		FString.NativeDestruct(&OutPath2);
	}

	public unsafe static string ProjectUserDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectUserDir_Internal());
	}

	public unsafe static string ProjectSavedDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectSavedDir_Internal());
	}

	public unsafe static string ProjectPluginsDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectPluginsDir_Internal());
	}

	public unsafe static string ProjectPersistentDownloadDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectPersistentDownloadDir_Internal());
	}

	public unsafe static string ProjectModsDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectModsDir_Internal());
	}

	public unsafe static string ProjectLogDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectLogDir_Internal());
	}

	public unsafe static string ProjectIntermediateDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectIntermediateDir_Internal());
	}

	public unsafe static string ProjectDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectDir_Internal());
	}

	public unsafe static string ProjectContentDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectContentDir_Internal());
	}

	public unsafe static string ProjectConfigDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProjectConfigDir_Internal());
	}

	public unsafe static string ProfilingDir()
	{
		return FString.ToStringAndDeleteNativePtr(__ProfilingDir_Internal());
	}

	public unsafe static void NormalizeFilename(string InPath, ref string OutPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString OutPath2 = FString.AllocTemp(OutPath);
		__NormalizeFilename_Internal(in InPath2, ref OutPath2);
		FString.NativeDestruct(&InPath2);
		OutPath = FString.ToString(in OutPath2);
		FString.NativeDestruct(&OutPath2);
	}

	public unsafe static void NormalizeDirectoryName(string InPath, ref string OutPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString OutPath2 = FString.AllocTemp(OutPath);
		__NormalizeDirectoryName_Internal(in InPath2, ref OutPath2);
		FString.NativeDestruct(&InPath2);
		OutPath = FString.ToString(in OutPath2);
		FString.NativeDestruct(&OutPath2);
	}

	public unsafe static string MakeValidFileName(string InString, string InReplacementChar = "")
	{
		FString InString2 = FString.AllocTemp(InString);
		FString InReplacementChar2 = FString.AllocTemp(InReplacementChar);
		string result = FString.ToStringAndDeleteNativePtr(__MakeValidFileName_Internal(in InString2, in InReplacementChar2));
		FString.NativeDestruct(&InString2);
		FString.NativeDestruct(&InReplacementChar2);
		return result;
	}

	public unsafe static void MakeStandardFilename(string InPath, ref string OutPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString OutPath2 = FString.AllocTemp(OutPath);
		__MakeStandardFilename_Internal(in InPath2, ref OutPath2);
		FString.NativeDestruct(&InPath2);
		OutPath = FString.ToString(in OutPath2);
		FString.NativeDestruct(&OutPath2);
	}

	public unsafe static void MakePlatformFilename(string InPath, ref string OutPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString OutPath2 = FString.AllocTemp(OutPath);
		__MakePlatformFilename_Internal(in InPath2, ref OutPath2);
		FString.NativeDestruct(&InPath2);
		OutPath = FString.ToString(in OutPath2);
		FString.NativeDestruct(&OutPath2);
	}

	public unsafe static bool MakePathRelativeTo(string InPath, string InRelativeTo, ref string OutPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString InRelativeTo2 = FString.AllocTemp(InRelativeTo);
		FString OutPath2 = FString.AllocTemp(OutPath);
		bool result = __MakePathRelativeTo_Internal(in InPath2, in InRelativeTo2, ref OutPath2);
		FString.NativeDestruct(&InPath2);
		FString.NativeDestruct(&InRelativeTo2);
		OutPath = FString.ToString(in OutPath2);
		FString.NativeDestruct(&OutPath2);
		return result;
	}

	public unsafe static string LaunchDir()
	{
		return FString.ToStringAndDeleteNativePtr(__LaunchDir_Internal());
	}

	public unsafe static bool IsSamePath(string PathA, string PathB)
	{
		FString PathA2 = FString.AllocTemp(PathA);
		FString PathB2 = FString.AllocTemp(PathB);
		bool result = __IsSamePath_Internal(in PathA2, in PathB2);
		FString.NativeDestruct(&PathA2);
		FString.NativeDestruct(&PathB2);
		return result;
	}

	public unsafe static bool IsRestrictedPath(string InPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		bool result = __IsRestrictedPath_Internal(in InPath2);
		FString.NativeDestruct(&InPath2);
		return result;
	}

	public unsafe static bool IsRelative(string InPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		bool result = __IsRelative_Internal(in InPath2);
		FString.NativeDestruct(&InPath2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsProjectFilePathSet();

	public unsafe static bool IsDrive(string InPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		bool result = __IsDrive_Internal(in InPath2);
		FString.NativeDestruct(&InPath2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasProjectPersistentDownloadDir();

	public static TArray<string> GetToolTipLocalizationPaths()
	{
		return new TArray<string>(__GetToolTipLocalizationPaths_Internal(), null);
	}

	public static TArray<string> GetRestrictedFolderNames()
	{
		return new TArray<string>(__GetRestrictedFolderNames_Internal(), null);
	}

	public unsafe static string GetRelativePathToRoot()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRelativePathToRoot_Internal());
	}

	public static TArray<string> GetPropertyNameLocalizationPaths()
	{
		return new TArray<string>(__GetPropertyNameLocalizationPaths_Internal(), null);
	}

	public unsafe static string GetProjectFilePath()
	{
		return FString.ToStringAndDeleteNativePtr(__GetProjectFilePath_Internal());
	}

	public unsafe static string GetPath(string InPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		string result = FString.ToStringAndDeleteNativePtr(__GetPath_Internal(in InPath2));
		FString.NativeDestruct(&InPath2);
		return result;
	}

	public unsafe static string GetInvalidFileSystemChars()
	{
		return FString.ToStringAndDeleteNativePtr(__GetInvalidFileSystemChars_Internal());
	}

	public static TArray<string> GetGameLocalizationPaths()
	{
		return new TArray<string>(__GetGameLocalizationPaths_Internal(), null);
	}

	public unsafe static string GetExtension(string InPath, bool bIncludeDot = false)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		string result = FString.ToStringAndDeleteNativePtr(__GetExtension_Internal(in InPath2, bIncludeDot));
		FString.NativeDestruct(&InPath2);
		return result;
	}

	public static TArray<string> GetEngineLocalizationPaths()
	{
		return new TArray<string>(__GetEngineLocalizationPaths_Internal(), null);
	}

	public static TArray<string> GetEditorLocalizationPaths()
	{
		return new TArray<string>(__GetEditorLocalizationPaths_Internal(), null);
	}

	public unsafe static string GetCleanFilename(string InPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		string result = FString.ToStringAndDeleteNativePtr(__GetCleanFilename_Internal(in InPath2));
		FString.NativeDestruct(&InPath2);
		return result;
	}

	public unsafe static string GetBaseFilename(string InPath, bool bRemovePath = true)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		string result = FString.ToStringAndDeleteNativePtr(__GetBaseFilename_Internal(in InPath2, bRemovePath));
		FString.NativeDestruct(&InPath2);
		return result;
	}

	public unsafe static string GeneratedConfigDir()
	{
		return FString.ToStringAndDeleteNativePtr(__GeneratedConfigDir_Internal());
	}

	public unsafe static string GameUserDeveloperDir()
	{
		return FString.ToStringAndDeleteNativePtr(__GameUserDeveloperDir_Internal());
	}

	public unsafe static string GameSourceDir()
	{
		return FString.ToStringAndDeleteNativePtr(__GameSourceDir_Internal());
	}

	public unsafe static string GameDevelopersDir()
	{
		return FString.ToStringAndDeleteNativePtr(__GameDevelopersDir_Internal());
	}

	public unsafe static string GameAgnosticSavedDir()
	{
		return FString.ToStringAndDeleteNativePtr(__GameAgnosticSavedDir_Internal());
	}

	public unsafe static bool FileExists(string InPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		bool result = __FileExists_Internal(in InPath2);
		FString.NativeDestruct(&InPath2);
		return result;
	}

	public unsafe static string FeaturePackDir()
	{
		return FString.ToStringAndDeleteNativePtr(__FeaturePackDir_Internal());
	}

	public unsafe static string EnterprisePluginsDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EnterprisePluginsDir_Internal());
	}

	public unsafe static string EnterpriseFeaturePackDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EnterpriseFeaturePackDir_Internal());
	}

	public unsafe static string EnterpriseDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EnterpriseDir_Internal());
	}

	public unsafe static string EngineVersionAgnosticUserDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineVersionAgnosticUserDir_Internal());
	}

	public unsafe static string EngineUserDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineUserDir_Internal());
	}

	public unsafe static string EngineSourceDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineSourceDir_Internal());
	}

	public unsafe static string EngineSavedDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineSavedDir_Internal());
	}

	public unsafe static string EnginePluginsDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EnginePluginsDir_Internal());
	}

	public unsafe static string EngineIntermediateDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineIntermediateDir_Internal());
	}

	public unsafe static string EngineDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineDir_Internal());
	}

	public unsafe static string EngineContentDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineContentDir_Internal());
	}

	public unsafe static string EngineConfigDir()
	{
		return FString.ToStringAndDeleteNativePtr(__EngineConfigDir_Internal());
	}

	public unsafe static bool DirectoryExists(string InPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		bool result = __DirectoryExists_Internal(in InPath2);
		FString.NativeDestruct(&InPath2);
		return result;
	}

	public unsafe static string DiffDir()
	{
		return FString.ToStringAndDeleteNativePtr(__DiffDir_Internal());
	}

	public unsafe static string CreateTempFilename(string Path, string Prefix = "", string Extension = ".tmp")
	{
		FString Path2 = FString.AllocTemp(Path);
		FString Prefix2 = FString.AllocTemp(Prefix);
		FString Extension2 = FString.AllocTemp(Extension);
		string result = FString.ToStringAndDeleteNativePtr(__CreateTempFilename_Internal(in Path2, in Prefix2, in Extension2));
		FString.NativeDestruct(&Path2);
		FString.NativeDestruct(&Prefix2);
		FString.NativeDestruct(&Extension2);
		return result;
	}

	public unsafe static string ConvertToSandboxPath(string InPath, string InSandboxName)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString InSandboxName2 = FString.AllocTemp(InSandboxName);
		string result = FString.ToStringAndDeleteNativePtr(__ConvertToSandboxPath_Internal(in InPath2, in InSandboxName2));
		FString.NativeDestruct(&InPath2);
		FString.NativeDestruct(&InSandboxName2);
		return result;
	}

	public unsafe static string ConvertRelativePathToFull(string InPath, string InBasePath = "")
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString InBasePath2 = FString.AllocTemp(InBasePath);
		string result = FString.ToStringAndDeleteNativePtr(__ConvertRelativePathToFull_Internal(in InPath2, in InBasePath2));
		FString.NativeDestruct(&InPath2);
		FString.NativeDestruct(&InBasePath2);
		return result;
	}

	public unsafe static string ConvertFromSandboxPath(string InPath, string InSandboxName)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString InSandboxName2 = FString.AllocTemp(InSandboxName);
		string result = FString.ToStringAndDeleteNativePtr(__ConvertFromSandboxPath_Internal(in InPath2, in InSandboxName2));
		FString.NativeDestruct(&InPath2);
		FString.NativeDestruct(&InSandboxName2);
		return result;
	}

	public unsafe static string Combine(in TArray<string>? InPaths)
	{
		return FString.ToStringAndDeleteNativePtr(__Combine_Internal((InPaths ?? new TArray<string>()).NativePtr));
	}

	public unsafe static bool CollapseRelativeDirectories(string InPath, ref string OutPath)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString OutPath2 = FString.AllocTemp(OutPath);
		bool result = __CollapseRelativeDirectories_Internal(in InPath2, ref OutPath2);
		FString.NativeDestruct(&InPath2);
		OutPath = FString.ToString(in OutPath2);
		FString.NativeDestruct(&OutPath2);
		return result;
	}

	public unsafe static string CloudDir()
	{
		return FString.ToStringAndDeleteNativePtr(__CloudDir_Internal());
	}

	public unsafe static string ChangeExtension(string InPath, string InNewExtension)
	{
		FString InPath2 = FString.AllocTemp(InPath);
		FString InNewExtension2 = FString.AllocTemp(InNewExtension);
		string result = FString.ToStringAndDeleteNativePtr(__ChangeExtension_Internal(in InPath2, in InNewExtension2));
		FString.NativeDestruct(&InPath2);
		FString.NativeDestruct(&InNewExtension2);
		return result;
	}

	public unsafe static string BugItDir()
	{
		return FString.ToStringAndDeleteNativePtr(__BugItDir_Internal());
	}

	public unsafe static string AutomationTransientDir()
	{
		return FString.ToStringAndDeleteNativePtr(__AutomationTransientDir_Internal());
	}

	public unsafe static string AutomationLogDir()
	{
		return FString.ToStringAndDeleteNativePtr(__AutomationLogDir_Internal());
	}

	public unsafe static string AutomationDir()
	{
		return FString.ToStringAndDeleteNativePtr(__AutomationDir_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __VideoCaptureDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ValidatePath_Internal(in FString InPath, ref bool bDidSucceed, nint OutReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Split_Internal(in FString InPath, ref FString PathPart, ref FString FilenamePart, ref FString ExtensionPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __SourceConfigDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ShaderWorkingDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetProjectFilePath_Internal(in FString NewGameProjectFilePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __SetExtension_Internal(in FString InPath, in FString InNewExtension);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ScreenShotDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __SandboxesDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __RootDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveDuplicateSlashes_Internal(in FString InPath, ref FString OutPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectUserDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectSavedDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectPluginsDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectPersistentDownloadDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectModsDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectLogDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectIntermediateDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectContentDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProjectConfigDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ProfilingDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NormalizeFilename_Internal(in FString InPath, ref FString OutPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NormalizeDirectoryName_Internal(in FString InPath, ref FString OutPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __MakeValidFileName_Internal(in FString InString, in FString InReplacementChar);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MakeStandardFilename_Internal(in FString InPath, ref FString OutPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MakePlatformFilename_Internal(in FString InPath, ref FString OutPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MakePathRelativeTo_Internal(in FString InPath, in FString InRelativeTo, ref FString OutPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __LaunchDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSamePath_Internal(in FString PathA, in FString PathB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRestrictedPath_Internal(in FString InPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRelative_Internal(in FString InPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDrive_Internal(in FString InPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetToolTipLocalizationPaths_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRestrictedFolderNames_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRelativePathToRoot_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPropertyNameLocalizationPaths_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetProjectFilePath_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPath_Internal(in FString InPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetInvalidFileSystemChars_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameLocalizationPaths_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetExtension_Internal(in FString InPath, bool bIncludeDot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEngineLocalizationPaths_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEditorLocalizationPaths_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCleanFilename_Internal(in FString InPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetBaseFilename_Internal(in FString InPath, bool bRemovePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GeneratedConfigDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GameUserDeveloperDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GameSourceDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GameDevelopersDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GameAgnosticSavedDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FileExists_Internal(in FString InPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __FeaturePackDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EnterprisePluginsDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EnterpriseFeaturePackDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EnterpriseDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineVersionAgnosticUserDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineUserDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineSourceDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineSavedDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EnginePluginsDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineIntermediateDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineContentDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __EngineConfigDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DirectoryExists_Internal(in FString InPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __DiffDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __CreateTempFilename_Internal(in FString Path, in FString Prefix, in FString Extension);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ConvertToSandboxPath_Internal(in FString InPath, in FString InSandboxName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ConvertRelativePathToFull_Internal(in FString InPath, in FString InBasePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ConvertFromSandboxPath_Internal(in FString InPath, in FString InSandboxName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __Combine_Internal(nint InPaths);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CollapseRelativeDirectories_Internal(in FString InPath, ref FString OutPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __CloudDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ChangeExtension_Internal(in FString InPath, in FString InNewExtension);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __BugItDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __AutomationTransientDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __AutomationLogDir_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __AutomationDir_Internal();

	static UBlueprintPathsLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BlueprintPathsLibrary");
	}

	protected UBlueprintPathsLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
