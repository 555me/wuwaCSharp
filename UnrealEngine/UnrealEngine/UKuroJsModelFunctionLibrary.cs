using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroJsModelFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroJsModelFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroJsModelFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	public static void UpdateEntityActor(int EntityId, AActor? Actor)
	{
		__UpdateEntityActor_Internal(EntityId, Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCreatureDataComponentPbDataId(int EntityId, uint PbDataId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCreatureDataComponentEntityType(int EntityId, byte EntityType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCharacterUnifiedStateComponentPositionState(int EntityId, byte PositionState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCharacterUnifiedStateComponentMoveState(int EntityId, byte MoveState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAiPerceptionDataAiSenseGroupLoseDelayRange(int AiPerceptionDataHandle, in FVector2D InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RemoveEntity(int EntityId);

	public static void InitializeEnvironment(UWorld? World)
	{
		__InitializeEnvironment_Internal(World?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void IncrementAiPerceptionDataWithAngleVerticalCount(int AiPerceptionDataHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void IncrementAiPerceptionDataWithAngleHorizontalCount(int AiPerceptionDataHandle);

	public static AActor? GetEntityActor(int EntityId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetEntityActor_Internal(EntityId));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyEnvironment();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyAiPerceptionData(int AiPerceptionDataHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DecrementAiPerceptionDataWithAngleVerticalCount(int AiPerceptionDataHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DecrementAiPerceptionDataWithAngleHorizontalCount(int AiPerceptionDataHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int CreateAiPerceptionData(int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AddEntity(int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateEntityActor_Internal(int EntityId, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeEnvironment_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEntityActor_Internal(int EntityId);

	static UKuroJsModelFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroJsModelFunctionLibrary");
	}

	protected UKuroJsModelFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
