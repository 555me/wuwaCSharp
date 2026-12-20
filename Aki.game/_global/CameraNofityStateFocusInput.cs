using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Camera/Event/CameraNofityStateFocusInput.CameraNofityStateFocusInput_C")]
public class CameraNofityStateFocusInput : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	private readonly Dictionary<int, LockOnInfo> LockOnMap = new Dictionary<int, LockOnInfo>();

	private readonly Dictionary<int, bool> OldLockStateMap = new Dictionary<int, bool>();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/Camera/Event/CameraNofityStateFocusInput.CameraNofityStateFocusInput_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MinDistance;

	private static int __PropertyOffset_MaxDistance;

	private static int __PropertyOffset_LockOnPart;

	private static int __PropertyOffset_生效客户端类型;

	private static int __PropertyOffset_EnterLockDirection;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LockOnPart
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnPart));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockOnPart), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECameraAnsEffectiveClientType 生效客户端类型
	{
		get
		{
			return *(ECameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_生效客户端类型);
		}
		set
		{
			*(ECameraAnsEffectiveClientType*)(((UnrealObject)this).NativePtr + __PropertyOffset_生效客户端类型) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnterLockDirection
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterLockDirection);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnterLockDirection) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CameraNofityStateFocusInput) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent meshComp, UAnimSequenceBase animation, float totalDuration)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		if (LockOnMap.ContainsKey(tsBaseCharacter.EntityId))
		{
			return false;
		}
		EntityHandle entityByActor = ActorUtils.GetEntityByActor(owner);
		if (!CameraUtility.CheckCameraEffectiveClientType(entityByActor, 生效客户端类型))
		{
			return false;
		}
		Entity entityNoBlueprint = tsBaseCharacter.GetEntityNoBlueprint();
		if (entityNoBlueprint != null && ((ObjectBase)entityNoBlueprint).Valid)
		{
			EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				return false;
			}
			Vector obj = entityNoBlueprint.GetComponent<BaseActorComponent>()?.ActorLocationProxy;
			Vector val = ((Entity)getCurrentEntity.Entity).GetComponent<BaseActorComponent>()?.ActorLocationProxy;
			double num = Vector.Dist(obj, val);
			if (num < (double)MinDistance || num > (double)MaxDistance)
			{
				return false;
			}
			WorldEntity? entity = getCurrentEntity.Entity;
			CharacterLockOnComponent characterLockOnComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterLockOnComponent>() : null);
			if (characterLockOnComponent != null)
			{
				LockOnInfo lockOnInfo = new LockOnInfo();
				lockOnInfo.EntityHandle = entityByActor;
				lockOnInfo.SocketName = ((LockOnPart == "None") ? "" : LockOnPart);
				LockOnMap[tsBaseCharacter.EntityId] = lockOnInfo;
				characterLockOnComponent.ForceLookAt(lockOnInfo, enable: true);
				if (EnterLockDirection)
				{
					WorldEntity? entity2 = getCurrentEntity.Entity;
					CharacterUnifiedStateComponent characterUnifiedStateComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterUnifiedStateComponent>() : null);
					OldLockStateMap[tsBaseCharacter.EntityId] = characterUnifiedStateComponent != null && characterUnifiedStateComponent.DirectionState == ECharDirectionState.LockDirection;
					characterLockOnComponent.EnterLockDirection();
				}
			}
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CameraNofityStateFocusInput) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent meshComp, UAnimSequenceBase animation)
	{
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		if (!LockOnMap.TryGetValue(tsBaseCharacter.EntityId, out LockOnInfo value))
		{
			return false;
		}
		if (!((UnrealObject)owner).IsValid())
		{
			return false;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return false;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		CharacterLockOnComponent characterLockOnComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterLockOnComponent>() : null);
		if (characterLockOnComponent != null)
		{
			characterLockOnComponent.ForceLookAt(value, enable: false);
			if (EnterLockDirection && !OldLockStateMap.GetValueOrDefault(tsBaseCharacter.EntityId, defaultValue: false))
			{
				characterLockOnComponent.ExitLockDirection();
			}
		}
		OldLockStateMap.Remove(tsBaseCharacter.EntityId);
		LockOnMap.Remove(tsBaseCharacter.EntityId);
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(CameraNofityStateFocusInput) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "强制锁定目标";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Camera/Event/CameraNofityStateFocusInput.CameraNofityStateFocusInput_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public CameraNofityStateFocusInput()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public CameraNofityStateFocusInput(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected CameraNofityStateFocusInput(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
