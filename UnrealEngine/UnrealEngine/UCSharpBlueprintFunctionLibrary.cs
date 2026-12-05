using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Sharphereal.CSharpBlueprintFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UCSharpBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Sharphereal.CSharpBlueprintFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCSharpBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCSharpBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LoadDeferredRuntimeAssemblies();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPak1RestartPending();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void InitializeMonoEnvironment();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasSharpherealModuleStartup();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasSharpherealModuleGreyBoxHit();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasEnableCSharpEnv();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool HasCSharpEnvironmentInitialized();

	public unsafe static void CSharpTestSceneLogin(string LevelName)
	{
		FString LevelName2 = FString.AllocTemp(LevelName);
		__CSharpTestSceneLogin_Internal(in LevelName2);
		FString.NativeDestruct(&LevelName2);
	}

	public static void CSharpDoMain(UGameInstance? GameInstance)
	{
		__CSharpDoMain_Internal(GameInstance?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void CallCSharpFunction(string ImageName, string NameSpaceName, string ClassName, string MethodName, int ParamsCount, UGameInstance? GameInstance)
	{
		FString ImageName2 = FString.AllocTemp(ImageName);
		FString NameSpaceName2 = FString.AllocTemp(NameSpaceName);
		FString ClassName2 = FString.AllocTemp(ClassName);
		FString MethodName2 = FString.AllocTemp(MethodName);
		__CallCSharpFunction_Internal(in ImageName2, in NameSpaceName2, in ClassName2, in MethodName2, ParamsCount, GameInstance?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&ImageName2);
		FString.NativeDestruct(&NameSpaceName2);
		FString.NativeDestruct(&ClassName2);
		FString.NativeDestruct(&MethodName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CSharpTestSceneLogin_Internal(in FString LevelName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CSharpDoMain_Internal(nint GameInstance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CallCSharpFunction_Internal(in FString ImageName, in FString NameSpaceName, in FString ClassName, in FString MethodName, int ParamsCount, nint GameInstance);

	static UCSharpBlueprintFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Sharphereal.CSharpBlueprintFunctionLibrary");
	}

	protected UCSharpBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
