using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.WeaponLevelMaterial;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/Manager/BP_CharacterRenderingFunctionLibrary.BP_CharacterRenderingFunctionLibrary_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CharacterRenderingFunctionLibrary_C : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetNiagaraSkeletalMeshSimpleNPC_FunctionParams
	{
		[FieldOffset(0)]
		public nint NiagaraComponen;

		[FieldOffset(8)]
		public FString ParamName;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __RemoveMaterialControllerDataGroup_MeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint meshComponent;

		[FieldOffset(8)]
		public float HandleId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __QuickInitAndAddDataGroup_MeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComponent;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float HandleId;

		[FieldOffset(32)]
		public nint CharRenderComponent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __AddMaterialControllerDataForAllCases_FunctionParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetLGUIMPC_FunctionParams
	{
		[FieldOffset(0)]
		public nint __WorldContext;

		[FieldOffset(8)]
		public nint MPC;
	}

	[StructLayout(LayoutKind.Explicit, Size = 736)]
	protected ref struct __ApplyWeaponLevelMaterial_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public int Level;

		[FieldOffset(24)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __RemoveSimpleHolographicEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint Target;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __AddSimpleHolographicEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint Target;

		[FieldOffset(8)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __RemoveMaterialControllerData_MeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComponent;

		[FieldOffset(8)]
		public float HandleId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __QuickInitAndAddData_MeshComponent_FunctionParams
	{
		[FieldOffset(0)]
		public nint MeshComponent;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float HandleId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetCharacterStarScarValue_FunctionParams
	{
		[FieldOffset(0)]
		public nint Character;

		[FieldOffset(8)]
		public float Value;

		[FieldOffset(12)]
		public float SectionIndex;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RemoveMaterialControllerDataGroup_BP_FunctionParams
	{
		[FieldOffset(0)]
		public nint Character;

		[FieldOffset(8)]
		public float HandleId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __QuickInitAndAddDataGroup_BP_FunctionParams
	{
		[FieldOffset(0)]
		public nint Character;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float HandleId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RemoveMaterialControllerData_BP_FunctionParams
	{
		[FieldOffset(0)]
		public nint Character;

		[FieldOffset(8)]
		public float HandleId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RemoveMaterialControllerDataGroup_FunctionParams
	{
		[FieldOffset(0)]
		public nint SkeletalMesh;

		[FieldOffset(8)]
		public float HandleId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __QuickInitAndAddData_BP_FunctionParams
	{
		[FieldOffset(0)]
		public nint Character;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float HandleId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __QuickInitAndAddDataGroup_FunctionParams
	{
		[FieldOffset(0)]
		public nint SkeletalMesh;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float HandleId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RemoveMaterialControllerData_FunctionParams
	{
		[FieldOffset(0)]
		public nint SkeletalMesh;

		[FieldOffset(8)]
		public float HandleId;

		[FieldOffset(16)]
		public nint __WorldContext;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __QuickInitAndAddData_FunctionParams
	{
		[FieldOffset(0)]
		public nint SkeletalMesh;

		[FieldOffset(8)]
		public nint Data;

		[FieldOffset(16)]
		public nint __WorldContext;

		[FieldOffset(24)]
		public float HandleId;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Character/Manager/BP_CharacterRenderingFunctionLibrary.BP_CharacterRenderingFunctionLibrary_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetNiagaraSkeletalMeshSimpleNPC_NativeFunctionPtr;

	private static nint __RemoveMaterialControllerDataGroup_MeshComponent_NativeFunctionPtr;

	private static nint __QuickInitAndAddDataGroup_MeshComponent_NativeFunctionPtr;

	private static nint __AddMaterialControllerDataForAllCases_NativeFunctionPtr;

	private static nint __GetLGUIMPC_NativeFunctionPtr;

	private static nint __ApplyWeaponLevelMaterial_NativeFunctionPtr;

	private static nint __RemoveSimpleHolographicEffect_NativeFunctionPtr;

	private static nint __AddSimpleHolographicEffect_NativeFunctionPtr;

	private static nint __RemoveMaterialControllerData_MeshComponent_NativeFunctionPtr;

	private static nint __QuickInitAndAddData_MeshComponent_NativeFunctionPtr;

	private static nint __SetCharacterStarScarValue_NativeFunctionPtr;

	private static nint __RemoveMaterialControllerDataGroup_BP_NativeFunctionPtr;

	private static nint __QuickInitAndAddDataGroup_BP_NativeFunctionPtr;

	private static nint __RemoveMaterialControllerData_BP_NativeFunctionPtr;

	private static nint __RemoveMaterialControllerDataGroup_NativeFunctionPtr;

	private static nint __QuickInitAndAddData_BP_NativeFunctionPtr;

	private static nint __QuickInitAndAddDataGroup_NativeFunctionPtr;

	private static nint __RemoveMaterialControllerData_NativeFunctionPtr;

	private static nint __QuickInitAndAddData_NativeFunctionPtr;

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Character/Manager/BP_CharacterRenderingFunctionLibrary.BP_CharacterRenderingFunctionLibrary_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CharacterRenderingFunctionLibrary_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CharacterRenderingFunctionLibrary_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe static void SetNiagaraSkeletalMeshSimpleNPC(UNiagaraComponent? NiagaraComponen, string ParamName, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__SetNiagaraSkeletalMeshSimpleNPC_FunctionParams* ptr = (__SetNiagaraSkeletalMeshSimpleNPC_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetNiagaraSkeletalMeshSimpleNPC_NativeFunctionPtr), (void*)ptr, 1);
		ptr->NiagaraComponen = ((NiagaraComponen != null) ? ((UnrealObject)NiagaraComponen).NativePtr : IntPtr.Zero);
		FString.CopyFrom((void*)(&ptr->ParamName), ParamName);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __SetNiagaraSkeletalMeshSimpleNPC_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetNiagaraSkeletalMeshSimpleNPC_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe static void RemoveMaterialControllerDataGroup_MeshComponent(UMeshComponent? meshComponent, float HandleId, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__RemoveMaterialControllerDataGroup_MeshComponent_FunctionParams* ptr = (__RemoveMaterialControllerDataGroup_MeshComponent_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveMaterialControllerDataGroup_MeshComponent_NativeFunctionPtr), (void*)ptr, 1);
		ptr->meshComponent = ((meshComponent != null) ? ((UnrealObject)meshComponent).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __RemoveMaterialControllerDataGroup_MeshComponent_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void QuickInitAndAddDataGroup_MeshComponent(USkeletalMeshComponent? MeshComponent, PD_CharacterControllerDataGroup_C? Data, UObject? __WorldContext, ref float HandleId, ref CharRenderingComponent? CharRenderComponent)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__QuickInitAndAddDataGroup_MeshComponent_FunctionParams* ptr = (__QuickInitAndAddDataGroup_MeshComponent_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__QuickInitAndAddDataGroup_MeshComponent_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MeshComponent = ((MeshComponent != null) ? ((UnrealObject)MeshComponent).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		CharRenderingComponent? obj = CharRenderComponent;
		ptr->CharRenderComponent = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __QuickInitAndAddDataGroup_MeshComponent_NativeFunctionPtr, (void*)ptr);
		HandleId = ptr->HandleId;
		CharRenderComponent = BuiltinUtils.GetOrCreateUObjectByNativePointer<CharRenderingComponent>(ptr->CharRenderComponent);
	}

	[SkipLocalsInit]
	public unsafe static void AddMaterialControllerDataForAllCases(AActor? Actor, PD_CharacterControllerData_C? Data, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__AddMaterialControllerDataForAllCases_FunctionParams* ptr = (__AddMaterialControllerDataForAllCases_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddMaterialControllerDataForAllCases_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Actor = ((Actor != null) ? ((UnrealObject)Actor).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __AddMaterialControllerDataForAllCases_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void GetLGUIMPC(UObject? __WorldContext, ref UMaterialParameterCollection? MPC)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__GetLGUIMPC_FunctionParams* ptr = (__GetLGUIMPC_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetLGUIMPC_NativeFunctionPtr), (void*)ptr, 1);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UMaterialParameterCollection? obj = MPC;
		ptr->MPC = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __GetLGUIMPC_NativeFunctionPtr, (void*)ptr);
		MPC = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialParameterCollection>(ptr->MPC);
	}

	[SkipLocalsInit]
	public unsafe static void ApplyWeaponLevelMaterial(USkinnedMeshComponent? Mesh, PD_WeaponLevelMaterialDatas_C? Data, in int Level, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__ApplyWeaponLevelMaterial_FunctionParams* ptr = (__ApplyWeaponLevelMaterial_FunctionParams*)(((long)stackalloc byte[751] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ApplyWeaponLevelMaterial_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Mesh = ((Mesh != null) ? ((UnrealObject)Mesh).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->Level = Level;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __ApplyWeaponLevelMaterial_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RemoveSimpleHolographicEffect(AActor? Target, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__RemoveSimpleHolographicEffect_FunctionParams* ptr = (__RemoveSimpleHolographicEffect_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveSimpleHolographicEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Target = ((Target != null) ? ((UnrealObject)Target).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __RemoveSimpleHolographicEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void AddSimpleHolographicEffect(AActor? Target, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__AddSimpleHolographicEffect_FunctionParams* ptr = (__AddSimpleHolographicEffect_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddSimpleHolographicEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Target = ((Target != null) ? ((UnrealObject)Target).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __AddSimpleHolographicEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RemoveMaterialControllerData_MeshComponent(UMeshComponent? MeshComponent, float HandleId, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__RemoveMaterialControllerData_MeshComponent_FunctionParams* ptr = (__RemoveMaterialControllerData_MeshComponent_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveMaterialControllerData_MeshComponent_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MeshComponent = ((MeshComponent != null) ? ((UnrealObject)MeshComponent).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __RemoveMaterialControllerData_MeshComponent_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void QuickInitAndAddData_MeshComponent(UMeshComponent? MeshComponent, PD_CharacterControllerData_C? Data, UObject? __WorldContext, ref float HandleId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__QuickInitAndAddData_MeshComponent_FunctionParams* ptr = (__QuickInitAndAddData_MeshComponent_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__QuickInitAndAddData_MeshComponent_NativeFunctionPtr), (void*)ptr, 1);
		ptr->MeshComponent = ((MeshComponent != null) ? ((UnrealObject)MeshComponent).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __QuickInitAndAddData_MeshComponent_NativeFunctionPtr, (void*)ptr);
		HandleId = ptr->HandleId;
	}

	[SkipLocalsInit]
	public unsafe static void SetCharacterStarScarValue(TsBaseCharacter? Character, float Value, float SectionIndex, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__SetCharacterStarScarValue_FunctionParams* ptr = (__SetCharacterStarScarValue_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetCharacterStarScarValue_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Character = ((Character != null) ? ((UnrealObject)Character).NativePtr : IntPtr.Zero);
		ptr->Value = Value;
		ptr->SectionIndex = SectionIndex;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __SetCharacterStarScarValue_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RemoveMaterialControllerDataGroup_BP(TsBaseCharacter? Character, float HandleId, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__RemoveMaterialControllerDataGroup_BP_FunctionParams* ptr = (__RemoveMaterialControllerDataGroup_BP_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveMaterialControllerDataGroup_BP_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Character = ((Character != null) ? ((UnrealObject)Character).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __RemoveMaterialControllerDataGroup_BP_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void QuickInitAndAddDataGroup_BP(TsBaseCharacter? Character, PD_CharacterControllerDataGroup_C? Data, UObject? __WorldContext, ref float HandleId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__QuickInitAndAddDataGroup_BP_FunctionParams* ptr = (__QuickInitAndAddDataGroup_BP_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__QuickInitAndAddDataGroup_BP_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Character = ((Character != null) ? ((UnrealObject)Character).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __QuickInitAndAddDataGroup_BP_NativeFunctionPtr, (void*)ptr);
		HandleId = ptr->HandleId;
	}

	[SkipLocalsInit]
	public unsafe static void RemoveMaterialControllerData_BP(TsBaseCharacter? Character, float HandleId, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__RemoveMaterialControllerData_BP_FunctionParams* ptr = (__RemoveMaterialControllerData_BP_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveMaterialControllerData_BP_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Character = ((Character != null) ? ((UnrealObject)Character).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __RemoveMaterialControllerData_BP_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RemoveMaterialControllerDataGroup(ASkeletalMeshActor? SkeletalMesh, float HandleId, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__RemoveMaterialControllerDataGroup_FunctionParams* ptr = (__RemoveMaterialControllerDataGroup_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveMaterialControllerDataGroup_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SkeletalMesh = ((SkeletalMesh != null) ? ((UnrealObject)SkeletalMesh).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __RemoveMaterialControllerDataGroup_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void QuickInitAndAddData_BP(TsBaseCharacter? Character, PD_CharacterControllerData_C? Data, UObject? __WorldContext, ref float HandleId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__QuickInitAndAddData_BP_FunctionParams* ptr = (__QuickInitAndAddData_BP_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__QuickInitAndAddData_BP_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Character = ((Character != null) ? ((UnrealObject)Character).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __QuickInitAndAddData_BP_NativeFunctionPtr, (void*)ptr);
		HandleId = ptr->HandleId;
	}

	[SkipLocalsInit]
	public unsafe static void QuickInitAndAddDataGroup(ASkeletalMeshActor? SkeletalMesh, PD_CharacterControllerDataGroup_C? Data, UObject? __WorldContext, ref float HandleId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__QuickInitAndAddDataGroup_FunctionParams* ptr = (__QuickInitAndAddDataGroup_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__QuickInitAndAddDataGroup_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SkeletalMesh = ((SkeletalMesh != null) ? ((UnrealObject)SkeletalMesh).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __QuickInitAndAddDataGroup_NativeFunctionPtr, (void*)ptr);
		HandleId = ptr->HandleId;
	}

	[SkipLocalsInit]
	public unsafe static void RemoveMaterialControllerData(ASkeletalMeshActor? SkeletalMesh, float HandleId, UObject? __WorldContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__RemoveMaterialControllerData_FunctionParams* ptr = (__RemoveMaterialControllerData_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RemoveMaterialControllerData_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SkeletalMesh = ((SkeletalMesh != null) ? ((UnrealObject)SkeletalMesh).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __RemoveMaterialControllerData_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe static void QuickInitAndAddData(ASkeletalMeshActor? SkeletalMesh, PD_CharacterControllerData_C? Data, UObject? __WorldContext, ref float HandleId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StaticClass();
		__QuickInitAndAddData_FunctionParams* ptr = (__QuickInitAndAddData_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__QuickInitAndAddData_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SkeletalMesh = ((SkeletalMesh != null) ? ((UnrealObject)SkeletalMesh).NativePtr : IntPtr.Zero);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->__WorldContext = ((__WorldContext != null) ? ((UnrealObject)__WorldContext).NativePtr : IntPtr.Zero);
		ptr->HandleId = HandleId;
		UnrealReflectionUtils.CallVirtualUFunction(_ClassDefaultObjectPtr, __QuickInitAndAddData_NativeFunctionPtr, (void*)ptr);
		HandleId = ptr->HandleId;
	}

	protected BP_CharacterRenderingFunctionLibrary_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
