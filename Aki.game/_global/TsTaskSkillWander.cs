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

	private Vector LastDestination = Vector.Create();

	private bool PreForward;

	private bool TsDebugLog;

	private bool TsWalkOff;

	private float NavigationInterval;

	private double NextCheckSkillTime;

	private Nullable SelectedSkillPrecondition;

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
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController != null)
		{
			if (!TsWalkOff)
			{
				((EntityComponent)aiController.CharActorComp).Entity.GetComponent<CharacterMoveComponent>()?.SetWalkOffLedgeRecord(walkOff: false);
			}
			((EntityComponent)aiController.CharActorComp).Entity.GetComponent<CharacterUnifiedStateComponent>()?.SetMoveState(TsMoveState);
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
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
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
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		CharacterActorComponent component = ((Entity)currentTarget.Entity).GetComponent<CharacterActorComponent>();
		MathUtils.Instance.InverseTransformPositionNoScale(component.FloorLocation, component.ActorRotationProxy, charActorComp.FloorLocation, TmpVector);
		double angleByVector2D = MathUtils.Instance.GetAngleByVector2D((IVector)(object)TmpVector);
		component.FloorLocation.Subtraction(charActorComp.FloorLocation, TmpSelfToTarget);
		double height = GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpSelfToTarget);
		double num = TmpSelfToTarget.Size();
		double num2 = Math.Max(num - (double)charActorComp.ScaledRadius - (double)component.ScaledRadius, 1E-08);
		TmpVector.DeepCopy(TmpSelfToTarget);
		TmpVector.DivisionEqual(num);
		float angleOffsetInGravityForActor = GravityUtils.Instance.GetAngleOffsetInGravityForActor(charActorComp, charActorComp.ActorForwardProxy, TmpVector);
		if (NextCheckSkillTime == 0.0 || NextCheckSkillTime < Time.Instance.WorldTime)
		{
			NextCheckSkillTime = Time.Instance.WorldTime + (double)TsCheckSkillPeriod;
			if (!FindArea(aiController, num2, angleByVector2D, height, TmpVector))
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
		bool flag = instance2.InRange(num2, value.DistanceRange.Value);
		MathUtils instance3 = MathUtils.Instance;
		double num3 = angleOffsetInGravityForActor;
		value = SelectedSkillPrecondition.Value;
		bool flag2 = instance3.InRange(num3, value.AngleRange.Value);
		if (flag & flag2)
		{
			Finish(bSuccess: true);
			return;
		}
		AiBattleWanderGroup currentBattleWander = aiController.AiWanderInfos.GetCurrentBattleWander();
		value = SelectedSkillPrecondition.Value;
		FloatRange value2 = value.DistanceRange.Value;
		double num4 = (PreForward ? ((double)value2.Min * 0.6666666666666667 + (double)value2.Max * (1.0 / 3.0)) : ((double)value2.Min * (1.0 / 3.0) + (double)value2.Max * 0.6666666666666667));
		BaseUnifiedStateComponent component2 = ((EntityComponent)charActorComp).Entity.GetComponent<BaseUnifiedStateComponent>();
		ECharMoveState eCharMoveState = TsMoveState;
		if ((flag && !flag2) || num2 < num4)
		{
			eCharMoveState = ECharMoveState.Walk;
		}
		if (component2 == null || component2.MoveState != eCharMoveState)
		{
			component2?.SetMoveState(eCharMoveState);
		}
		float runTurnSpeed = currentBattleWander.RunTurnSpeed;
		TmpVector.DeepCopy(TmpSelfToTarget);
		if (num2 < num4)
		{
			runTurnSpeed = ((eCharMoveState == ECharMoveState.Run) ? runTurnSpeed : currentBattleWander.TurnSpeeds(1));
			TmpVector.UnaryNegation(TmpVector);
			PreForward = false;
		}
		else
		{
			runTurnSpeed = ((eCharMoveState == ECharMoveState.Run) ? runTurnSpeed : currentBattleWander.TurnSpeeds(0));
			PreForward = true;
		}
		GravityUtils.Instance.ConvertToPlanarVectorForActor(charActorComp, TmpVector);
		if (!flag && NavigationInterval > 3f)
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
				charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(charActorComp.ActorForwardProxy));
			}
			else
			{
				AiControllerLibrary.InputNearestDirection(charActorComp, TmpVector, TmpQuat, TmpVector2, runTurnSpeed, useNearestDirection: true, TmpSelfToTarget);
			}
		}
	}

	private void StopMoveToLocation(CharacterActorComponent character)
	{
		BaseMoveComponent component = ((EntityComponent)character).Entity.GetComponent<BaseMoveComponent>();
		if (component != null && component.MoveController.IsMovingToLocation())
		{
			component.MoveController.StopMoveToLocation("TsTaskSkillWander.StopMoveToLocation");
		}
		Vector lastDestination = LastDestination;
		if (lastDestination != null)
		{
			lastDestination.Reset();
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
		if ((!LastDestination.IsNearlyZero(9.999999747378752E-05) || Vector.Dist(LastDestination, TmpVector2) < 100.0) && component.MoveController.IsMovingToLocation())
		{
			LastDestination.DeepCopy(TmpVector2);
			return true;
		}
		LastDestination.DeepCopy(TmpVector2);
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
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		CharacterSkillComponent component = ((EntityComponent)aiController.CharAiDesignComp).Entity.GetComponent<CharacterSkillComponent>();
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
		if (TsDebugLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Owner", ((UnrealUObject)aiController.CharActorComp.Actor).GetName());
			buffer[1] = ("BT", ((UBTNode)this).TreeAsset);
			instance.Info((ELogModule)95, (ELogAuthor)6, "SkillWander Find Area", (ReadOnlySpan<(string, object)>)buffer);
		}
		foreach (int item in aiController.AiSkill.ActiveSkillGroup)
		{
			AiBaseSkill value = aiController.AiSkill.BaseSkill.Value;
			Span<int> arrayIntBytes = value.RandomSkills()[item].GetArrayIntBytes();
			for (int i = 0; i < arrayIntBytes.Length; i++)
			{
				int num4 = arrayIntBytes[i];
				AiSkillPrecondition value3;
				if (!aiController.AiSkill.SkillInfos.TryGetValue(num4, out var value2))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置技能库", new ReadOnlySpan<(string, object)>(("Id", (object)num4)));
				}
				else if (!aiController.AiSkill.SkillPreconditionMap.TryGetValue(value2.SkillPreconditionId, out value3))
				{
					Log.Instance.Error((ELogModule)27, (ELogAuthor)6, "没有配置技能前置条件", new ReadOnlySpan<(string, object)>(("Id", (object)value2.SkillPreconditionId)));
				}
				else
				{
					if (value2.SkillWeight <= 0 || !AiLibrary.IsSkillAvailable(aiController, num4, component, component2, TsSkillType, targetAngle, height, 0.0, 0.0, checkDistanceAndAngle: false, TsDebugLog))
					{
						continue;
					}
					FloatRange value4 = value3.DistanceRange.Value;
					if (distance < (double)value4.Min)
					{
						if (TsForwardFirst && eMoveDirection == EMoveDirection.Forward)
						{
							if (TsDebugLog)
							{
								Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "    Failed: ForwardFirst", default(ReadOnlySpan<(string, object)>));
							}
							continue;
						}
						double num5 = (double)value4.Min - distance;
						if (num3 < num5 || num2 < num5)
						{
							if (TsDebugLog)
							{
								Log instance2 = Log.Instance;
								_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
								buffer2[0] = ("MoveDist", num5);
								buffer2[1] = ("MinDistance", num3);
								buffer2[2] = ("MinBackwardBlock", num2);
								instance2.Info((ELogModule)95, (ELogAuthor)6, "    Failed: BackwardBlock or MinDistance", (ReadOnlySpan<(string, object)>)buffer2);
							}
						}
						else if (AiControllerLibrary.NavigationBlockDirection(((UBTTask_BlueprintBase)this).AIOwner, aiController.CharActorComp.ActorLocationProxy, TmpBackward, (float)num5))
						{
							num2 = num5;
							if (TsDebugLog)
							{
								Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "    Failed: BackwardBlock", new ReadOnlySpan<(string, object)>(("MoveDist", (object)num5)));
							}
						}
						else
						{
							eMoveDirection = EMoveDirection.Backward;
							num3 = num5;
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
							Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "    Failed: BackwardFirst", default(ReadOnlySpan<(string, object)>));
						}
						continue;
					}
					double num6 = distance - (double)value4.Max;
					if (num3 < num6 || num < num6)
					{
						if (TsDebugLog)
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
							buffer3[0] = ("MoveDist", num6);
							buffer3[1] = ("MinDistance", num3);
							buffer3[2] = ("MinForwardBlock", num);
							instance3.Info((ELogModule)95, (ELogAuthor)6, "    Failed: ForwardBlock or MinDistance", (ReadOnlySpan<(string, object)>)buffer3);
						}
					}
					else if (AiControllerLibrary.NavigationBlockDirection(((UBTTask_BlueprintBase)this).AIOwner, aiController.CharActorComp.ActorLocationProxy, TmpForward, (float)num6))
					{
						num = num6;
						if (TsDebugLog)
						{
							Log.Instance.Info((ELogModule)95, (ELogAuthor)6, "    Failed: ForwardBlock", new ReadOnlySpan<(string, object)>(("MoveDist", (object)num6)));
						}
					}
					else
					{
						eMoveDirection = EMoveDirection.Forward;
						num3 = num6;
						SelectedSkillPrecondition = value3;
					}
				}
			}
		}
		return SelectedSkillPrecondition.HasValue;
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			BaseMoveComponent component = ((EntityComponent)tsAiController.AiController.CharActorComp).Entity.GetComponent<BaseMoveComponent>();
			component?.MoveController.StopMoveToLocation("TsTaskSkillWander.OnClear");
			Vector lastDestination = LastDestination;
			if (lastDestination != null)
			{
				lastDestination.Reset();
			}
			AiControllerLibrary.ClearInput(tsAiController);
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
