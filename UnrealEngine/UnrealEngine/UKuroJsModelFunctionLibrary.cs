using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroJsModelFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroJsModelFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UpdateEntityActor_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(8)]
		public nint Actor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetCreatureDataComponentPbDataId_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public uint PbDataId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetCreatureDataComponentEntityType_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public byte EntityType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetCharacterUnifiedStateComponentPositionState_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public byte PositionState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetCharacterUnifiedStateComponentMoveState_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public byte MoveState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetAiPerceptionDataAiSenseGroupLoseDelayRange_FunctionParams
	{
		[FieldOffset(0)]
		public int AiPerceptionDataHandle;

		[FieldOffset(4)]
		public FVector2D InValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveEntity_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InitializeEnvironment_FunctionParams
	{
		[FieldOffset(0)]
		public nint World;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __IncrementAiPerceptionDataWithAngleVerticalCount_FunctionParams
	{
		[FieldOffset(0)]
		public int AiPerceptionDataHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __IncrementAiPerceptionDataWithAngleHorizontalCount_FunctionParams
	{
		[FieldOffset(0)]
		public int AiPerceptionDataHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetEntityActor_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __DestroyAiPerceptionData_FunctionParams
	{
		[FieldOffset(0)]
		public int AiPerceptionDataHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __DecrementAiPerceptionDataWithAngleVerticalCount_FunctionParams
	{
		[FieldOffset(0)]
		public int AiPerceptionDataHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __DecrementAiPerceptionDataWithAngleHorizontalCount_FunctionParams
	{
		[FieldOffset(0)]
		public int AiPerceptionDataHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __CreateAiPerceptionData_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __AddEntity_FunctionParams
	{
		[FieldOffset(0)]
		public int EntityId;
	}

	public new const string __ObjectPath = "/Script/KuroGameplay.KuroJsModelFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UpdateEntityActor_NativeFunctionPtr;

	private static nint __SetCreatureDataComponentPbDataId_NativeFunctionPtr;

	private static nint __SetCreatureDataComponentEntityType_NativeFunctionPtr;

	private static nint __SetCharacterUnifiedStateComponentPositionState_NativeFunctionPtr;

	private static nint __SetCharacterUnifiedStateComponentMoveState_NativeFunctionPtr;

	private static nint __SetAiPerceptionDataAiSenseGroupLoseDelayRange_NativeFunctionPtr;

	private static nint __RemoveEntity_NativeFunctionPtr;

	private static nint __InitializeEnvironment_NativeFunctionPtr;

	private static nint __IncrementAiPerceptionDataWithAngleVerticalCount_NativeFunctionPtr;

	private static nint __IncrementAiPerceptionDataWithAngleHorizontalCount_NativeFunctionPtr;

	private static nint __GetEntityActor_NativeFunctionPtr;

	private static nint __DestroyEnvironment_NativeFunctionPtr;

	private static nint __DestroyAiPerceptionData_NativeFunctionPtr;

	private static nint __DecrementAiPerceptionDataWithAngleVerticalCount_NativeFunctionPtr;

	private static nint __DecrementAiPerceptionDataWithAngleHorizontalCount_NativeFunctionPtr;

	private static nint __CreateAiPerceptionData_NativeFunctionPtr;

	private static nint __AddEntity_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroJsModelFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroJsModelFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void UpdateEntityActor(int EntityId, AActor? Actor)
	{
		__UpdateEntityActor_FunctionParams* ptr = (__UpdateEntityActor_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateEntityActor_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateEntityActor_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCreatureDataComponentPbDataId(int EntityId, uint PbDataId)
	{
		__SetCreatureDataComponentPbDataId_FunctionParams* ptr = (__SetCreatureDataComponentPbDataId_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCreatureDataComponentPbDataId_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		ptr->PbDataId = PbDataId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCreatureDataComponentPbDataId_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCreatureDataComponentEntityType(int EntityId, byte EntityType)
	{
		__SetCreatureDataComponentEntityType_FunctionParams* ptr = (__SetCreatureDataComponentEntityType_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCreatureDataComponentEntityType_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		ptr->EntityType = EntityType;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCreatureDataComponentEntityType_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCharacterUnifiedStateComponentPositionState(int EntityId, byte PositionState)
	{
		__SetCharacterUnifiedStateComponentPositionState_FunctionParams* ptr = (__SetCharacterUnifiedStateComponentPositionState_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCharacterUnifiedStateComponentPositionState_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		ptr->PositionState = PositionState;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCharacterUnifiedStateComponentPositionState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCharacterUnifiedStateComponentMoveState(int EntityId, byte MoveState)
	{
		__SetCharacterUnifiedStateComponentMoveState_FunctionParams* ptr = (__SetCharacterUnifiedStateComponentMoveState_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCharacterUnifiedStateComponentMoveState_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		ptr->MoveState = MoveState;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCharacterUnifiedStateComponentMoveState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetAiPerceptionDataAiSenseGroupLoseDelayRange(int AiPerceptionDataHandle, in FVector2D InValue)
	{
		__SetAiPerceptionDataAiSenseGroupLoseDelayRange_FunctionParams* ptr = (__SetAiPerceptionDataAiSenseGroupLoseDelayRange_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAiPerceptionDataAiSenseGroupLoseDelayRange_NativeFunctionPtr, ptr);
		ptr->AiPerceptionDataHandle = AiPerceptionDataHandle;
		ptr->InValue = InValue;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetAiPerceptionDataAiSenseGroupLoseDelayRange_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RemoveEntity(int EntityId)
	{
		__RemoveEntity_FunctionParams* ptr = (__RemoveEntity_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveEntity_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RemoveEntity_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void InitializeEnvironment(UWorld? World)
	{
		__InitializeEnvironment_FunctionParams* ptr = (__InitializeEnvironment_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitializeEnvironment_NativeFunctionPtr, ptr);
		ptr->World = World?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitializeEnvironment_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void IncrementAiPerceptionDataWithAngleVerticalCount(int AiPerceptionDataHandle)
	{
		__IncrementAiPerceptionDataWithAngleVerticalCount_FunctionParams* ptr = (__IncrementAiPerceptionDataWithAngleVerticalCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IncrementAiPerceptionDataWithAngleVerticalCount_NativeFunctionPtr, ptr);
		ptr->AiPerceptionDataHandle = AiPerceptionDataHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IncrementAiPerceptionDataWithAngleVerticalCount_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void IncrementAiPerceptionDataWithAngleHorizontalCount(int AiPerceptionDataHandle)
	{
		__IncrementAiPerceptionDataWithAngleHorizontalCount_FunctionParams* ptr = (__IncrementAiPerceptionDataWithAngleHorizontalCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IncrementAiPerceptionDataWithAngleHorizontalCount_NativeFunctionPtr, ptr);
		ptr->AiPerceptionDataHandle = AiPerceptionDataHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IncrementAiPerceptionDataWithAngleHorizontalCount_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static AActor? GetEntityActor(int EntityId)
	{
		__GetEntityActor_FunctionParams* ptr = (__GetEntityActor_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEntityActor_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetEntityActor_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe static void DestroyEnvironment()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyEnvironment_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void DestroyAiPerceptionData(int AiPerceptionDataHandle)
	{
		__DestroyAiPerceptionData_FunctionParams* ptr = (__DestroyAiPerceptionData_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DestroyAiPerceptionData_NativeFunctionPtr, ptr);
		ptr->AiPerceptionDataHandle = AiPerceptionDataHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyAiPerceptionData_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void DecrementAiPerceptionDataWithAngleVerticalCount(int AiPerceptionDataHandle)
	{
		__DecrementAiPerceptionDataWithAngleVerticalCount_FunctionParams* ptr = (__DecrementAiPerceptionDataWithAngleVerticalCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DecrementAiPerceptionDataWithAngleVerticalCount_NativeFunctionPtr, ptr);
		ptr->AiPerceptionDataHandle = AiPerceptionDataHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DecrementAiPerceptionDataWithAngleVerticalCount_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void DecrementAiPerceptionDataWithAngleHorizontalCount(int AiPerceptionDataHandle)
	{
		__DecrementAiPerceptionDataWithAngleHorizontalCount_FunctionParams* ptr = (__DecrementAiPerceptionDataWithAngleHorizontalCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DecrementAiPerceptionDataWithAngleHorizontalCount_NativeFunctionPtr, ptr);
		ptr->AiPerceptionDataHandle = AiPerceptionDataHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DecrementAiPerceptionDataWithAngleHorizontalCount_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int CreateAiPerceptionData(int EntityId)
	{
		__CreateAiPerceptionData_FunctionParams* ptr = (__CreateAiPerceptionData_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateAiPerceptionData_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateAiPerceptionData_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void AddEntity(int EntityId)
	{
		__AddEntity_FunctionParams* ptr = (__AddEntity_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddEntity_NativeFunctionPtr, ptr);
		ptr->EntityId = EntityId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddEntity_NativeFunctionPtr, ptr);
	}

	static UKuroJsModelFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroJsModelFunctionLibrary");
	}

	protected UKuroJsModelFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
