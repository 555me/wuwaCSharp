using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/Reward/RewardBlueprintFunctionLibrary.RewardBlueprintFunctionLibrary_C")]
public class RewardBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RequestPickUpFightDrop_FunctionParams
	{
		[FieldOffset(0)]
		public long packageIncId;

		[FieldOffset(8)]
		public long dropIncIds;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PackageDestroyCallBack_FunctionParams
	{
		[FieldOffset(0)]
		public long packageIncId;

		[FieldOffset(8)]
		public long dropIncIds;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/Reward/RewardBlueprintFunctionLibrary.RewardBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void RequestPickUpFightDrop(long packageIncId, long dropIncIds)
	{
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void PackageDestroyCallBack(long packageIncId, long dropIncIds)
	{
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/Reward/RewardBlueprintFunctionLibrary.RewardBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public RewardBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public RewardBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected RewardBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_RequestPickUpFightDrop_Implementation(__RequestPickUpFightDrop_FunctionParams* __Params)
	{
		RequestPickUpFightDrop(__Params->packageIncId, __Params->dropIncIds);
	}

	protected unsafe static void __CPPCALL_PackageDestroyCallBack_Implementation(__PackageDestroyCallBack_FunctionParams* __Params)
	{
		PackageDestroyCallBack(__Params->packageIncId, __Params->dropIncIds);
	}
}
