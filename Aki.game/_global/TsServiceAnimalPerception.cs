using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Service/TsServiceAnimalPerception.TsServiceAnimalPerception_C")]
public class TsServiceAnimalPerception : UBTService_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private Vector? VectorCache;

	private double MinRangeSquared;

	private double MaxRangeSquared;

	private bool IsEnter;

	private bool IsSetNearerPlayerId;

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Service/TsServiceAnimalPerception.TsServiceAnimalPerception_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_SenseRadius;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FFloatRange SenseRadius
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FFloatRange>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SenseRadius));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SenseRadius), value);
		}
	}

	private void InitTsVariables()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			float value = SenseRadius.LowerBound.Value;
			float value2 = SenseRadius.UpperBound.Value;
			MinRangeSquared = value * value;
			MaxRangeSquared = value2 * value2;
			VectorCache = Vector.Create();
			IsEnter = false;
			IsSetNearerPlayerId = false;
			IsInitTsVariables = true;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveActivationAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsServiceAnimalPerception) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveActivationAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveActivationAI_Implementation(ownerController, controlledPawn);
			return;
		}
		__ReceiveActivationAI_FunctionParams* ptr = (__ReceiveActivationAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveActivationAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveActivationAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveActivationAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		if (ownerController is TsAiController)
		{
			InitTsVariables();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsServiceAnimalPerception) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveTickAI_Implementation(ownerController, controlledPawn, deltaSeconds);
			return;
		}
		__ReceiveTickAI_FunctionParams* ptr = (__ReceiveTickAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTickAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTickAI_Implementation(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		if (ownerController is TsAiController)
		{
			InitTsVariables();
			AiController aiController = (ownerController as TsAiController).AiController;
			if (aiController != null)
			{
				CharacterActorComponent charActorComp = aiController.CharActorComp;
				HandlePerception(charActorComp);
			}
		}
	}

	private void HandlePerception(CharacterActorComponent actorComp)
	{
		Entity entity = ((EntityComponent)actorComp).Entity;
		EntityHandle entityHandle = null;
		double num = 3.402823466E+38;
		if (GameModeModel.Instance.IsMulti)
		{
			(entityHandle, num) = GetMinPlayerDistSquared(actorComp.ActorLocationProxy);
		}
		else
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				if (IsSetNearerPlayerId)
				{
					IsSetNearerPlayerId = false;
					BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, ENpcBlackBoardKeys.NearerPlayerId.ToString());
				}
				return;
			}
			entityHandle = CreatureModel.Instance.GetEntityById(baseCharacter.EntityId);
			Vector val = baseCharacter.CharacterActorComponent?.ActorLocationProxy;
			if (val == null || actorComp.ActorLocationProxy == null || VectorCache == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("Name", this);
				buffer[1] = ("playerLocation", val != null);
				buffer[2] = ("actorLocationProxy", actorComp.ActorLocationProxy != null);
				buffer[3] = ("VectorCache", VectorCache != null);
				buffer[4] = ("charEntityId", baseCharacter.EntityId);
				buffer[5] = ("IsInitTsVariables", IsInitTsVariables);
				instance.Error((ELogModule)97, (ELogAuthor)43, "[AnimalPerception] HandlePerception null detected", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			val.Subtraction(actorComp.ActorLocationProxy, VectorCache);
			num = VectorCache.SizeSquared();
		}
		if (entityHandle == null || !entityHandle.Valid)
		{
			if (IsSetNearerPlayerId)
			{
				IsSetNearerPlayerId = false;
				BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, ENpcBlackBoardKeys.NearerPlayerId.ToString());
			}
			return;
		}
		int id = entityHandle.Id;
		double num2 = num;
		int num3 = 0;
		if (num2 > MaxRangeSquared)
		{
			num3 = 0;
			if (IsEnter)
			{
				IsEnter = false;
			}
		}
		else if (num2 > MinRangeSquared)
		{
			num3 = (IsEnter ? id : 0);
		}
		else
		{
			num3 = id;
			if (!IsEnter)
			{
				IsEnter = true;
			}
		}
		if (num3 == 0)
		{
			if (IsSetNearerPlayerId)
			{
				IsSetNearerPlayerId = false;
				BlackboardController.Instance.RemoveValueByEntity(((ObjectBase)entity).Id, ENpcBlackBoardKeys.NearerPlayerId.ToString());
			}
		}
		else if (!PerformanceController.Instance.IsEntityPerformanceTest)
		{
			BlackboardController.Instance.SetEntityIdByEntity(((ObjectBase)entity).Id, ENpcBlackBoardKeys.NearerPlayerId.ToString(), num3);
			IsSetNearerPlayerId = true;
		}
	}

	private (EntityHandle? PlayerEntity, double MinDistSquared) GetMinPlayerDistSquared(Vector selfLocation)
	{
		Dictionary<int, ScenePlayerData> scenePlayerDataMap = CreatureModel.Instance.ScenePlayerDataMap;
		SceneTeamModel instance = SceneTeamModel.Instance;
		EntityHandle item = null;
		double num = 3.402823466E+38;
		foreach (KeyValuePair<int, ScenePlayerData> item2 in scenePlayerDataMap)
		{
			EntityHandle entityHandle = instance.GetTeamItem(item2.Key, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.PlayerId,
				IsControl = true
			})?.EntityHandle;
			if (!(!entityHandle))
			{
				((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy.Subtraction(selfLocation, VectorCache);
				double num2 = VectorCache.SizeSquared();
				if (num2 < num)
				{
					num = num2;
					item = entityHandle;
				}
			}
		}
		return (PlayerEntity: item, MinDistSquared: num);
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Service/TsServiceAnimalPerception.TsServiceAnimalPerception_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsServiceAnimalPerception()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsServiceAnimalPerception(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsServiceAnimalPerception(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveActivationAI_Implementation(__ReceiveActivationAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveActivationAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveActivationAI_FunctionParams)__Params).ControlledPawn);
		ReceiveActivationAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
