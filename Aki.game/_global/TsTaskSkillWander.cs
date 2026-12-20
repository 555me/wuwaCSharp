using System;
using Aki.Config;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSkillWander.TsTaskSkillWander_C")]
public class TsTaskSkillWander : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const double THRESHOLD_RATE = 1.0 / 3.0;

	private const double OTHER_THRESHOLD_RATE = 0.6666666666666667;

	private const int NAV_INTERVAL_TIME = 3;

	private bool IsInitTsVariables;

	private bool TsForwardFirst;

	private float TsCheckSkillPeriod;

	private ECharMoveState TsMoveState = ECharMoveState.Walk;

	private int TsSkillType;

	private Vector TmpVector = Vector.Create();

	private Vector TmpSelfToTarget = Vector.Create();

	private Vector TmpForward = Vector.Create();

	private Vector TmpBackward = Vector.Create();

	private Vector TmpVector2 = Vector.Create();

	private Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private bool PreForward;

	private bool TsDebugLog;

	private bool TsWalkOff;

	private float NavigationInterval;

	private double NextCheckSkillTime;

	private Nullable SelectedSkillPrecondition;

	private AiRootMotionSuppressState RootMotionSuppressState;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSkillWander.TsTaskSkillWander_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ForwardFirst;

	private static int __PropertyOffset_CheckSkillPeriod;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_SkillType;

	private static int __PropertyOffset_DebugLog;

	private static int __PropertyOffset_WalkOff;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool ForwardFirst
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardFirst);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForwardFirst) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CheckSkillPeriod
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckSkillPeriod);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckSkillPeriod) = value;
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
	public unsafe int SkillType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillType) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugLog
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugLog);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugLog) = value;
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

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsForwardFirst = ForwardFirst;
			TsCheckSkillPeriod = CheckSkillPeriod;
			TsMoveState = ((MoveState == 2) ? ECharMoveState.Run : ECharMoveState.Walk);
			TsSkillType = SkillType;
			TsDebugLog = DebugLog;
			TsWalkOff = WalkOff;
			TmpVector = Vector.Create();
			TmpSelfToTarget = Vector.Create();
			TmpForward = Vector.Create();
			TmpBackward = Vector.Create();
			TmpVector2 = Vector.Create();
			TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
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
		if (((object)this).GetType() == typeof(TsTaskSkillWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		NavigationInterval = 3f;
		NextCheckSkillTime = 0.0;
		SelectedSkillPrecondition = null;
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController != null && aiController.CharAiDesignComp != null)
		{
			if (!TsWalkOff)
			{
				((EntityComponent)aiController.CharActorComp).Entity.GetComponent<CharacterMoveComponent>()?.SetWalkOffLedgeRecord(walkOff: false);
			}
			CharacterActorComponent charActorComp = aiController.CharActorComp;
			CharacterUnifiedStateComponent component = ((EntityComponent)charActorComp).Entity.GetComponent<CharacterUnifiedStateComponent>();
			if (aiController.CharAiDesignComp.Force3DMoveAndFacing)
			{
				AiControllerLibrary.Apply3DMoveState(charActorComp, ECharMoveState.Stand);
			}
			else
			{
				component?.SetMoveState(ECharMoveState.Stand);
			}
			AiControllerLibrary.SetRootMotionSuppressed(charActorComp, aiController.CharAiDesignComp.Force3DMoveAndFacing, ref RootMotionSuppressState);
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
		if (((object)this).GetType() == typeof(TsTaskSkillWander) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		NavigationInterval += deltaSeconds;
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		EntityHandle currentTarget = aiController.AiHateList.GetCurrentTarget();
		if (currentTarget == null || !currentTarget.Valid)
		{
			Finish(bSuccess: false);
			return;
		}
		if (aiController.CharAiDesignComp == null)
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		CharacterAiComponent charAiDesignComp = aiController.CharAiDesignComp;
		_ = charAiDesignComp.WaterMoveComp;
		bool force3DMoveAndFacing = charAiDesignComp.Force3DMoveAndFacing;
		AiControllerLibrary.SetRootMotionSuppressed(charActorComp, force3DMoveAndFacing, ref RootMotionSuppressState);
		if (force3DMoveAndFacing)
		{
			StopMoveToLocation(charActorComp);
		}
		CharacterActorComponent component = ((Entity)currentTarget.Entity).GetComponent<CharacterActorComponent>();
		MathUtils.Instance.InverseTransformPositionNoScale(component.FloorLocation, component.ActorRotationProxy, charActorComp.FloorLocation, TmpVector);
		double angleByVector2D = MathUtils.Instance.GetAngleByVector2D((IVector)(object)TmpVector);
		component.FloorLocation.Subtraction(charActorComp.FloorLocation, TmpSelfToTarget);
		double num = GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpSelfToTarget);
		double num2 = TmpSelfToTarget.Size();
		double num3 = Math.Max(num2 - (double)charActorComp.ScaledRadius - (double)component.ScaledRadius, 1E-08);
		TmpVector.DeepCopy(TmpSelfToTarget);
		if (force3DMoveAndFacing)
		{
			FVectorDouble val2 = Vector.op_Implicit(TmpSelfToTarget);
			if (val2.SizeSquared() > 9.99999993922529E-09)
			{
				val2.Normalize(9.99999993922529E-09);
			}
			TmpVector.FromUeVector(ref val2);
		}
		else
		{
			TmpVector.DivisionEqual(num2);
		}
		float angleOffsetInGravityForActor = GravityUtils.Instance.GetAngleOffsetInGravityForActor(charActorComp, charActorComp.ActorForwardProxy, TmpVector);
		if (NextCheckSkillTime == 0.0 || NextCheckSkillTime < Time.Instance.WorldTime)
		{
			NextCheckSkillTime = Time.Instance.WorldTime + (double)TsCheckSkillPeriod;
			if (!FindArea(aiController, num3, angleByVector2D, num, TmpVector))
			{
				Finish(bSuccess: false);
				return;
			}
		}
		else if (!SelectedSkillPrecondition.HasValue)
		{
			Finish(bSuccess: false);
			return;
		}
		MathUtils instance2 = MathUtils.Instance;
		AiSkillPrecondition value = SelectedSkillPrecondition.Value;
		bool flag = instance2.InRange(num3, value.DistanceRange.Value);
		MathUtils instance3 = MathUtils.Instance;
		double num4 = angleOffsetInGravityForActor;
		value = SelectedSkillPrecondition.Value;
		bool flag2 = instance3.InRange(num4, value.AngleRange.Value);
		value = SelectedSkillPrecondition.Value;
		FloatRange value2 = value.HeightRange.Value;
		bool flag3 = MathUtils.Instance.InRange(num, value2);
		double num5 = num - MathUtils.Instance.Clamp(num, (double)value2.Min, (double)value2.Max);
		if (charAiDesignComp.InWater && !IsHeightReachableInWater(charAiDesignComp, charActorComp, num, value2))
		{
			NextCheckSkillTime = Time.Instance.WorldTime + (double)TsCheckSkillPeriod;
			if (!FindArea(aiController, num3, angleByVector2D, num, TmpVector))
			{
				Finish(bSuccess: false);
				return;
			}
			value = SelectedSkillPrecondition.Value;
			value2 = value.HeightRange.Value;
			flag3 = MathUtils.Instance.InRange(num, value2);
			num5 = num - MathUtils.Instance.Clamp(num, (double)value2.Min, (double)value2.Max);
			MathUtils instance4 = MathUtils.Instance;
			value = SelectedSkillPrecondition.Value;
			flag = instance4.InRange(num3, value.DistanceRange.Value);
			MathUtils instance5 = MathUtils.Instance;
			double num6 = angleOffsetInGravityForActor;
			value = SelectedSkillPrecondition.Value;
			flag2 = instance5.InRange(num6, value.AngleRange.Value);
		}
		if ((flag & flag2) && (!force3DMoveAndFacing | flag3))
		{
			Finish(bSuccess: true);
			return;
		}
		AiBattleWanderGroup currentBattleWander = aiController.AiWanderInfos.GetCurrentBattleWander();
		value = SelectedSkillPrecondition.Value;
		FloatRange value3 = value.DistanceRange.Value;
		double num7 = (PreForward ? ((double)value3.Min * 0.6666666666666667 + (double)value3.Max * (1.0 / 3.0)) : ((double)value3.Min * (1.0 / 3.0) + (double)value3.Max * 0.6666666666666667));
		BaseUnifiedStateComponent component2 = ((EntityComponent)charActorComp).Entity.GetComponent<BaseUnifiedStateComponent>();
		float runTurnSpeed = currentBattleWander.RunTurnSpeed;
		if (force3DMoveAndFacing)
		{
			FVectorDouble moveDirect = Vector.op_Implicit(TmpSelfToTarget);
			if (moveDirect.SizeSquared() > 9.99999993922529E-09)
			{
				moveDirect.Normalize(9.99999993922529E-09);
			}
			FVectorDouble val4;
			FVectorDouble val5;
			if (flag & flag3)
			{
				if (num3 < num7)
				{
					moveDirect = -(ref moveDirect);
					PreForward = false;
				}
				else
				{
					PreForward = true;
				}
			}
			else
			{
				double num8 = num3 - MathUtils.Instance.Clamp(num3, (double)value3.Min, (double)value3.Max);
				FVectorDouble val3 = Vector.op_Implicit(charActorComp.MoveComp?.GravityUp ?? Vector.UpVectorProxy);
				val4 = (ref moveDirect) * num8;
				val5 = (ref val3) * num5;
				moveDirect = (ref val4) + (ref val5);
				if (moveDirect.SizeSquared() > 9.99999993922529E-09)
				{
					moveDirect.Normalize(9.99999993922529E-09);
				}
			}
			ECharMoveState eCharMoveState = (((flag && !flag2) || num3 < num7) ? ECharMoveState.Walk : TsMoveState);
			float turnSpeed = ((eCharMoveState == ECharMoveState.Run) ? currentBattleWander.RunTurnSpeed : currentBattleWander.TurnSpeeds((!PreForward) ? 1 : 0));
			val4 = component.ActorLocation;
			val5 = charActorComp.ActorLocation;
			AiControllerLibrary.Apply3DMoveInput(charAiDesignComp, charActorComp, eCharMoveState, in moveDirect, (ref val4) - (ref val5), turnSpeed);
			return;
		}
		ECharMoveState eCharMoveState2 = TsMoveState;
		if ((flag && !flag2) || num3 < num7)
		{
			eCharMoveState2 = ECharMoveState.Walk;
		}
		if (component2 == null || component2.MoveState != eCharMoveState2)
		{
			component2?.SetMoveState(eCharMoveState2);
		}
		TmpVector.DeepCopy(TmpSelfToTarget);
		if (num3 < num7)
		{
			runTurnSpeed = ((eCharMoveState2 == ECharMoveState.Run) ? runTurnSpeed : currentBattleWander.TurnSpeeds(1));
			TmpVector.UnaryNegation(TmpVector);
			PreForward = false;
		}
		else
		{
			runTurnSpeed = ((eCharMoveState2 == ECharMoveState.Run) ? runTurnSpeed : currentBattleWander.TurnSpeeds(0));
			PreForward = true;
		}
		GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpVector);
		if (flag)
		{
			StopMoveToLocation(charActorComp);
		}
		else if (NavigationInterval > 3f)
		{
			NavigationInterval = 0f;
			if (SetMoveToLocation(TmpVector, charActorComp, runTurnSpeed, component.ActorLocationProxy))
			{
				return;
			}
			StopMoveToLocation(charActorComp);
		}
		BaseMoveComponent component3 = ((EntityComponent)charActorComp).Entity.GetComponent<BaseMoveComponent>();
		if (component3 == null || !component3.MoveController.IsMovingToLocation())
		{
			if (component2 == null || component2.MoveState != ECharMoveState.Walk)
			{
				AiControllerLibrary.TurnToDirect(charActorComp, TmpVector, runTurnSpeed);
				charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(charActorComp.ActorForwardProxy), clearGravityDirect: true);
			}
			else
			{
				AiControllerLibrary.InputNearestDirection(charActorComp, TmpVector, TmpQuat, TmpVector2, runTurnSpeed, useNearestDirection: true, TmpSelfToTarget);
			}
		}
	}

	private static bool IsHeightReachableInWater(CharacterAiComponent aiComp, CharacterActorComponent selfActorComp, double height, FloatRange heightRange)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (!aiComp.InWater)
		{
			return true;
		}
		FVectorDouble actorLocation = selfActorComp.ActorLocation;
		double num = actorLocation.Z + height - (double)heightRange.Max;
		double num2 = actorLocation.Z + height - (double)heightRange.Min;
		FVectorDouble point = actorLocation;
		point.Z = MathUtils.Instance.Clamp(actorLocation.Z, num, num2);
		if (!AiWaterHelper.TryClampPoint(selfActorComp, ref point, 0f))
		{
			return true;
		}
		if (point.Z >= num)
		{
			return point.Z <= num2;
		}
		return false;
	}

	private void StopMoveToLocation(CharacterActorComponent character)
	{
		BaseMoveComponent component = ((EntityComponent)character).Entity.GetComponent<BaseMoveComponent>();
		if (component != null && component.MoveController.IsMovingToLocation())
		{
			component.MoveController.StopMoveToLocation("TsTaskSkillWander.StopMoveToLocation");
		}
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
		Vector val = component.MoveController.GetMoveToLocationLogic()?.GetLastMoveToLocation();
		if (val != null && GravityUtils.Instance.GetDistSquared2dForActor(actorComp, val, TmpVector2) < 10000.0)
		{
			return true;
		}
		return component.MoveController.NavigateMoveToLocation(new MoveToPointConfigImpl
		{
			Position = TmpVector2,
			TurnSpeed = turnSpeed,
			UseNearestDirection = true,
			FaceToPosition = facingDirection,
			ResetCondition = () => false
		}, true, clear: false, "TsTaskSkillWander.SetMoveToLocation");
	}

	private bool FindArea(AiController aiController, double distance, double targetAngle, double height, Vector selfToTarget)
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		CharacterAiComponent charAiDesignComp = aiController.CharAiDesignComp;
		bool force3DMoveAndFacing = charAiDesignComp.Force3DMoveAndFacing;
		CharacterSkillComponent component = ((EntityComponent)charAiDesignComp).Entity.GetComponent<CharacterSkillComponent>();
		BaseTagComponent component2 = ((EntityComponent)component).Entity.GetComponent<BaseTagComponent>();
		TmpForward.DeepCopy(selfToTarget);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(aiController.CharActorComp, TmpForward);
		TmpForward.Normalize(9.99999993922529E-09);
		TmpForward.UnaryNegation(TmpBackward);
		double num = 3.402823466E+38;
		double num2 = 3.402823466E+38;
		SelectedSkillPrecondition = null;
		EMoveDirection eMoveDirection = EMoveDirection.None;
		double num3 = 3.402823466E+38;
		int num4 = 0;
		if (TsDebugLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Owner", ((UnrealUObject)aiController.CharActorComp.Actor).GetName());
			buffer[1] = ("BT", ((UBTNode)this).TreeAsset);
			instance.Info((ELogModule)97, (ELogAuthor)6, "SkillWander Find Area", (ReadOnlySpan<(string, object)>)buffer);
		}
		foreach (int item in aiController.AiSkill.ActiveSkillGroup)
		{
			AiBaseSkill value = aiController.AiSkill.BaseSkill.Value;
			Span<int> arrayIntBytes = value.RandomSkills()[item].GetArrayIntBytes();
			for (int i = 0; i < arrayIntBytes.Length; i++)
			{
				int num5 = arrayIntBytes[i];
				AiSkillPrecondition value3;
				if (!aiController.AiSkill.SkillInfos.TryGetValue(num5, out var value2))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置技能库", new ReadOnlySpan<(string, object)>(("Id", (object)num5)));
				}
				else if (!aiController.AiSkill.SkillPreconditionMap.TryGetValue(value2.SkillPreconditionId, out value3))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置技能前置条件", new ReadOnlySpan<(string, object)>(("Id", (object)value2.SkillPreconditionId)));
				}
				else
				{
					if (value2.SkillWeight <= 0 || !AiLibrary.IsSkillAvailable(aiController, num5, component, component2, TsSkillType, targetAngle, height, 0.0, 0.0, checkDistanceAndAngle: false, TsDebugLog, !force3DMoveAndFacing))
					{
						continue;
					}
					if (charAiDesignComp.InWater && !IsHeightReachableInWater(charAiDesignComp, aiController.CharActorComp, height, value3.HeightRange.Value))
					{
						if (TsDebugLog)
						{
							Log.Instance.Info((ELogModule)97, (ELogAuthor)116, "[TaskSkillWander] Failed: HeightUnreachableInWater", new ReadOnlySpan<(string, object)>(("Actor", (object)((UnrealUObject)aiController.CharActorComp.Actor).GetName())));
						}
						continue;
					}
					num4++;
					FloatRange value4 = value3.DistanceRange.Value;
					if (distance < (double)value4.Min)
					{
						if (TsForwardFirst && eMoveDirection == EMoveDirection.Forward)
						{
							if (TsDebugLog)
							{
								Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "    Failed: ForwardFirst", default(ReadOnlySpan<(string, object)>));
							}
							continue;
						}
						double num6 = (double)value4.Min - distance;
						if (num3 < num6 || num2 < num6)
						{
							if (TsDebugLog)
							{
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
								buffer2[0] = ("MoveDist", num6);
								buffer2[1] = ("MinDistance", num3);
								buffer2[2] = ("MinBackwardBlock", num2);
								instance2.Info((ELogModule)97, (ELogAuthor)6, "    Failed: BackwardBlock or MinDistance", (ReadOnlySpan<(string, object)>)buffer2);
							}
						}
						else if (!force3DMoveAndFacing && AiControllerLibrary.NavigationBlockDirection(((UBTTask_BlueprintBase)this).AIOwner, aiController.CharActorComp.ActorLocationProxy, TmpBackward, (float)num6))
						{
							num2 = num6;
							if (TsDebugLog)
							{
								Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "    Failed: BackwardBlock", new ReadOnlySpan<(string, object)>(("MoveDist", (object)num6)));
							}
						}
						else
						{
							eMoveDirection = EMoveDirection.Backward;
							num3 = num6;
							SelectedSkillPrecondition = value3;
						}
						continue;
					}
					if (!(distance > (double)value4.Max))
					{
						SelectedSkillPrecondition = value3;
						break;
					}
					if (!TsForwardFirst && eMoveDirection == EMoveDirection.Backward)
					{
						if (TsDebugLog)
						{
							Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "    Failed: BackwardFirst", default(ReadOnlySpan<(string, object)>));
						}
						continue;
					}
					double num7 = distance - (double)value4.Max;
					if (num3 < num7 || num < num7)
					{
						if (TsDebugLog)
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
							buffer3[0] = ("MoveDist", num7);
							buffer3[1] = ("MinDistance", num3);
							buffer3[2] = ("MinForwardBlock", num);
							instance3.Info((ELogModule)97, (ELogAuthor)6, "    Failed: ForwardBlock or MinDistance", (ReadOnlySpan<(string, object)>)buffer3);
						}
					}
					else if (!force3DMoveAndFacing && AiControllerLibrary.NavigationBlockDirection(((UBTTask_BlueprintBase)this).AIOwner, aiController.CharActorComp.ActorLocationProxy, TmpForward, (float)num7))
					{
						num = num7;
						if (TsDebugLog)
						{
							Log.Instance.Info((ELogModule)97, (ELogAuthor)6, "    Failed: ForwardBlock", new ReadOnlySpan<(string, object)>(("MoveDist", (object)num7)));
						}
					}
					else
					{
						eMoveDirection = EMoveDirection.Forward;
						num3 = num7;
						SelectedSkillPrecondition = value3;
					}
				}
			}
		}
		if (TsDebugLog)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
			buffer4[0] = ("Owner", ((UnrealUObject)aiController.CharActorComp.Actor).GetName());
			buffer4[1] = ("Examined", num4);
			buffer4[2] = ("Selected", SelectedSkillPrecondition.HasValue);
			buffer4[3] = ("Direction", eMoveDirection.ToString());
			buffer4[4] = ("MinDistance", num3);
			instance4.Info((ELogModule)97, (ELogAuthor)116, "[SkillWander] Find Area Result", (ReadOnlySpan<(string, object)>)buffer4);
		}
		return SelectedSkillPrecondition.HasValue;
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			BaseMoveComponent component = ((EntityComponent)tsAiController.AiController.CharActorComp).Entity.GetComponent<BaseMoveComponent>();
			component?.MoveController.StopMoveToLocation("TsTaskSkillWander.OnClear");
			AiControllerLibrary.ClearInput(tsAiController);
			AiControllerLibrary.RestoreRootMotion(tsAiController.AiController?.CharActorComp, ref RootMotionSuppressState);
			if (!TsWalkOff)
			{
				component?.SetWalkOffLedgeRecord(walkOff: true);
			}
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSkillWander.TsTaskSkillWander_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskSkillWander()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskSkillWander(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskSkillWander(nint NativeObjectPtr)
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
