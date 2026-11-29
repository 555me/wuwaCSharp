using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Utils/GlobalBlueprintFunctionLibrary.GlobalBlueprintFunctionLibrary_C")]
public class GlobalBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetBpEventManager_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetBpFightManager_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint __Result;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Utils/GlobalBlueprintFunctionLibrary.GlobalBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UObject GetBpEventManager()
	{
		return (UObject)(object)GlobalData.BpEventManager;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static UObject GetBpFightManager()
	{
		return (UObject)(object)GlobalData.BpFightManager;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Utils/GlobalBlueprintFunctionLibrary.GlobalBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public GlobalBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public GlobalBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected GlobalBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_GetBpEventManager_Implementation(__GetBpEventManager_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UObject bpEventManager = GetBpEventManager();
		*num = ((bpEventManager != null) ? ((UnrealObject)bpEventManager).NativePtr : 0);
	}

	protected unsafe static void __CPPCALL_GetBpFightManager_Implementation(__GetBpFightManager_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		UObject bpFightManager = GetBpFightManager();
		*num = ((bpFightManager != null) ? ((UnrealObject)bpFightManager).NativePtr : 0);
	}
}
