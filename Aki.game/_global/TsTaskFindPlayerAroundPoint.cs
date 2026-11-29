using System;
using CSharpScript.Game;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindPlayerAroundPoint.TsTaskFindPlayerAroundPoint_C")]
public class TsTaskFindPlayerAroundPoint : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const double CHECK_DIRECTION_ANGLE = 40.0;

	[StaticVariableRuleIgnore]
	private static readonly int[] CheckDirectionList = new int[9] { 0, 1, -1, 2, -2, 3, -3, 4, -4 };

	private const string PROFILE_KEY = "TsTaskFindPlayerAroundPoint";

	private bool IsInitTsVariables;

	private float TsFallbackSearchRadius;

	private float TsMaxHeightDiff;

	private float TsObstacleHeight;

	private float TsFloorDetectRange;

	private bool TsCheckHeightDiff;

	private bool TsDebugDraw;

	private string TsStandPointKey = "";

	private readonly Transform TransformCache = Transform.Create();

	private readonly Vector Candidate = Vector.Create();

	private readonly Vector Offset = Vector.Create();

	private readonly Vector RotatedOffset = Vector.Create();

	private readonly Vector TargetPos = Vector.Create();

	private readonly Vector TmpStart = Vector.Create();

	private readonly Vector TmpEnd = Vector.Create();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindPlayerAroundPoint.TsTaskFindPlayerAroundPoint_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_FallbackSearchRadius;

	private static int __PropertyOffset_MaxHeightDiff;

	private static int __PropertyOffset_ObstacleHeight;

	private static int __PropertyOffset_FloorDetectRange;

	private static int __PropertyOffset_CheckHeightDiff;

	private static int __PropertyOffset_StandPointKey;

	private static int __PropertyOffset_DebugDraw;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float FallbackSearchRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallbackSearchRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallbackSearchRadius) = value;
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

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsFallbackSearchRadius = FallbackSearchRadius;
			TsMaxHeightDiff = MaxHeightDiff;
			TsObstacleHeight = ObstacleHeight;
			TsFloorDetectRange = FloorDetectRange;
			TsCheckHeightDiff = CheckHeightDiff;
			TsStandPointKey = StandPointKey;
			TsDebugDraw = DebugDraw;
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
		if (((object)this).GetType() == typeof(TsTaskFindPlayerAroundPoint) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		int id = ((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id;
		CharacterActorComponent characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		if (characterActorComponent == null)
		{
			Finish(bSuccess: false);
			return;
		}
		Vector floorLocation = characterActorComponent.FloorLocation;
		if (floorLocation == null)
		{
			Finish(bSuccess: false);
			return;
		}
		double z = floorLocation.Z;
		UTraceSphereElement traceTypeElement = TraceElementModel.Instance.GetTraceTypeElement<UTraceSphereElement>(KuroTraceTypeQuery.IkGround, (UObject)(object)charActorComp.Actor, true, true);
		AiLibrary.SetupStandPointTraceElement(traceTypeElement, charActorComp, charActorComp.ScaledRadius, TsDebugDraw);
		TsBaseCharacter tsBaseCharacter = Global.BaseCharacter?.CharacterActorComponent?.Actor;
		if (tsBaseCharacter != null)
		{
			((UTraceBaseElement)traceTypeElement).ActorsToIgnore.Add((AActor)(object)tsBaseCharacter);
		}
		Offset.Set((double)(0f - TsFallbackSearchRadius), 0.0, 0.0);
		Vector actorGravityDirectProxy = characterActorComponent.ActorGravityDirectProxy;
		Transform transformCache = TransformCache;
		FTransformDouble actorTransform = characterActorComponent.ActorTransform;
		transformCache.FromUeTransform(ref actorTransform);
		int[] checkDirectionList = CheckDirectionList;
		foreach (int num in checkDirectionList)
		{
			double num2 = 40.0 * (double)num;
			Offset.RotateAngleAxis(num2, actorGravityDirectProxy, RotatedOffset);
			TransformCache.TransformPosition(RotatedOffset, Candidate);
			GravityUtils.Instance.AddZnInGravityForActor(characterActorComponent, Candidate, 0f - characterActorComponent.ScaledHalfHeight);
			if (TsDebugDraw)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, Candidate.ToUeVector(false), 25f, 10, (Nullable)ColorUtils.LinearGreen, 12f, 0f);
			}
			if (TsCheckHeightDiff ? AiLibrary.TryValidateStandPointWithHeightDiff(charActorComp, traceTypeElement, Candidate, TargetPos, z, TsMaxHeightDiff, TsFloorDetectRange, TsObstacleHeight, TsDebugDraw, "TsTaskFindPlayerAroundPoint", TmpStart, TmpEnd) : AiLibrary.TryValidateStandPoint(charActorComp, traceTypeElement, Candidate, TargetPos, TsFloorDetectRange, TsObstacleHeight, TsDebugDraw, "TsTaskFindPlayerAroundPoint", TmpStart, TmpEnd))
			{
				if (TsStandPointKey != "")
				{
					BlackboardController.Instance.SetVectorValueByEntity(id, TsStandPointKey, (float)TargetPos.X, (float)TargetPos.Y, (float)TargetPos.Z);
				}
				Finish(bSuccess: true);
				return;
			}
		}
		Finish(bSuccess: false);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskFindPlayerAroundPoint.TsTaskFindPlayerAroundPoint_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskFindPlayerAroundPoint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskFindPlayerAroundPoint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskFindPlayerAroundPoint(nint NativeObjectPtr)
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
