using System;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/HideActor/TsHideActorBlueprintFunctionLibrary.TsHideActorBlueprintFunctionLibrary_C")]
public class TsHideActorBlueprintFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HideMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HideEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HideNpcMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HideNpcEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowNpcMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowNpcEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HideTeammateMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __HideTeammateEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowTeammateMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowTeammateEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetHideParameter_FunctionParams
	{
		[FieldOffset(0)]
		public float distance;

		[FieldOffset(4)]
		public FName boneName;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetHideParameter_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;
	}

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/HideActor/TsHideActorBlueprintFunctionLibrary.TsHideActorBlueprintFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HideMesh()
	{
		HideActorController.Instance.HideMesh();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HideEffect()
	{
		HideActorController.Instance.HideEffect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowMesh()
	{
		HideActorController.Instance.ShowMesh();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowEffect()
	{
		HideActorController.Instance.ShowEffect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HideNpcMesh()
	{
		HideActorController.Instance.HideNpcMesh();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HideNpcEffect()
	{
		HideActorController.Instance.HideNpcEffect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowNpcMesh()
	{
		HideActorController.Instance.ShowNpcMesh();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowNpcEffect()
	{
		HideActorController.Instance.ShowNpcEffect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HideTeammateMesh()
	{
		HideActorController.Instance.HideTeammateMesh();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void HideTeammateEffect()
	{
		HideActorController.Instance.HideTeammateEffect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowTeammateMesh()
	{
		HideActorController.Instance.ShowTeammateMesh();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ShowTeammateEffect()
	{
		HideActorController.Instance.ShowTeammateEffect();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void SetHideParameter(float distance, FName boneName)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		HideActorController.Instance.SetHideParameter(distance, boneName);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public static void ResetHideParameter()
	{
		HideActorController.Instance.ResetHideParameter();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/HideActor/TsHideActorBlueprintFunctionLibrary.TsHideActorBlueprintFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsHideActorBlueprintFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsHideActorBlueprintFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsHideActorBlueprintFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe static void __CPPCALL_HideMesh_Implementation(__HideMesh_FunctionParams* __Params)
	{
		HideMesh();
	}

	protected unsafe static void __CPPCALL_HideEffect_Implementation(__HideEffect_FunctionParams* __Params)
	{
		HideEffect();
	}

	protected unsafe static void __CPPCALL_ShowMesh_Implementation(__ShowMesh_FunctionParams* __Params)
	{
		ShowMesh();
	}

	protected unsafe static void __CPPCALL_ShowEffect_Implementation(__ShowEffect_FunctionParams* __Params)
	{
		ShowEffect();
	}

	protected unsafe static void __CPPCALL_HideNpcMesh_Implementation(__HideNpcMesh_FunctionParams* __Params)
	{
		HideNpcMesh();
	}

	protected unsafe static void __CPPCALL_HideNpcEffect_Implementation(__HideNpcEffect_FunctionParams* __Params)
	{
		HideNpcEffect();
	}

	protected unsafe static void __CPPCALL_ShowNpcMesh_Implementation(__ShowNpcMesh_FunctionParams* __Params)
	{
		ShowNpcMesh();
	}

	protected unsafe static void __CPPCALL_ShowNpcEffect_Implementation(__ShowNpcEffect_FunctionParams* __Params)
	{
		ShowNpcEffect();
	}

	protected unsafe static void __CPPCALL_HideTeammateMesh_Implementation(__HideTeammateMesh_FunctionParams* __Params)
	{
		HideTeammateMesh();
	}

	protected unsafe static void __CPPCALL_HideTeammateEffect_Implementation(__HideTeammateEffect_FunctionParams* __Params)
	{
		HideTeammateEffect();
	}

	protected unsafe static void __CPPCALL_ShowTeammateMesh_Implementation(__ShowTeammateMesh_FunctionParams* __Params)
	{
		ShowTeammateMesh();
	}

	protected unsafe static void __CPPCALL_ShowTeammateEffect_Implementation(__ShowTeammateEffect_FunctionParams* __Params)
	{
		ShowTeammateEffect();
	}

	protected unsafe static void __CPPCALL_SetHideParameter_Implementation(__SetHideParameter_FunctionParams* __Params)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SetHideParameter(__Params->distance, __Params->boneName);
	}

	protected unsafe static void __CPPCALL_ResetHideParameter_Implementation(__ResetHideParameter_FunctionParams* __Params)
	{
		ResetHideParameter();
	}
}
