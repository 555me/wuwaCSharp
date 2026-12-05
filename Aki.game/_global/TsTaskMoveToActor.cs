using System;
using System.Collections.Generic;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskMoveToActor.TsTaskMoveToActor_C")]
public class TsTaskMoveToActor : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float NAVIGATION_COMPLETE_DISTANCE = 10f;

	private const float DEFAULT_MAX_EXECUTION_TIME = 10000f;

	private const string CURRENT_PLAYER = "_currentPlayer";

	private bool IsInitTsVariables;

	private int TsMoveState;

	private bool TsNavigationOn;

	private string TsBlackboardKeyActor = "";

	private float TsEndDistance;

	private float TsTurnSpeed;

	private float TsFixPeriod;

	private bool TsWalkOff;

	private bool TsUseBounds;

	private bool TsFixFacingWhenEnableRVO;

	private Vector? SelectedTargetLocation;

	private bool FoundPath;

	private List<Vector>? NavigationPath;

	private int CurrentNavigationIndex;

	private double NextCheckTime;

	private Vector? CacheVector;

	private Vector? CacheVector2;

	private double ExecuteTimeStamp;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskMoveToActor.TsTaskMoveToActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_NavigationOn;

	private static int __PropertyOffset_BlackboardKeyActor;

	private static int __PropertyOffset_EndDistance;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_FixPeriod;

	private static int __PropertyOffset_WalkOff;

	private static int __PropertyOffset_UseBounds;

	private static int __PropertyOffset_EndDistanceAllPoints;

	private static int __PropertyOffset_MaxExecuteTime;

	private static int __PropertyOffset_FixFacingWhenEnableRVO;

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
	public unsafe bool NavigationOn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationOn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationOn) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardKeyActor
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyActor));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyActor), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float EndDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float TurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float FixPeriod
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FixPeriod);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FixPeriod) = value;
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

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool UseBounds
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseBounds);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseBounds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EndDistanceAllPoints
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistanceAllPoints);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistanceAllPoints) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxExecuteTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxExecuteTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxExecuteTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool FixFacingWhenEnableRVO
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FixFacingWhenEnableRVO);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FixFacingWhenEnableRVO) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMoveState = MoveState;
			TsNavigationOn = NavigationOn;
			TsBlackboardKeyActor = BlackboardKeyActor;
			TsEndDistance = EndDistance;
			TsTurnSpeed = TurnSpeed;
			TsFixPeriod = FixPeriod;
			TsWalkOff = WalkOff;
			TsUseBounds = UseBounds;
			TsFixFacingWhenEnableRVO = FixFacingWhenEnableRVO;
			SelectedTargetLocation = Vector.Create();
			CacheVector = Vector.Create();
			CacheVector2 = Vector.Create();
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
		if (((object)this).GetType() == typeof(TsTaskMoveToActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Warn((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		ExecuteTimeStamp = Time.Instance.WorldTime;
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (!TsWalkOff)
		{
			((EntityComponent)charActorComp).Entity.GetComponent<BaseMoveComponent>()?.SetWalkOffLedgeRecord(walkOff: false);
		}
		long num = 0L;
		if (TsBlackboardKeyActor == "_currentPlayer")
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			int? num2;
			if (baseCharacter == null)
			{
				num2 = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				num2 = ((characterActorComponent != null) ? new int?(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id) : ((int?)null));
			}
			int? num3 = num2;
			num = num3.GetValueOrDefault();
		}
		else
		{
			num = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsBlackboardKeyActor).GetValueOrDefault();
		}
		Entity val2 = EntitySystem.Instance.Get((int)num);
		if (num == 0L || val2 == null || !((ObjectBase)val2).Valid)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BehaviorTree", ((UBTNode)this).TreeAsset);
			buffer[1] = ("TargetKey", TsBlackboardKeyActor);
			instance2.Warn((ELogModule)27, (ELogAuthor)6, "TsTaskMoveToEntity没有获取到目标EntityId", (ReadOnlySpan<(string, object)>)buffer);
			FoundPath = false;
			return;
		}
		SelectedTargetLocation.DeepCopy(AiControllerLibrary.GetLocationFromEntity(val2));
		if (TsUseBounds)
		{
			BaseActorComponent component = val2.GetComponent<BaseActorComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				AActor owner = component.Owner;
				if (owner != null && ((UnrealObject)owner).IsValid())
				{
					FVectorDouble val3 = default;
					FVector val4 = default;
					owner.D_GetActorBounds(true, ref val3, ref val4, true);
					float tsEndDistance = val4.Size();
					TsEndDistance = tsEndDistance;
				}
			}
		}
		else
		{
			TsEndDistance = EndDistance + charActorComp.ScaledRadius;
		}
		BaseMoveComponent? moveComp = charActorComp.MoveComp;
		Nullable val5;
		if (moveComp == null)
		{
			val5 = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			val5 = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		}
		Nullable val6 = val5;
		Nullable val7 = val6;
		TEnumAsByte<EMovementMode> val8 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		int num4;
		if (!val7.HasValue || !(val7.GetValueOrDefault() == val8))
		{
			val7 = val6;
			val8 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2);
			num4 = ((val7.HasValue && val7.GetValueOrDefault() == val8) ? 1 : 0);
		}
		else
		{
			num4 = 1;
		}
		bool flag = (byte)num4 != 0;
		CharacterAiComponent? charAiDesignComp = aiController.CharAiDesignComp;
		CharacterUnifiedStateComponent characterUnifiedStateComponent = ((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity.GetComponent<CharacterUnifiedStateComponent>() : null);
		if ((characterUnifiedStateComponent != null && ((EntityComponent)characterUnifiedStateComponent).Valid) & flag)
		{
			switch (TsMoveState)
			{
			case 1:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Walk);
				break;
			case 2:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Run);
				break;
			case 3:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Sprint);
				break;
			}
		}
		NextCheckTime = Time.Instance.WorldTime + (double)TsFixPeriod;
		Vector? cacheVector = CacheVector;
		FVectorDouble actorLocation = charActorComp.ActorLocation;
		cacheVector.DeepCopy(ref actorLocation);
		BaseUnifiedStateComponent component2 = ((EntityComponent)charActorComp).Entity.GetComponent<BaseUnifiedStateComponent>();
		if (component2 != null && component2.PositionState == ECharPositionState.Ground)
		{
			Vector? cacheVector2 = CacheVector;
			cacheVector2.Z -= (double)charActorComp.HalfHeight;
		}
		FindNewPath(ownerController, CacheVector.ToUeVector(false));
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
		if (((object)this).GetType() == typeof(TsTaskMoveToActor) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		if (!(ownerController is TsAiController tsAiController))
		{
			Finish(bSuccess: false);
			return;
		}
		if (Time.Instance.WorldTime > ExecuteTimeStamp + (double)MaxExecuteTime)
		{
			Finish(bSuccess: false);
			return;
		}
		AiController aiController = tsAiController.AiController;
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		Vector actorLocationProxy = charActorComp.ActorLocationProxy;
		if (Time.Instance.WorldTime > NextCheckTime)
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsBlackboardKeyActor);
			Entity val = EntitySystem.Instance.Get(entityIdByEntity.GetValueOrDefault());
			if (!entityIdByEntity.HasValue || val == null || !((ObjectBase)val).Valid)
			{
				Finish(bSuccess: false);
				return;
			}
			Vector locationFromEntity = AiControllerLibrary.GetLocationFromEntity(val);
			NextCheckTime = Time.Instance.WorldTime + (double)TsFixPeriod;
			if (Vector.Dist(locationFromEntity, SelectedTargetLocation) > 10.0)
			{
				SelectedTargetLocation.DeepCopy(locationFromEntity);
				CacheVector.DeepCopy(actorLocationProxy);
				BaseUnifiedStateComponent component = ((EntityComponent)charActorComp).Entity.GetComponent<BaseUnifiedStateComponent>();
				if (component != null && component.PositionState == ECharPositionState.Ground)
				{
					Vector? cacheVector = CacheVector;
					cacheVector.Z -= (double)charActorComp.HalfHeight;
				}
				FindNewPath(ownerController, CacheVector.ToUeVector(false));
			}
		}
		if (!FoundPath)
		{
			Finish(bSuccess: false);
			return;
		}
		CacheVector.DeepCopy(SelectedTargetLocation);
		CacheVector.Subtraction(actorLocationProxy, CacheVector2);
		double num = CacheVector2.Size();
		Vector val2 = SelectedTargetLocation;
		if (TsNavigationOn && NavigationPath != null && CurrentNavigationIndex < NavigationPath.Count)
		{
			CacheVector.DeepCopy(NavigationPath[CurrentNavigationIndex]);
			val2 = CacheVector;
		}
		CacheVector2.DeepCopy(val2);
		Vector cacheVector2 = CacheVector2;
		cacheVector2.Subtraction(actorLocationProxy, cacheVector2);
		cacheVector2.Z = 0.0;
		double num2 = cacheVector2.Size();
		if ((!TsNavigationOn || CurrentNavigationIndex == NavigationPath.Count - 1 || EndDistanceAllPoints) && num < (double)TsEndDistance)
		{
			Finish(bSuccess: true);
			return;
		}
		if (num2 < (double)(10f + charActorComp.ScaledRadius))
		{
			CurrentNavigationIndex++;
		}
		if (TsFixFacingWhenEnableRVO)
		{
			BaseMoveComponent? moveComp = charActorComp.MoveComp;
			if (moveComp != null)
			{
				UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
				if (((characterMovement != null) ? new bool?(characterMovement.bUseRVOAvoidance) : ((bool?)null)) == true)
				{
					((EntityComponent)charActorComp).Entity.GetComponent<UeMovementTickManageComponent>()?.EnableFixFacingForVelocityOneFrame(enable: true, TsTurnSpeed);
					goto IL_02e8;
				}
			}
		}
		AiControllerLibrary.TurnToTarget(charActorComp, val2, TsTurnSpeed);
		goto IL_02e8;
		IL_02e8:
		cacheVector2.DivisionEqual(num2);
		charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(cacheVector2), clearGravityDirect: true);
		CharacterAiComponent? charAiDesignComp = aiController.CharAiDesignComp;
		CharacterUnifiedStateComponent characterUnifiedStateComponent = ((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity.GetComponent<CharacterUnifiedStateComponent>() : null);
		BaseMoveComponent? moveComp2 = charActorComp.MoveComp;
		Nullable val3;
		if (moveComp2 == null)
		{
			val3 = null;
		}
		else
		{
			UCharacterMovementComponent? characterMovement2 = moveComp2.CharacterMovement;
			val3 = ((characterMovement2 != null) ? new Nullable(characterMovement2.MovementMode) : ((Nullable)null));
		}
		Nullable val4 = val3;
		Nullable val5 = val4;
		TEnumAsByte<EMovementMode> val6 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		int num3;
		if (!val5.HasValue || !(val5.GetValueOrDefault() == val6))
		{
			val5 = val4;
			val6 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2);
			num3 = ((val5.HasValue && val5.GetValueOrDefault() == val6) ? 1 : 0);
		}
		else
		{
			num3 = 1;
		}
		bool flag = (byte)num3 != 0;
		if ((characterUnifiedStateComponent != null && ((EntityComponent)characterUnifiedStateComponent).Valid) & flag)
		{
			switch (TsMoveState)
			{
			case 1:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Walk);
				break;
			case 2:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Run);
				break;
			case 3:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Sprint);
				break;
			}
		}
	}

	private void FindNewPath(AAIController tsAiController, FVectorDouble selfLocation)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (TsNavigationOn)
		{
			if (NavigationPath == null)
			{
				NavigationPath = new List<Vector>();
			}
			FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)tsAiController, selfLocation, SelectedTargetLocation.ToUeVector(false), NavigationPath);
			CurrentNavigationIndex = 1;
		}
		else
		{
			FoundPath = true;
		}
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			AiControllerLibrary.ClearInput(tsAiController);
			if (!TsWalkOff)
			{
				((EntityComponent)tsAiController.AiController.CharActorComp).Entity.GetComponent<BaseMoveComponent>()?.SetWalkOffLedgeRecord(walkOff: true);
			}
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskMoveToActor.TsTaskMoveToActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskMoveToActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskMoveToActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskMoveToActor(nint NativeObjectPtr)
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
