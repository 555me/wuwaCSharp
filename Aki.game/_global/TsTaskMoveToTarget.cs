using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CSharpScript.Game;
using CSharpScript.Game.LevelGamePlay;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskMoveToTarget.TsTaskMoveToTarget_C")]
public class TsTaskMoveToTarget : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int MIN_MOVE_SPEED = 20;

	private const int MOVE_FAILED_TIME = 5;

	private const int MIN_ARRIVE_DISTANCE_TOLERANCE = 30;

	private bool IsInitTsVariables;

	private int TsMoveMode;

	private int TsMoveState;

	private bool TsIsFollow;

	private bool TsIsFly;

	private int TsTargetEntityId;

	private Vector? TsTargetPos;

	private int TsDistance;

	private BaseMoveComponent? MoveComp;

	private Vector? LastLocation;

	private Vector? TargetLocation;

	private Vector? TmpVector;

	private double LastTime;

	private double MoveFailedCountDown;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskMoveToTarget.TsTaskMoveToTarget_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveMode;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_IsFollow;

	private static int __PropertyOffset_TargetEntityId;

	private static int __PropertyOffset_TargetPos;

	private static int __PropertyOffset_IsFly;

	private static int __PropertyOffset_Distance;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int MoveMode
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMode);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveMode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int MoveState
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsFollow
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFollow);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFollow) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int TargetEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetEntityId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector TargetPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPos), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsFly
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Distance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMoveMode = MoveMode;
			TsMoveState = MoveState;
			TsIsFollow = IsFollow;
			TsIsFly = IsFly;
			TsDistance = Distance;
			TsTargetEntityId = TargetEntityId;
			TsTargetPos = Vector.Create((double)TargetPos.X, (double)TargetPos.Y, (double)TargetPos.Z);
			LastLocation = Vector.Create();
			TargetLocation = Vector.Create();
			TmpVector = Vector.Create();
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskMoveToTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveExecuteAI_Implementation(ownerController, controlledPawn);
			return;
		}
		__ReceiveExecuteAI_FunctionParams* ptr = (__ReceiveExecuteAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveExecuteAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveExecuteAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveExecuteAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		Entity entity = ((EntityComponent)charActorComp).Entity;
		MoveComp = entity.GetComponent<BaseMoveComponent>();
		if (!GetMoveToTargetPosition(TargetLocation))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		if (!TryFindPathToTarget(TargetLocation))
		{
			Finish(bSuccess: true);
			return;
		}
		LastTime = Time.Instance.WorldTime;
		Vector? lastLocation = LastLocation;
		if (lastLocation != null)
		{
			lastLocation.Reset();
		}
		Vector? lastLocation2 = LastLocation;
		if (lastLocation2 != null)
		{
			lastLocation2.DeepCopy(charActorComp.ActorLocationProxy);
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
		if (((object)this).GetType() == typeof(TsTaskMoveToTarget) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Finish(bSuccess: true);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (CheckMoveFailed(charActorComp, deltaSeconds))
		{
			Finish(bSuccess: true);
		}
		else
		{
			if (!TsIsFollow)
			{
				return;
			}
			if (!GetMoveToTargetPosition(TmpVector))
			{
				Finish(bSuccess: true);
			}
			else if (Vector.DistSquared(TmpVector, TargetLocation) > (double)(TsDistance * TsDistance))
			{
				if (!TryFindPathToTarget(TmpVector))
				{
					Finish(bSuccess: true);
				}
				else
				{
					TargetLocation.DeepCopy(TmpVector);
				}
			}
		}
	}

	protected override void OnClear()
	{
		if (MoveComp != null)
		{
			MoveComp.StopMoveNew("TsTaskMoveToTarget.OnClear");
			MoveComp = null;
		}
		LastTime = 0.0;
		MoveFailedCountDown = 0.0;
		Vector? lastLocation = LastLocation;
		if (lastLocation != null)
		{
			lastLocation.Reset();
		}
		Vector? targetLocation = TargetLocation;
		if (targetLocation != null)
		{
			targetLocation.Reset();
		}
	}

	private bool CheckMoveFailed(CharacterActorComponent character, float deltaTime)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		double num = Vector.Dist(character.ActorLocationProxy, LastLocation);
		if ((Time.Instance.WorldTime - LastTime) * 0.0010000000474974513 * 20.0 >= num)
		{
			MoveFailedCountDown += deltaTime;
			if (MoveFailedCountDown >= 5.0)
			{
				character.SetActorLocation(TargetLocation.ToUeVector(false), "[TsTaskMoveToLocation]长时间处于某点", sweep: false);
				return true;
			}
		}
		else
		{
			MoveFailedCountDown = 0.0;
		}
		LastTime = Time.Instance.WorldTime;
		LastLocation.DeepCopy(character.ActorLocationProxy);
		return false;
	}

	private bool TryFindPathToTarget(Vector target)
	{
		if (MoveComp == null)
		{
			return false;
		}
		Action<ELevelEventState> item = (ELevelEventState _) =>
		{
			Finish(bSuccess: true);
		};
		return MoveComp.MoveController.NavigateMoveToLocation(new MoveToPointConfigImpl
		{
			Position = target,
			MoveState = ConvertToCharMoveState(TsMoveState),
			IsFly = TsIsFly,
			Distance = TsDistance,
			UseNearestDirection = false,
			CallbackList = new List<Action<ELevelEventState>> { item },
			ResetCondition = () => false
		}, true, clear: false, "TsTaskMoveToTarget.TryFindPathToTarget");
	}

	private ECharMoveState ConvertToCharMoveState(int state)
	{
		return state switch
		{
			1 => ECharMoveState.Walk, 
			2 => ECharMoveState.Run, 
			_ => ECharMoveState.Walk, 
		};
	}

	private bool GetMoveToTargetPosition(Vector outPosition)
	{
		switch (TsMoveMode)
		{
		case 1:
			outPosition.DeepCopy(TsTargetPos);
			break;
		case 2:
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid())
			{
				return false;
			}
			outPosition.DeepCopy(baseCharacter.CharacterActorComponent.ActorLocationProxy);
			break;
		}
		case 3:
		{
			EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(TsTargetEntityId);
			if (entityHandle == null || !entityHandle.Valid)
			{
				return false;
			}
			BaseActorComponent component = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
			outPosition.DeepCopy(component.ActorLocationProxy);
			break;
		}
		default:
			return false;
		}
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskMoveToTarget.TsTaskMoveToTarget_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskMoveToTarget()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskMoveToTarget(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskMoveToTarget(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
