using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/TapUpdate.TapUpdateStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UTapUpdateStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UpdateGame_FunctionParams
	{
		[FieldOffset(0)]
		public byte handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __Init_FunctionParams
	{
		[FieldOffset(0)]
		public FString clientId;

		[FieldOffset(16)]
		public FString clientToken;
	}

	public new const string __ObjectPath = "/Script/TapUpdate.TapUpdateStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UpdateGame_NativeFunctionPtr;

	private static nint __Init_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTapUpdateStaticLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTapUpdateStaticLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void UpdateGame(FUpdateGameCancelHandle? handle)
	{
		__UpdateGame_FunctionParams* ptr = (__UpdateGame_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateGame_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->handle), handle?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateGame_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UpdateGame_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Init(string clientId, string clientToken)
	{
		__Init_FunctionParams* ptr = (__Init_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Init_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->clientId, clientId);
		FString.CopyFrom(&ptr->clientToken, clientToken);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Init_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__Init_NativeFunctionPtr, ptr);
	}

	static UTapUpdateStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/TapUpdate.TapUpdateStaticLibrary");
	}

	protected UTapUpdateStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
