using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskBattleWander.TsTaskBattleWander_C")]
public class TsTaskBattleWander : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const int MAX_DISTANCE_INDEX = 4;

	private const int SUM_WEIGHT = 100;

	private const int TRIGGER_PERIOD = 500;

	private const int NAV_INTERVAL_TIME = 3;

	private bool IsInitTsVariables;

	private int TsMoveState;

	private float TsAllyDetect;

	private bool TsWalkOff;

	private int DistanceIndex;

	private EMoveDirection DirectIndex = EMoveDirection.None;

	private double EndTime;

	private double NextPickDirectTime;

	private double RandomVerticalRatio;

	private Vector TmpVector = Vector.Create();

	private Vector TmpOffset = Vector.Create();

	private Vector TmpDirection = Vector.Create();

	private Vector TmpVector2 = Vector.Create();

	private Vector LastDestination = Vector.Create();

	private Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private double NextTriggerTime;

	private float NavigationInterval;

	private AiRootMotionSuppressState RootMotionSuppressState;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskBattleWander.TsTaskBattleWander_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_AllyDetect;

	private static int __PropertyOffset_WalkOff;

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
	public unsafe float AllyDetect
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllyDetect);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AllyDetect) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool WalkOff
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkOff);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkOff) = value;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	protected unsafe virtual void InitTsVariables()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskBattleWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("InitTsVariables"), StaticClass(), ref num, ref num2))
		{
			InitTsVariables_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void InitTsVariables_Implementation()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMoveState = MoveState;
			TsAllyDetect = AllyDetect;
			TsWalkOff = WalkOff;
		}
		if (TmpVector == null)
		{
			TmpVector = Vector.Create();
			TmpOffset = Vector.Create();
			TmpVector2 = Vector.Create();
			TmpDirection = Vector.Create();
			TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
			LastDestination = Vector.Create();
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
		if (((object)this).GetType() == typeof(TsTaskBattleWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		DistanceIndex = 4;
		if (!(ownerController is TsAiController tsAiController))
		{
			return;
		}
		AiController aiController = tsAiController.AiController;
		if (aiController.CharAiDesignComp != null)
		{
			if (!TsWalkOff)
			{
				((EntityComponent)aiController.CharActorComp).Entity.GetComponent<CharacterMoveComponent>()?.SetWalkOffLedgeRecord(walkOff: false);
			}
			if (aiController.CharAiDesignComp.Force3DMoveAndFacing)
			{
				AiControllerLibrary.Apply3DMoveState(aiController.CharActorComp, ECharMoveState.Stand);
			}
			if (aiController.AiWanderInfos?.AiBattleWanderGroups == null || aiController.AiWanderInfos.AiBattleWanderGroups.Count == 0)
			{
				Log instance = Log.Instance;
				AiBase value = aiController.AiBase.Value;
				(string, object) reference = ("AiBaseId", value.Id);
				instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置战斗游荡", new ReadOnlySpan<(string, object)>(in reference));
				return;
			}
			EndTime = Time.Instance.WorldTime + aiController.AiWanderInfos.RandomBattleWanderEndTime();
			aiController.AiWanderInfos.BattleWanderAddTime = 0f;
			NextPickDirectTime = 0.0;
			NextTriggerTime = 0.0;
			NavigationInterval = 3f;
			DistanceIndex = -1;
			DirectIndex = EMoveDirection.None;
			RandomVerticalRatio = 0.0;
			AiControllerLibrary.SetRootMotionSuppressed(aiController.CharActorComp, aiController.CharAiDesignComp.Force3DMoveAndFacing, ref RootMotionSuppressState);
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
		if (((object)this).GetType() == typeof(TsTaskBattleWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		NavigationInterval += deltaSeconds;
		if (!(ownerController is TsAiController tsAiController))
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			Finish(bSuccess: false);
			return;
		}
		AiController aiController = tsAiController.AiController;
		if (aiController.CharAiDesignComp == null || aiController.AiWanderInfos?.AiBattleWanderGroups == null || aiController.AiWanderInfos.AiBattleWanderGroups.Count == 0)
		{
			Finish(bSuccess: false);
			return;
		}
		if (EndTime + (double)aiController.AiWanderInfos.BattleWanderAddTime < Time.Instance.WorldTime)
		{
			Finish(bSuccess: true);
			return;
		}
		AiBattleWanderGroup wanderData = GetWanderData(aiController);
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		bool force3DMoveAndFacing = aiController.CharAiDesignComp.Force3DMoveAndFacing;
		AiControllerLibrary.SetRootMotionSuppressed(charActorComp, force3DMoveAndFacing, ref RootMotionSuppressState);
		EntityHandle currentTarget = aiController.AiHateList.GetCurrentTarget();
		if (currentTarget == null || !currentTarget.Valid)
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent component = ((Entity)currentTarget.Entity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			Finish(bSuccess: false);
			return;
		}
		if (force3DMoveAndFacing)
		{
			StopMoveToLocation(charActorComp);
		}
		if (Time.Instance.Now < NextTriggerTime)
		{
			SetInputParams(aiController, charActorComp, component, wanderData, force3DMoveAndFacing);
			return;
		}
		NextTriggerTime = Time.Instance.Now + 500.0;
		component.ActorLocationProxy.Subtraction(charActorComp.ActorLocationProxy, TmpOffset);
		if (!force3DMoveAndFacing)
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpOffset);
		}
		double num = TmpOffset.Size();
		if (num < 1E-08)
		{
			charActorComp.ActorForwardProxy.Multiply(-1.0, TmpVector);
			charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector), !force3DMoveAndFacing);
			return;
		}
		if (num <= (double)wanderData.DistanceRange(0))
		{
			DistanceIndex = 0;
			DirectIndex = EMoveDirection.Backward;
			RandomVerticalRatio = 0.0;
		}
		else if (num > (double)wanderData.DistanceRange(3))
		{
			DistanceIndex = 4;
			DirectIndex = EMoveDirection.Forward;
			RandomVerticalRatio = 0.0;
		}
		else if (NextPickDirectTime < Time.Instance.WorldTime)
		{
			PickDirect(aiController, wanderData);
			double worldTime = Time.Instance.WorldTime;
			MathUtils instance2 = MathUtils.Instance;
			FloatRange value = wanderData.WanderTime.Value;
			double num2 = value.Min;
			value = wanderData.WanderTime.Value;
			NextPickDirectTime = worldTime + instance2.GetRandomRange(num2, (double)value.Max);
		}
		SetInputParams(aiController, charActorComp, component, wanderData, force3DMoveAndFacing);
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			BaseMoveComponent component = ((EntityComponent)tsAiController.AiController.CharActorComp).Entity.GetComponent<BaseMoveComponent>();
			component?.MoveController.StopMoveToLocation("TsTaskBattleWander.OnClear");
			LastDestination.Reset();
			AiControllerLibrary.ClearInput(tsAiController);
			AiControllerLibrary.RestoreRootMotion(tsAiController.AiController?.CharActorComp, ref RootMotionSuppressState);
			if (!TsWalkOff)
			{
				component?.SetWalkOffLedgeRecord(walkOff: true);
			}
		}
	}

	private AiBattleWanderGroup GetWanderData(AiController aiController)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return aiController.AiWanderInfos.GetCurrentBattleWander();
	}

	private static ECharMoveState ToSpeedState(int moveState)
	{
		return moveState switch
		{
			1 => ECharMoveState.Walk, 
			2 => ECharMoveState.Run, 
			3 => ECharMoveState.Sprint, 
			_ => ECharMoveState.Walk, 
		};
	}

	private bool PickDirect(AiController aiController, AiBattleWanderGroup wanderData)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle currentTarget = aiController.AiHateList.GetCurrentTarget();
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (currentTarget == null || !currentTarget.Valid)
		{
			return false;
		}
		CharacterActorComponent component = ((Entity)currentTarget.Entity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return false;
		}
		CharacterAiComponent charAiDesignComp = aiController.CharAiDesignComp;
		bool force3DMoveAndFacing = charAiDesignComp.Force3DMoveAndFacing;
		component.ActorLocationProxy.Subtraction(charActorComp.ActorLocationProxy, TmpOffset);
		if (!force3DMoveAndFacing)
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpOffset);
		}
		double distance = TmpOffset.Size() - (double)charActorComp.ScaledRadius - (double)component.ScaledRadius;
		DistanceIndex = FindDistanceIndexByDistance(wanderData, distance);
		FindDirectByWeights(wanderData);
		CheckNavigationAndAllyBlock(aiController, TmpOffset, distance);
		ECharMoveState moveState = ((DirectIndex == EMoveDirection.None) ? ECharMoveState.Stand : ToSpeedState(TsMoveState));
		if (force3DMoveAndFacing)
		{
			RandomVerticalRatio = ((DirectIndex == EMoveDirection.None) ? 0.0 : PickRandomVerticalRatio(charAiDesignComp, charActorComp));
			AiControllerLibrary.Apply3DMoveState(charActorComp, moveState);
		}
		else if (!ShouldUseStraightMove())
		{
			CharacterUnifiedStateComponent component2 = ((EntityComponent)charAiDesignComp).Entity.GetComponent<CharacterUnifiedStateComponent>();
			if (((EntityComponent)component2).Valid)
			{
				component2.SetMoveState(moveState);
			}
		}
		return true;
	}

	private int FindDistanceIndexByDistance(AiBattleWanderGroup wanderData, double distance)
	{
		int i;
		for (i = 0; i < 4 && !(distance <= (double)wanderData.DistanceRange(i)); i++)
		{
		}
		return i;
	}

	private void FindDirectByWeights(AiBattleWanderGroup wanderData)
	{
		if (DistanceIndex == 0)
		{
			DirectIndex = EMoveDirection.Backward;
			return;
		}
		if (DistanceIndex == 4)
		{
			DirectIndex = EMoveDirection.Forward;
			return;
		}
		float[] array = DistanceIndex switch
		{
			1 => wanderData.NearActionRates(), 
			2 => wanderData.MiddleActionRates(), 
			_ => wanderData.FarActionRates(), 
		};
		double num = MathUtils.Instance.GetRandomRange(0.0, 100.0);
		int i;
		for (i = 0; i < array.Length && num >= (double)array[i]; i++)
		{
			num -= (double)array[i];
		}
		DirectIndex = (EMoveDirection)i;
	}

	private void CheckNavigationAndAllyBlock(AiController aiController, Vector offset, double distance)
	{
		if (DirectIndex != EMoveDirection.None && !(distance <= 1E-08))
		{
			TmpVector.DeepCopy(offset);
			TmpVector.DivisionEqual(distance);
			if (AiControllerLibrary.AllyOnPath(aiController, TmpVector, TsAllyDetect, DirectIndex))
			{
				DirectIndex = EMoveDirection.None;
			}
			else
			{
				GravityUtils.Instance.TurnVectorByDirectionInGravityForActor(aiController.CharActorComp, TmpVector, DirectIndex);
			}
		}
	}

	private void SetInputParams(AiController aiController, CharacterActorComponent character, CharacterActorComponent targetCharacter, AiBattleWanderGroup wanderData, bool force3DMoveAndFacing)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		CharacterAiComponent charAiDesignComp = aiController.CharAiDesignComp;
		FVectorDouble actorLocation = targetCharacter.ActorLocation;
		FVectorDouble actorLocation2 = character.ActorLocation;
		FVectorDouble faceDirect = (ref actorLocation) - (ref actorLocation2);
		if (DirectIndex == EMoveDirection.None)
		{
			AiControllerLibrary.ClearInput(aiController);
			if (force3DMoveAndFacing)
			{
				AiControllerLibrary.Set3DMoveFace(character, in faceDirect, wanderData.RunTurnSpeed);
			}
			else if (ShouldUseStraightMove())
			{
				AiControllerLibrary.TurnToTarget(character, targetCharacter.ActorLocationProxy, wanderData.RunTurnSpeed);
			}
			return;
		}
		float turnSpeed = ((TsMoveState == 2) ? wanderData.RunTurnSpeed : wanderData.TurnSpeeds((int)DirectIndex));
		if (force3DMoveAndFacing)
		{
			FVectorDouble inOutVector = faceDirect;
			GravityUtils.Instance.TurnVectorByDirection3DForActor(character, ref inOutVector, DirectIndex, RandomVerticalRatio);
			if (inOutVector.SizeSquared() > 9.99999993922529E-09)
			{
				inOutVector.Normalize(9.99999993922529E-09);
			}
			AiControllerLibrary.Apply3DMoveInput(charAiDesignComp, character, ToSpeedState(TsMoveState), in inOutVector, in faceDirect, turnSpeed);
			return;
		}
		if (ShouldUseStraightMove())
		{
			StopMoveToLocation(character);
			SetStraightMoveInput(character, targetCharacter, turnSpeed);
			return;
		}
		targetCharacter.ActorLocationProxy.Subtraction(character.ActorLocationProxy, TmpOffset);
		TmpDirection.DeepCopy(TmpOffset);
		GravityUtils.Instance.TurnVectorByDirectionInGravityForActor(character, TmpOffset, DirectIndex);
		if (NavigationInterval > 3f)
		{
			NavigationInterval = 0f;
			if (SetMoveToLocation(TmpOffset, character, turnSpeed, targetCharacter.ActorLocationProxy))
			{
				return;
			}
			StopMoveToLocation(character);
		}
		if (DirectIndex != EMoveDirection.None && AiControllerLibrary.NavigationBlockDirectionE(((UBTTask_BlueprintBase)this).AIOwner, character.ActorLocationProxy, character.ActorForwardProxy, DirectIndex))
		{
			DirectIndex = EMoveDirection.None;
			AiControllerLibrary.ClearInput(aiController);
			return;
		}
		BaseMoveComponent component = ((EntityComponent)character).Entity.GetComponent<BaseMoveComponent>();
		if (component == null || !component.MoveController.IsMovingToLocation())
		{
			BaseUnifiedStateComponent component2 = ((EntityComponent)character).Entity.GetComponent<BaseUnifiedStateComponent>();
			if (component2 == null || component2.MoveState != ECharMoveState.Walk)
			{
				AiControllerLibrary.TurnToDirect(character, TmpOffset, turnSpeed);
				character.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(character.ActorForwardProxy), clearGravityDirect: true);
			}
			else
			{
				GravityUtils.Instance.ConvertToPlanarVectorForActor(character, TmpOffset);
				AiControllerLibrary.InputNearestDirection(character, TmpOffset, TmpQuat, TmpVector2, turnSpeed, useNearestDirection: true, TmpDirection);
			}
		}
	}

	private bool ShouldUseStraightMove()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		AAIController aIOwner = ((UBTTask_BlueprintBase)this).AIOwner;
		object obj;
		if (aIOwner == null)
		{
			obj = null;
		}
		else
		{
			ACharacter character = ((AController)aIOwner).Character;
			obj = ((character != null) ? character.CharacterMovement : null);
		}
		UCharacterMovementComponent val = (UCharacterMovementComponent)obj;
		if (val == null)
		{
			return false;
		}
		if (val.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6))
		{
			return val.CustomMovementMode == 16;
		}
		return false;
	}

	private void SetStraightMoveInput(CharacterActorComponent character, CharacterActorComponent targetCharacter, float turnSpeed)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		targetCharacter.ActorLocationProxy.Subtraction(character.ActorLocationProxy, TmpOffset);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(character, TmpOffset);
		GravityUtils.Instance.TurnVectorByDirectionInGravityForActor(character, TmpOffset, DirectIndex);
		if (!TmpOffset.IsNearlyZero(9.999999747378752E-05))
		{
			TmpOffset.Normalize(9.99999993922529E-09);
		}
		AiControllerLibrary.TurnToTarget(character, targetCharacter.ActorLocationProxy, turnSpeed);
		character.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpOffset), clearGravityDirect: true);
	}

	private void StopMoveToLocation(CharacterActorComponent character)
	{
		BaseMoveComponent component = ((EntityComponent)character).Entity.GetComponent<BaseMoveComponent>();
		if (component != null && component.MoveController.IsMovingToLocation())
		{
			component?.MoveController.StopMoveToLocation("TsTaskBattleWander.StopMoveToLocation");
		}
		LastDestination.Reset();
	}

	private bool SetMoveToLocation(Vector target, CharacterActorComponent actorComp, float turnSpeed, Vector facingDirection)
	{
		TmpVector2.DeepCopy(target);
		TmpVector2.AdditionEqual(actorComp.ActorLocationProxy);
		BaseMoveComponent component = ((EntityComponent)actorComp).Entity.GetComponent<BaseMoveComponent>();
		if (component == null)
		{
			return false;
		}
		if ((!LastDestination.IsNearlyZero(9.999999747378752E-05) || Vector.Dist(LastDestination, TmpVector2) < 100.0) && component.MoveController.IsMovingToLocation())
		{
			LastDestination.DeepCopy(TmpVector2);
			return true;
		}
		LastDestination.DeepCopy(TmpVector2);
		bool flag = (DirectIndex == EMoveDirection.Left || DirectIndex == EMoveDirection.Right) && actorComp.WanderDirectionType == EWanderDirectionType.FB;
		return component.MoveController.NavigateMoveToLocation(new MoveToPointConfigImpl
		{
			Position = TmpVector2,
			TurnSpeed = turnSpeed,
			UseNearestDirection = !flag,
			FaceToPosition = (flag ? null : facingDirection),
			ResetCondition = () => false
		}, true, clear: false, "TsTaskBattleWander.SetMoveToLocation");
	}

	private static double PickRandomVerticalRatio(CharacterAiComponent aiComp, CharacterActorComponent character)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		double num = MathUtils.Instance.GetRandomFloatNumber(-0.6f, 0.6f);
		if (aiComp.InWater && WaterUtils.TryGetWaterSurfaceAndBottomDeltaZ(character.ActorLocation, out var surfaceDeltaZ, out var bottomDeltaZ, out var inAirVolume) && !inAirVolume)
		{
			float num2 = character.ScaledHalfHeight + 100f;
			if (surfaceDeltaZ < (double)num2 && num > 0.0)
			{
				num = 0.0 - Math.Abs(num);
			}
			else if (0.0 - bottomDeltaZ < (double)num2 && num < 0.0)
			{
				num = Math.Abs(num);
			}
		}
		return num;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskBattleWander.TsTaskBattleWander_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskBattleWander()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskBattleWander(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskBattleWander(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_InitTsVariables_Implementation()
	{
		InitTsVariables_Implementation();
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
