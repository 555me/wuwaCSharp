using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowPlayerSoftMode.TsTaskFollowPlayerSoftMode_C")]
public class TsTaskFollowPlayerSoftMode : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float START_MOVE_HEIGHT_LIMIT = 10f;

	private EFollowTargetType TsFollowTargetType;

	private string TsMoveEntityIdBlackboardKey = "";

	private bool TsKeepDistanceMin = true;

	private float TsDistanceMin;

	private float TsMinSquared;

	private float TsDistanceMaxSpeed;

	private float TsDistanceSweepMove;

	private float TsSweepMoveSquared;

	private float TsDistanceForceMove;

	private float TsMaxMoveSpeed;

	private Vector TsOffset = Vector.Create();

	private float TsRotateSpeed;

	private EFollowRotateType TsRotateType;

	private string TsRotateEntityIdBlackboardKey = "";

	private float TsCameraDistance;

	private List<ECommonAxis> TsNotSyncAxisList = new List<ECommonAxis>();

	private bool IsInitTsVariables;

	private BaseMoveComponent? MoveComp;

	private UTraceCapsuleElement? TraceElement;

	private Vector TempCameraForward = Vector.Create();

	private Vector TempTarget = Vector.Create();

	private Vector TempDirect = Vector.Create();

	private Vector TempVector = Vector.Create();

	private Vector TempDirection = Vector.Create();

	private Rotator TempRotator = Rotator.Create();

	private Quat TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private Rotator TempInvertRotator1 = Rotator.Create();

	private Rotator TempInvertRotator2 = Rotator.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowPlayerSoftMode.TsTaskFollowPlayerSoftMode_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveInfo;

	private SFollowMoveInfo? _MoveInfo;

	private static int __PropertyOffset_RotateInfo;

	private SFollowRotateInfo? _RotateInfo;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SFollowMoveInfo MoveInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MoveInfo ?? (_MoveInfo = new SFollowMoveInfo(((UnrealObject)this).NativePtr + __PropertyOffset_MoveInfo, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFollowMoveInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_MoveInfo, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SFollowRotateInfo RotateInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RotateInfo ?? (_RotateInfo = new SFollowRotateInfo(((UnrealObject)this).NativePtr + __PropertyOffset_RotateInfo, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SFollowRotateInfo.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_RotateInfo, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	private void InitTsVariables()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitTsVariables && !GlobalData.IsPlayInEditor)
		{
			return;
		}
		IsInitTsVariables = true;
		TsOffset = Vector.Create();
		TempCameraForward = Vector.Create();
		TempTarget = Vector.Create();
		TempDirect = Vector.Create();
		TempVector = Vector.Create();
		TempDirection = Vector.Create();
		TempRotator = Rotator.Create();
		TempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		TempInvertRotator1 = Rotator.Create();
		TempInvertRotator2 = Rotator.Create();
		if ((UnrealScriptStructProxy)(object)MoveInfo != (UnrealScriptStructProxy)null)
		{
			TsFollowTargetType = TEnumAsByte<EFollowTargetType>.op_Implicit(MoveInfo.FollowTargetType);
			TsMoveEntityIdBlackboardKey = MoveInfo.EntityIdBlackboardKey;
			TsKeepDistanceMin = MoveInfo.KeepDistanceMin;
			TsDistanceMin = MoveInfo.DistanceMin;
			TsDistanceMaxSpeed = MoveInfo.DistanceMaxSpeed;
			TsDistanceSweepMove = MoveInfo.DistanceMax;
			TsDistanceForceMove = MoveInfo.DistanceForceMove;
			TsMaxMoveSpeed = MoveInfo.MaxMoveSpeed;
			Vector tsOffset = TsOffset;
			FVector offset = MoveInfo.Offset;
			tsOffset.FromUeVector(ref offset);
			if (TsDistanceMaxSpeed <= TsDistanceMin)
			{
				TsDistanceMaxSpeed = TsDistanceSweepMove;
			}
		}
		else
		{
			TsFollowTargetType = EFollowTargetType.玩家当前控制角色;
			TsMoveEntityIdBlackboardKey = "";
			TsKeepDistanceMin = true;
			TsDistanceMin = 100f;
			TsDistanceMaxSpeed = 200f;
			TsDistanceSweepMove = 200f;
			TsDistanceForceMove = 300f;
			TsMaxMoveSpeed = 200f;
			TsOffset.Set(0.0, 0.0, 0.0);
		}
		TsMinSquared = TsDistanceMin * TsDistanceMin;
		TsSweepMoveSquared = TsDistanceSweepMove * TsDistanceSweepMove;
		if ((UnrealScriptStructProxy)(object)RotateInfo != (UnrealScriptStructProxy)null)
		{
			TsRotateSpeed = RotateInfo.RotateSpeed;
			TsRotateType = TEnumAsByte<EFollowRotateType>.op_Implicit(RotateInfo.RotateType);
			TsCameraDistance = RotateInfo.CameraDistance;
			TsRotateEntityIdBlackboardKey = RotateInfo.EntityIdBlackboardKey;
			TArray<TEnumAsByte<ECommonAxis>> notSyncAxisList = RotateInfo.NotSyncAxisList;
			TsNotSyncAxisList = new List<ECommonAxis>();
			for (int i = 0; i < notSyncAxisList.Num(); i++)
			{
				TsNotSyncAxisList.Add(TEnumAsByte<ECommonAxis>.op_Implicit(notSyncAxisList.Get(i)));
			}
		}
		else
		{
			TsRotateSpeed = 2000f;
			TsRotateType = EFollowRotateType.朝向镜头前一定距离;
			TsCameraDistance = 1500f;
			TsRotateEntityIdBlackboardKey = "";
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
		if (((object)this).GetType() == typeof(TsTaskFollowPlayerSoftMode) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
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
		CharacterActorComponent? charActorComp2 = aiController.CharActorComp;
		object moveComp;
		if (charActorComp2 == null)
		{
			moveComp = null;
		}
		else
		{
			Entity entity = ((EntityComponent)charActorComp2).Entity;
			moveComp = ((entity != null) ? entity.GetComponent<BaseMoveComponent>() : null);
		}
		MoveComp = (BaseMoveComponent?)moveComp;
		aiController.CharActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)5,
			Context = "[TsTaskFollowPlayerSoftMode.ReceiveExecuteAI]"
		});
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
		if (((object)this).GetType() == typeof(TsTaskFollowPlayerSoftMode) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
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
		if (MoveComp != null && MoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
		{
			charActorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)5,
				Context = "[TsTaskFollowPlayerSoftMode.ReceiveTickAI]"
			});
		}
		BaseActorComponent baseActorComponent = null;
		switch (TsFollowTargetType)
		{
		case EFollowTargetType.玩家当前控制角色:
			baseActorComponent = Global.BaseCharacter?.CharacterActorComponent;
			break;
		case EFollowTargetType.伴生物召唤者:
		{
			long? num = ((EntityComponent)charActorComp).Entity.GetComponent<CreatureDataComponent>()?.GetSummonerId();
			if (num.HasValue)
			{
				EntityHandle? entity = CreatureModel.Instance.GetEntity(num.Value);
				object obj2;
				if (entity == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity2 = entity.Entity;
					obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
				}
				baseActorComponent = (BaseActorComponent)obj2;
			}
			break;
		}
		case EFollowTargetType.指定实体:
			if (TsMoveEntityIdBlackboardKey != "")
			{
				int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)charActorComp).Entity).Id, TsRotateEntityIdBlackboardKey);
				if (entityIdByEntity.HasValue)
				{
					Entity val2 = EntitySystem.Instance.Get(entityIdByEntity.Value);
					baseActorComponent = ((val2 != null) ? val2.GetComponent<BaseActorComponent>() : null);
				}
			}
			break;
		case EFollowTargetType.玩家当前载具:
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj;
			if (baseCharacter == null)
			{
				obj = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				obj = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.CheckGetComponent<CharacterDriveVehicleComponent>() : null);
			}
			CharacterDriveVehicleComponent characterDriveVehicleComponent = (CharacterDriveVehicleComponent)obj;
			if (characterDriveVehicleComponent != null)
			{
				Entity? vehicleEntity = characterDriveVehicleComponent.VehicleEntity;
				if (vehicleEntity != null && ((ObjectBase)vehicleEntity).Valid)
				{
					Entity? vehicleEntity2 = characterDriveVehicleComponent.VehicleEntity;
					baseActorComponent = ((vehicleEntity2 != null) ? vehicleEntity2.GetComponent<BaseActorComponent>() : null);
				}
			}
			break;
		}
		}
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		float num2 = deltaSeconds * ((AActor)charActorComp.Actor).CustomTimeDilation;
		UpdateRotate(charActorComp, num2);
		Vector actorLocationProxy = baseActorComponent.ActorLocationProxy;
		Vector actorLocationProxy2 = charActorComp.ActorLocationProxy;
		TempTarget.DeepCopy(actorLocationProxy);
		FTransformDouble actorTransform = baseActorComponent.ActorTransform;
		FVectorDouble val3 = TsOffset.ToUeVector(false);
		FVectorDouble val4 = actorTransform.TransformVector(ref val3);
		TempVector.FromUeVector(ref val4);
		TempTarget.AdditionEqual(TempVector);
		TempTarget.Subtraction(actorLocationProxy2, TempVector);
		double num3 = TempVector.SizeSquared();
		if (!TsKeepDistanceMin && num3 < (double)TsMinSquared)
		{
			double num4 = TempTarget.Z - actorLocationProxy2.Z;
			if (Math.Abs(num4) >= 10.0)
			{
				TempVector.Set(0.0, 0.0, num4);
				LerpMove(TempVector, num2);
			}
			return;
		}
		actorLocationProxy2.Subtraction(TempTarget, TempVector);
		Vector.VectorPlaneProject(TempVector, baseActorComponent.ActorUpProxy, TempDirection);
		TempDirection.Normalize(9.99999993922529E-09);
		TempDirection.MultiplyEqual((double)TsDistanceMin);
		TempTarget.AdditionEqual(TempDirection);
		if (num3 < (double)TsSweepMoveSquared)
		{
			TempTarget.Subtraction(actorLocationProxy2, TempVector);
			LerpMove(TempVector, num2);
			return;
		}
		if (num3 < (double)(TsDistanceForceMove * TsDistanceForceMove))
		{
			charActorComp.SetActorLocation(TempTarget.ToUeVector(false), "FollowPlayerSoftMode");
			return;
		}
		if (!CheckObstacle(TempTarget, TempTarget))
		{
			charActorComp.SetActorLocation(TempTarget.ToUeVector(false), "FollowPlayerSoftMode", sweep: false);
			return;
		}
		float num5 = charActorComp.DefaultRadius * 2f;
		TempTarget.Subtraction(actorLocationProxy2, TempVector);
		double num6 = TempVector.Size();
		num6 -= (double)num5;
		if (!(num6 <= 0.0))
		{
			TempVector.Normalize(9.99999993922529E-09);
			TempVector.MultiplyEqual(num6);
			actorLocationProxy2.Addition(TempVector, TempTarget);
			if (!CheckObstacle(TempTarget, TempTarget))
			{
				charActorComp.SetActorLocation(TempTarget.ToUeVector(false), "FollowPlayerSoftMode", sweep: false);
			}
		}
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

	private void LerpMove(Vector moveVector, float scaledDeltaSeconds)
	{
		float num = TsDistanceMaxSpeed - TsDistanceMin;
		if (!(num < 0f))
		{
			double num2 = moveVector.Size();
			double num3 = num2 / (double)num;
			double num4 = MathUtils.Instance.Lerp(0.0, (double)TsMaxMoveSpeed, num3) * (double)scaledDeltaSeconds;
			if (num4 < num2)
			{
				moveVector.Normalize(9.99999993922529E-09);
				moveVector.MultiplyEqual(num4);
			}
			MoveComp?.MoveCharacter(moveVector, 1f, "FollowPlayerSoftMode");
		}
	}

	private void UpdateRotate(CharacterActorComponent selfActorComp, float deltaSeconds)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp == null)
		{
			return;
		}
		Entity entity = ((EntityComponent)selfActorComp).Entity;
		Entity val = null;
		switch (TsRotateType)
		{
		case EFollowRotateType.朝向指定实体:
		case EFollowRotateType.同步指定实体:
			if (TsRotateEntityIdBlackboardKey != "")
			{
				int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)entity).Id, TsRotateEntityIdBlackboardKey);
				if (entityIdByEntity.HasValue)
				{
					val = EntitySystem.Instance.Get(entityIdByEntity.Value);
				}
			}
			break;
		case EFollowRotateType.朝向自身技能目标:
			val = (Entity)(object)entity.GetComponent<CharacterSkillComponent>()?.SkillTarget?.Entity;
			break;
		}
		BaseActorComponent baseActorComponent = null;
		if (val != null && ((ObjectBase)val).Valid)
		{
			baseActorComponent = val.GetComponent<BaseActorComponent>();
		}
		if (baseActorComponent != null && TsRotateType == EFollowRotateType.同步指定实体)
		{
			TempRotator.DeepCopy(baseActorComponent.ActorRotationProxy);
		}
		else
		{
			if (baseActorComponent != null)
			{
				TempTarget.DeepCopy(baseActorComponent.ActorLocationProxy);
			}
			else
			{
				Vector tempTarget = TempTarget;
				FVectorDouble val2 = Global.CharacterCameraManager.D_GetCameraLocation();
				tempTarget.FromUeVector(ref val2);
				Vector tempCameraForward = TempCameraForward;
				FVector actorForwardVector = ((AActor)Global.CharacterCameraManager).GetActorForwardVector();
				tempCameraForward.FromUeVector(ref actorForwardVector);
				TempTarget.AdditionEqual(TempCameraForward.MultiplyEqual((double)TsCameraDistance));
			}
			TempDirect.DeepCopy(TempTarget);
			TempDirect.Subtraction(selfActorComp.ActorLocationProxy, TempDirect);
			MathUtils.Instance.LookRotationForwardFirst(TempDirect, MoveComp.GravityUp, (object)TempRotator);
		}
		if (TsNotSyncAxisList.Count <= 0)
		{
			MoveComp.SmoothCharacterRotation((IRotator)(object)TempRotator, TsRotateSpeed, deltaSeconds, clearMeshRotationBuffer: false, "FollowPlayerSoftMode");
			return;
		}
		bool isStandardGravity = MoveComp.IsStandardGravity;
		if (isStandardGravity)
		{
			TempInvertRotator1.DeepCopy(TempRotator);
			TempInvertRotator2.DeepCopy(selfActorComp.ActorRotationProxy);
		}
		else
		{
			Quat.FindBetween(Vector.UpVectorProxy, MoveComp.GravityUp, TempQuat);
			GravityUtils.Instance.GetRotatorInNormal(TempRotator, TempQuat, TempInvertRotator1);
			GravityUtils.Instance.GetRotatorInNormal(selfActorComp.ActorRotationProxy, TempQuat, TempInvertRotator2);
		}
		foreach (ECommonAxis tsNotSyncAxis in TsNotSyncAxisList)
		{
			switch (tsNotSyncAxis)
			{
			case ECommonAxis.X:
				TempInvertRotator1.Roll = TempInvertRotator2.Roll;
				break;
			case ECommonAxis.Y:
				TempInvertRotator1.Pitch = TempInvertRotator2.Pitch;
				break;
			case ECommonAxis.Z:
				TempInvertRotator1.Yaw = TempInvertRotator2.Yaw;
				break;
			}
		}
		if (isStandardGravity)
		{
			TempRotator.DeepCopy(TempInvertRotator1);
		}
		else
		{
			TempQuat.Inverse(TempQuat);
			GravityUtils.Instance.GetRotatorInGravity(TempInvertRotator1, TempQuat, TempRotator);
		}
		MoveComp.SmoothCharacterRotation((IRotator)(object)TempRotator, TsRotateSpeed, deltaSeconds, clearMeshRotationBuffer: false, "FollowPlayerSoftMode");
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFollowPlayerSoftMode.TsTaskFollowPlayerSoftMode_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFollowPlayerSoftMode()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFollowPlayerSoftMode(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFollowPlayerSoftMode(nint NativeObjectPtr)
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
