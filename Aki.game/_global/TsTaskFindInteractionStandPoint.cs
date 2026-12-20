using System;
using CSharpScript.Game;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindInteractionStandPoint.TsTaskFindInteractionStandPoint_C")]
public class TsTaskFindInteractionStandPoint : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const double HALF_SQRT3 = 0.8660254;

	private const double DEGENERATE_SIDE = 1.0;

	private const string PROFILE_KEY = "TsTaskFindInteractionStandPoint";

	private bool IsInitTsVariables;

	private bool TsCheckObstacle;

	private float TsMaxHeightDiff;

	private float TsObstacleHeight;

	private float TsFloorDetectRange;

	private bool TsCheckHeightDiff;

	private float TsCapsuleRadiusScaleRate;

	private bool TsDebugDraw;

	private bool TsCanStandFarther;

	private string TsStandPointKey = "";

	private string TsInteractionEntityKey = "";

	private readonly Vector PlayerPos = Vector.Create();

	private readonly Vector NpcPos = Vector.Create();

	private readonly Vector BaseVec = Vector.Create();

	private readonly Vector MidPoint = Vector.Create();

	private readonly Vector Perp = Vector.Create();

	private readonly Vector ScaledPerp = Vector.Create();

	private readonly Vector Candidate = Vector.Create();

	private readonly Vector TargetPos = Vector.Create();

	private readonly Vector TmpStart = Vector.Create();

	private readonly Vector TmpEnd = Vector.Create();

	private double height;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindInteractionStandPoint.TsTaskFindInteractionStandPoint_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_CheckObstacle;

	private static int __PropertyOffset_MaxHeightDiff;

	private static int __PropertyOffset_ObstacleHeight;

	private static int __PropertyOffset_FloorDetectRange;

	private static int __PropertyOffset_CheckHeightDiff;

	private static int __PropertyOffset_CapsuleRadiusScaleRate;

	private static int __PropertyOffset_StandPointKey;

	private static int __PropertyOffset_InteractionEntityKey;

	private static int __PropertyOffset_DebugDraw;

	private static int __PropertyOffset_CanStandFarther;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CheckObstacle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckObstacle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxHeightDiff
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxHeightDiff);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxHeightDiff) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ObstacleHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ObstacleHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ObstacleHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float FloorDetectRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloorDetectRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloorDetectRange) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CheckHeightDiff
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckHeightDiff);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckHeightDiff) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CapsuleRadiusScaleRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleRadiusScaleRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleRadiusScaleRate) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string StandPointKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandPointKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StandPointKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string InteractionEntityKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionEntityKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionEntityKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugDraw) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CanStandFarther
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanStandFarther);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CanStandFarther) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsCheckObstacle = CheckObstacle;
			TsMaxHeightDiff = MaxHeightDiff;
			TsObstacleHeight = ObstacleHeight;
			TsFloorDetectRange = FloorDetectRange;
			TsCheckHeightDiff = CheckHeightDiff;
			TsCapsuleRadiusScaleRate = CapsuleRadiusScaleRate;
			TsDebugDraw = DebugDraw;
			TsStandPointKey = StandPointKey;
			TsInteractionEntityKey = InteractionEntityKey;
			TsCanStandFarther = CanStandFarther;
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
		if (((object)this).GetType() == typeof(TsTaskFindInteractionStandPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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

	protected void ReceiveExecuteAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		int id = ((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id;
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.FloorLocation;
		if (val == null)
		{
			Finish(bSuccess: false);
			return;
		}
		PlayerPos.DeepCopy(val);
		if (!ResolveNpcAndWriteBlackboard(id))
		{
			Finish(bSuccess: false);
			return;
		}
		ComputeStandPoint(charActorComp);
		if (TsCheckObstacle && !PickStandPointWithObstacle(charActorComp))
		{
			Finish(bSuccess: false);
			return;
		}
		if (!TsCheckObstacle)
		{
			GravityUtils.Instance.AddZnInGravityForActor(charActorComp, TargetPos, charActorComp.ScaledHalfHeight);
		}
		if (TsDebugDraw)
		{
			DrawDebugPoints(charActorComp);
		}
		if (TsStandPointKey != "")
		{
			BlackboardController.Instance.SetVectorValueByEntity(id, TsStandPointKey, (float)TargetPos.X, (float)TargetPos.Y, (float)TargetPos.Z);
		}
		Finish(bSuccess: true);
	}

	private void DrawDebugPoints(CharacterActorComponent character)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		UWorld? world = GlobalData.World;
		float num = 30f;
		int num2 = 12;
		float num3 = 12f;
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, PlayerPos.ToUeVector(false), num, num2, (Nullable)ColorUtils.LinearYellow, num3, 0f);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, NpcPos.ToUeVector(false), num, num2, (Nullable)ColorUtils.LinearYellow, num3, 0f);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, Candidate.ToUeVector(false), num, num2, (Nullable)ColorUtils.LinearGreen, num3, 0f);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)world, TargetPos.ToUeVector(false), num * 1.2f, num2, (Nullable)ColorUtils.LinearWhite, num3, 0f);
	}

	private bool ResolveNpcAndWriteBlackboard(int ownerEntityId)
	{
		int? currentInteractEntityId = InteractionModel.Instance.CurrentInteractEntityId;
		Entity val = (currentInteractEntityId.HasValue ? EntitySystem.Instance.Get(currentInteractEntityId.Value) : null);
		if (val != null && ((ObjectBase)val).Valid)
		{
			CharacterActorComponent component = val.GetComponent<CharacterActorComponent>();
			if (component != null)
			{
				NpcPos.DeepCopy(component.FloorLocation);
			}
			else
			{
				NpcPos.DeepCopy(AiControllerLibrary.GetLocationFromEntity(val));
			}
			if (TsInteractionEntityKey != "")
			{
				BlackboardController.Instance.SetEntityIdByEntity(ownerEntityId, TsInteractionEntityKey, currentInteractEntityId.Value);
			}
			return true;
		}
		Vector interactPoint = FlowController.Instance.GetInteractPoint();
		if (interactPoint == null)
		{
			return false;
		}
		NpcPos.DeepCopy(interactPoint);
		if (TsInteractionEntityKey != "")
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			int? num;
			if (baseCharacter == null)
			{
				num = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				num = ((characterActorComponent == null) ? ((int?)null) : ((ObjectBase)(((EntityComponent)characterActorComponent).Entity?)).Id);
			}
			int? num2 = num;
			if (num2.HasValue)
			{
				BlackboardController.Instance.SetEntityIdByEntity(ownerEntityId, TsInteractionEntityKey, num2.Value);
			}
		}
		return true;
	}

	private void ComputeStandPoint(CharacterActorComponent character)
	{
		NpcPos.Subtraction(PlayerPos, BaseVec);
		BaseVec.Z = 0.0;
		double num = BaseVec.Size2D();
		if (num < 1.0)
		{
			MidPoint.DeepCopy(PlayerPos);
			Perp.Set(BaseVec.Y, 0.0 - BaseVec.X, 0.0);
			if (!Perp.Normalize(9.99999993922529E-09))
			{
				Perp.Set(1.0, 0.0, 0.0);
			}
			height = character.ScaledRadius;
			Perp.Multiply(height, ScaledPerp);
			MidPoint.Addition(ScaledPerp, Candidate);
			Candidate.Z = PlayerPos.Z;
			TargetPos.DeepCopy(Candidate);
		}
		else
		{
			PlayerPos.Addition(NpcPos, MidPoint);
			MidPoint.DivisionEqual(2.0);
			Perp.Set(BaseVec.Y, 0.0 - BaseVec.X, 0.0);
			Perp.Normalize(9.99999993922529E-09);
			height = 0.8660254 * num;
			Perp.Multiply(height, ScaledPerp);
			MidPoint.Addition(ScaledPerp, Candidate);
			Candidate.Z = PlayerPos.Z;
			TargetPos.DeepCopy(Candidate);
		}
	}

	private void OffsetPoint(CharacterActorComponent character, int counter, Vector candidate)
	{
		bool flag = counter % 2 == 0;
		int num = counter / 2;
		double num2 = (double)character.ScaledRadius * 0.25 * (double)num + height;
		Perp.Multiply(num2, ScaledPerp);
		if (flag)
		{
			MidPoint.Addition(ScaledPerp, candidate);
		}
		else
		{
			MidPoint.Subtraction(ScaledPerp, candidate);
		}
		candidate.Z = PlayerPos.Z;
	}

	private bool PickStandPointWithObstacle(CharacterActorComponent character)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement traceTypeElement = TraceElementModel.Instance.GetTraceTypeElement<UTraceSphereElement>(KuroTraceTypeQuery.IkGround, (UObject)(object)character.Actor, true, true);
		AiLibrary.SetupStandPointTraceElement(traceTypeElement, character, character.ScaledRadius * TsCapsuleRadiusScaleRate, TsDebugDraw);
		TsBaseCharacter tsBaseCharacter = Global.BaseCharacter?.CharacterActorComponent?.Actor;
		if (tsBaseCharacter != null)
		{
			((UTraceBaseElement)traceTypeElement).ActorsToIgnore.Add((AActor)(object)tsBaseCharacter);
		}
		double referenceFloorZ = (Global.BaseCharacter?.CharacterActorComponent?.FloorLocation)?.Z ?? PlayerPos.Z;
		int num = ((!TsCanStandFarther) ? 1 : 9);
		for (int i = 0; i <= num; i++)
		{
			OffsetPoint(character, i, Candidate);
			if (TsCheckHeightDiff ? AiLibrary.TryValidateStandPointWithHeightDiff(character, traceTypeElement, Candidate, TargetPos, referenceFloorZ, TsMaxHeightDiff, TsFloorDetectRange, TsObstacleHeight, TsDebugDraw, "TsTaskFindInteractionStandPoint", TmpStart, TmpEnd) : AiLibrary.TryValidateStandPoint(character, traceTypeElement, Candidate, TargetPos, TsFloorDetectRange, TsObstacleHeight, TsDebugDraw, "TsTaskFindInteractionStandPoint", TmpStart, TmpEnd))
			{
				return true;
			}
		}
		return false;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindInteractionStandPoint.TsTaskFindInteractionStandPoint_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFindInteractionStandPoint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFindInteractionStandPoint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFindInteractionStandPoint(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
