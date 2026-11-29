using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowPlayerHardMode.TsTaskFollowPlayerHardMode_C")]
public class TsTaskFollowPlayerHardMode : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float UPDATE_ROTATE_OFFSET_INTERVAL = 200f;

	private float TsMoveSpeed;

	private float TsRotateSpeed;

	private Vector TsLocationOffset = Vector.Create();

	private float TsForceMoveDistance;

	private bool TsLookAtTarget;

	private float TsDetectTargetDistance;

	private BaseMoveComponent? MoveComp;

	private UTraceCapsuleElement? TraceElement;

	private UTraceLineElement? LineElement;

	private Rotator RotateOffset = Rotator.Create();

	private float UpdateRotateOffsetTime;

	private Rotator TempRotator = Rotator.Create();

	private Vector TempTargetLocation = Vector.Create();

	private Vector TempTargetForward = Vector.Create();

	private Vector TempMoveVector = Vector.Create();

	private Vector TempVector = Vector.Create();

	private bool IsInitTsVariables;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowPlayerHardMode.TsTaskFollowPlayerHardMode_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveSpeed;

	private static int __PropertyOffset_RotateSpeed;

	private static int __PropertyOffset_LocationOffset;

	private static int __PropertyOffset_ForceMoveDistance;

	private static int __PropertyOffset_LookAtTarget;

	private static int __PropertyOffset_DetectTargetDistance;

	private static int __PropertyOffset_DetectTargetTypes;

	private TArray<TEnumAsByte<EObjectTypeQuery>>? _DetectTargetTypes;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MoveSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float RotateSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector LocationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ForceMoveDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceMoveDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceMoveDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool LookAtTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtTarget) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DetectTargetDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectTargetDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DetectTargetDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<TEnumAsByte<EObjectTypeQuery>> DetectTargetTypes
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _DetectTargetTypes ?? (_DetectTargetTypes = new TArray<TEnumAsByte<EObjectTypeQuery>>(((UnrealObject)this).NativePtr + __PropertyOffset_DetectTargetTypes, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EObjectTypeQuery>>(DetectTargetTypes, value);
		}
	}

	private void InitTsVariables()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMoveSpeed = MoveSpeed;
			TsRotateSpeed = RotateSpeed;
			TsForceMoveDistance = ForceMoveDistance;
			TsLookAtTarget = LookAtTarget;
			TsDetectTargetDistance = DetectTargetDistance;
			RotateOffset = Rotator.Create();
			TempRotator = Rotator.Create();
			TsLocationOffset = Vector.Create();
			TempTargetLocation = Vector.Create();
			TempTargetForward = Vector.Create();
			TempMoveVector = Vector.Create();
			TempVector = Vector.Create();
			_ = LocationOffset;
			Vector tsLocationOffset = TsLocationOffset;
			FVector locationOffset = LocationOffset;
			tsLocationOffset.FromUeVector(ref locationOffset);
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
		if (((object)this).GetType() == typeof(TsTaskFollowPlayerHardMode) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)49, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		InitTsVariables();
		Entity entity = ((EntityComponent)charActorComp).Entity;
		MoveComp = ((entity != null) ? entity.GetComponent<BaseMoveComponent>() : null);
		aiController.CharActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)5,
			Context = "[TsTaskFollowPlayerHardMode.ReceiveExecuteAI]"
		});
		UpdateRotateOffsetTime = 0f;
		RotateOffset.Reset();
		if (TraceElement == null)
		{
			TraceElement = new UTraceCapsuleElement();
			((UTraceBaseElement)TraceElement).bIsSingle = true;
			((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)charActorComp.Owner;
			TraceElement.HalfHeight = charActorComp.DefaultHalfHeight;
			TraceElement.Radius = charActorComp.DefaultRadius;
			((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
			((UTraceBaseElement)TraceElement).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStaticIgnoreBullet);
		}
		if (TsLookAtTarget && LineElement == null && DetectTargetTypes != null && DetectTargetTypes.Num() > 0)
		{
			LineElement = new UTraceLineElement();
			((UTraceBaseElement)LineElement).bIsSingle = true;
			((UTraceBaseElement)LineElement).bIgnoreSelf = true;
			((UTraceBaseElement)LineElement).WorldContextObject = (UObject)(object)charActorComp.Owner;
			for (int i = 0; i < DetectTargetTypes.Num(); i++)
			{
				((UTraceBaseElement)LineElement).AddObjectTypeQuery(TEnumAsByte<EObjectTypeQuery>.op_Implicit(DetectTargetTypes.Get(i)));
			}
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
		if (((object)this).GetType() == typeof(TsTaskFollowPlayerHardMode) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)49, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (MoveComp != null && MoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
		{
			charActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[TsTaskFollowPlayerHardMode.ReceiveTickAI]"
			});
		}
		float num = deltaSeconds * ((AActor)charActorComp.Actor).CustomTimeDilation;
		Vector actorLocationProxy = characterActorComponent.ActorLocationProxy;
		Vector actorLocationProxy2 = charActorComp.ActorLocationProxy;
		Vector actorUpProxy = characterActorComponent.ActorUpProxy;
		Rotator tempRotator = TempRotator;
		FRotator cameraRotation = Global.CharacterCameraManager.GetCameraRotation();
		tempRotator.FromUeRotator(ref cameraRotation);
		if (TsLookAtTarget)
		{
			UpdateRotateOffset(num, actorLocationProxy2);
		}
		TempRotator.AdditionEqual((IRotator)(object)RotateOffset);
		MoveComp?.SmoothCharacterRotation((IRotator)(object)TempRotator.ToUeRotator(), TsRotateSpeed, num, clearMeshRotationBuffer: false, "FollowPlayerHardMode");
		TempTargetLocation.DeepCopy(actorLocationProxy);
		Vector tempTargetForward = TempTargetForward;
		FVector actorForwardVector = ((AActor)Global.CharacterCameraManager).GetActorForwardVector();
		tempTargetForward.FromUeVector(ref actorForwardVector);
		Vector.VectorPlaneProject(TempTargetForward, actorUpProxy, TempVector);
		TempTargetForward.DeepCopy(TempVector);
		TempTargetForward.Normalize(9.99999993922529E-09);
		TempTargetForward.Multiply(TsLocationOffset.X, TempVector);
		TempTargetLocation.AdditionEqual(TempVector);
		TempTargetForward.RotateAngleAxis(90.0, actorUpProxy, TempTargetForward);
		TempTargetForward.Multiply(TsLocationOffset.Y, TempVector);
		TempTargetLocation.AdditionEqual(TempVector);
		actorUpProxy.Multiply(TsLocationOffset.Z, TempVector);
		TempTargetLocation.AdditionEqual(TempVector);
		actorLocationProxy2.Subtraction(actorLocationProxy, TempVector);
		if (TempVector.SizeSquared() > (double)(TsForceMoveDistance * TsForceMoveDistance))
		{
			if (CheckObstacle(actorLocationProxy, TempTargetLocation))
			{
				charActorComp.SetActorLocation(actorLocationProxy.ToUeVector(false), "FollowPlayerHardMode", sweep: false);
			}
			else
			{
				charActorComp.SetActorLocation(TempTargetLocation.ToUeVector(false), "FollowPlayerHardMode", sweep: false);
			}
			return;
		}
		TempTargetLocation.Subtraction(actorLocationProxy2, TempMoveVector);
		double num2 = TempMoveVector.SizeSquared();
		float num3 = TsMoveSpeed * num;
		if (num2 > (double)(num3 * num3))
		{
			TempMoveVector.Normalize(9.99999993922529E-09);
			TempMoveVector.MultiplyEqual((double)num3);
		}
		MoveComp?.MoveCharacter(TempMoveVector, 1f, "FollowPlayerHardMode");
	}

	private bool CheckObstacle(Vector startLocation, Vector endLocation)
	{
		if (TraceElement == null)
		{
			return false;
		}
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)startLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)TraceElement, (IVector)(object)endLocation);
		if (TraceElementCommon.Instance.CapsuleTrace(TraceElement, "FollowPlayerHardMode"))
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)TraceElement).HitResult;
			if (hitResult == null)
			{
				return false;
			}
			return hitResult.bBlockingHit;
		}
		return false;
	}

	private void UpdateRotateOffset(float deltaSeconds, Vector selfLocation)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (LineElement == null)
		{
			return;
		}
		UpdateRotateOffsetTime += deltaSeconds * 1000f;
		if (!(UpdateRotateOffsetTime < 200f))
		{
			UpdateRotateOffsetTime = 0f;
			Vector tempVector = TempVector;
			FVectorDouble val = Global.CharacterCameraManager.D_GetCameraLocation();
			tempVector.FromUeVector(ref val);
			Vector tempMoveVector = TempMoveVector;
			FVector actorForwardVector = ((AActor)Global.CharacterCameraManager).GetActorForwardVector();
			tempMoveVector.FromUeVector(ref actorForwardVector);
			TempMoveVector.MultiplyEqual((double)TsDetectTargetDistance);
			TempMoveVector.AdditionEqual(TempVector);
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineElement, (IVector)(object)TempVector);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineElement, (IVector)(object)TempMoveVector);
			bool flag = TraceElementCommon.Instance.LineTrace(LineElement, "FollowPlayerHardMode DetectTarget");
			UKuroHitResult hitResult = ((UTraceBaseElement)LineElement).HitResult;
			if (flag && hitResult != null && hitResult.bBlockingHit)
			{
				TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)TempVector);
				Rotator rotateOffset = RotateOffset;
				val = selfLocation.ToUeVector(false);
				FVectorDouble val2 = TempVector.ToUeVector(false);
				FRotator val3 = UKismetMathLibrary.D_FindLookAtRotation(ref val, ref val2);
				rotateOffset.FromUeRotator(ref val3);
			}
			else
			{
				Rotator rotateOffset2 = RotateOffset;
				val = selfLocation.ToUeVector(false);
				FVectorDouble val2 = TempMoveVector.ToUeVector(false);
				FRotator val3 = UKismetMathLibrary.D_FindLookAtRotation(ref val, ref val2);
				rotateOffset2.FromUeRotator(ref val3);
			}
			RotateOffset.SubtractionEqual((IRotator)(object)TempRotator);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowPlayerHardMode.TsTaskFollowPlayerHardMode_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFollowPlayerHardMode()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFollowPlayerHardMode(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFollowPlayerHardMode(nint NativeObjectPtr)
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
