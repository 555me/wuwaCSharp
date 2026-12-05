using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroHotPatch.KuroPakMountStatic")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPakMountStatic : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroHotPatch.KuroPakMountStatic";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPakMountStatic()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPakMountStatic(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void UnmountPak(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		__UnmountPak_Internal(in Path2);
		FString.NativeDestruct(&Path2);
	}

	public unsafe static void UnmountFromManifest(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		__UnmountFromManifest_Internal(in Path2);
		FString.NativeDestruct(&Path2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnmountAllPaks();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopSha1Check();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StartSha1Check();

	public unsafe static void Save(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		__Save_Internal(in Path2);
		FString.NativeDestruct(&Path2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetSha1CheckResult();

	public unsafe static void RemoveSha1Check(string FilePath)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		__RemoveSha1Check_Internal(in FilePath2);
		FString.NativeDestruct(&FilePath2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MountStartupPaks();

	public unsafe static void MountPak(string Path, int Order = -1)
	{
		FString Path2 = FString.AllocTemp(Path);
		__MountPak_Internal(in Path2, Order);
		FString.NativeDestruct(&Path2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MountMultiLangPaks();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MountGamePaks();

	public unsafe static void MountFromManifest(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		__MountFromManifest_Internal(in Path2);
		FString.NativeDestruct(&Path2);
	}

	public unsafe static bool MakePakPatch(string OldPakPath, string DiffPath, string NewPatchPath)
	{
		FString OldPakPath2 = FString.AllocTemp(OldPakPath);
		FString DiffPath2 = FString.AllocTemp(DiffPath);
		FString NewPatchPath2 = FString.AllocTemp(NewPatchPath);
		bool result = __MakePakPatch_Internal(in OldPakPath2, in DiffPath2, in NewPatchPath2);
		FString.NativeDestruct(&OldPakPath2);
		FString.NativeDestruct(&DiffPath2);
		FString.NativeDestruct(&NewPatchPath2);
		return result;
	}

	public unsafe static bool MakePakDirPatch(string OldPakPath, string DiffPath, string NewPatchPath)
	{
		FString OldPakPath2 = FString.AllocTemp(OldPakPath);
		FString DiffPath2 = FString.AllocTemp(DiffPath);
		FString NewPatchPath2 = FString.AllocTemp(NewPatchPath);
		bool result = __MakePakDirPatch_Internal(in OldPakPath2, in DiffPath2, in NewPatchPath2);
		FString.NativeDestruct(&OldPakPath2);
		FString.NativeDestruct(&DiffPath2);
		FString.NativeDestruct(&NewPatchPath2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsSha1CheckWorking();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetSha1CheckFailedCount();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DeleteSha1CheckFailedFiles();

	public unsafe static void AddSha1Check(string FilePath, string CheckSha1Hash)
	{
		FString FilePath2 = FString.AllocTemp(FilePath);
		FString CheckSha1Hash2 = FString.AllocTemp(CheckSha1Hash);
		__AddSha1Check_Internal(in FilePath2, in CheckSha1Hash2);
		FString.NativeDestruct(&FilePath2);
		FString.NativeDestruct(&CheckSha1Hash2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnmountPak_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnmountFromManifest_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Save_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveSha1Check_Internal(in FString FilePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MountPak_Internal(in FString Path, int Order);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MountFromManifest_Internal(in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MakePakPatch_Internal(in FString OldPakPath, in FString DiffPath, in FString NewPatchPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MakePakDirPatch_Internal(in FString OldPakPath, in FString DiffPath, in FString NewPatchPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSha1Check_Internal(in FString FilePath, in FString CheckSha1Hash);

	static UKuroPakMountStatic()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroHotPatch.KuroPakMountStatic");
	}

	protected UKuroPakMountStatic(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
