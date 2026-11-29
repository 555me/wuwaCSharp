using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSelectTargetInRing.TsTaskSelectTargetInRing_C")]
public class TsTaskSelectTargetInRing : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string PROFILE_KEY = "TsTaskSelectTargetInRing_LOS";

	private const int NO_TARGET = -1;

	[StaticVariableRuleIgnore]
	private static readonly int DEFAULT_TAG = GameplayTagDefine.EGameplayTagId["关卡.Common.炮台"];

	[StaticVariableRuleIgnore]
	private static readonly int IGNORE_TAG = GameplayTagDefine.EGameplayTagId["关卡.Common.炮台.炮台标识"];

	private const int DEBUG_SEGMENTS = 24;

	private const float DEBUG_DRAW_DURATION = 1f;

	private const float DEBUG_LINE_THICKNESS = 2f;

	private const float DEBUG_ARROW_LENGTH = 300f;

	private const float DEBUG_ARROW_SIZE = 30f;

	private const float DEBUG_TARGET_RADIUS = 30f;

	private const float DEBUG_TEXT_Z_OFFSET = 50f;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor innerRingColor = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor outerRingColor = new FLinearColor(0f, 1f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor currentSightColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor selectedTargetColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor noTargetColor = new FLinearColor(1f, 0.5f, 0f, 1f);

	private bool IsInitTsVariables;

	private float TsInnerRadius;

	private float TsOuterRadius;

	private string TsSearchRadiusBlackboardKey = "";

	private Nullable TsTag;

	private float TsElevationUpLimit;

	private float TsDepressionDownLimit;

	private bool TsEnableLineOfSight;

	private string TsOutBlackboardKey = "";

	private string TsOutEntityIdBlackboardKey = "";

	private Nullable TsBoneName;

	private ECamp TsTargetCamp = ECamp.Camp_None;

	private List<EntityHandle> TmpHandles = new List<EntityHandle>();

	private readonly Vector TmpWorldSightDir = Vector.Create();

	private readonly Vector TmpDirToTarget = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Vector TmpOrigin = Vector.Create();

	private readonly Vector TmpDebugArrowEnd = Vector.Create();

	private readonly Vector TmpSelectedTargetLocation = Vector.Create();

	private readonly Vector TmpDebugTextLocation = Vector.Create();

	private UTraceLineElement? LineTrace;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSelectTargetInRing.TsTaskSelectTargetInRing_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_InnerRadius;

	private static int __PropertyOffset_OuterRadius;

	private static int __PropertyOffset_SearchRadiusBlackboardKey;

	private static int __PropertyOffset_Tag;

	private static int __PropertyOffset_TargetCamp;

	private static int __PropertyOffset_ElevationUpLimit;

	private static int __PropertyOffset_DepressionDownLimit;

	private static int __PropertyOffset_EnableLineOfSight;

	private static int __PropertyOffset_BoneName;

	private static int __PropertyOffset_OutBlackboardKey;

	private static int __PropertyOffset_OutEntityIdBlackboardKey;

	private static int __PropertyOffset_EnableDebugLog;

	private static int __PropertyOffset_EnableDebugDraw;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float InnerRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InnerRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float OuterRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_OuterRadius) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string SearchRadiusBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRadiusBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SearchRadiusBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECamp TargetCamp
	{
		get
		{
			return *(ECamp*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetCamp);
		}
		set
		{
			*(ECamp*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetCamp) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float ElevationUpLimit
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ElevationUpLimit);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ElevationUpLimit) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float DepressionDownLimit
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DepressionDownLimit);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DepressionDownLimit) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableLineOfSight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableLineOfSight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableLineOfSight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BoneName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoneName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string OutBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string OutEntityIdBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutEntityIdBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OutEntityIdBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableDebugLog
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugLog);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugLog) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableDebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsInnerRadius = InnerRadius;
			TsOuterRadius = OuterRadius;
			TsSearchRadiusBlackboardKey = SearchRadiusBlackboardKey;
			TsTag = Tag;
			TsElevationUpLimit = ElevationUpLimit;
			TsDepressionDownLimit = DepressionDownLimit;
			TsEnableLineOfSight = EnableLineOfSight;
			TsOutBlackboardKey = OutBlackboardKey;
			TsOutEntityIdBlackboardKey = OutEntityIdBlackboardKey;
			TsBoneName = FNameUtil.GetDynamicFName(BoneName);
			TsTargetCamp = TargetCamp;
			TmpHandles = new List<EntityHandle>();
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
		if (((object)this).GetType() == typeof(TsTaskSelectTargetInRing) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		if (string.IsNullOrEmpty(TsOutBlackboardKey))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskSelectTargetInRing 未配置输出黑板键", default(ReadOnlySpan<(string, object)>));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		float num = TsOuterRadius;
		if (!string.IsNullOrEmpty(TsSearchRadiusBlackboardKey))
		{
			float? floatValueByEntity = BlackboardController.Instance.GetFloatValueByEntity(id, TsSearchRadiusBlackboardKey);
			if (floatValueByEntity.HasValue)
			{
				num = floatValueByEntity.Value;
			}
		}
		if (TsInnerRadius > num)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("InnerRadius", TsInnerRadius);
			buffer[1] = ("SearchRadius", num);
			instance2.Error((ELogModule)27, (ELogAuthor)6, "TsTaskSelectTargetInRing 内环半径大于索敌半径", (ReadOnlySpan<(string, object)>)buffer);
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterAnimationComponent component = ((EntityComponent)charActorComp).Entity.GetComponent<CharacterAnimationComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskSelectTargetInRing 拿不到AnimationComponent", new ReadOnlySpan<(string, object)>(("selfId", (object)id)));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		Vector worldSightDirect = component.GetWorldSightDirect(TmpWorldSightDir);
		Vector val2 = (TsBoneName.HasValue ? component.GetBoneWorldLocation(TsBoneName.Value, TmpOrigin) : charActorComp.ActorLocationProxy);
		TsBaseCharacter actor = charActorComp.Actor;
		ref Nullable tsTag = ref TsTag;
		int num2 = (tsTag.HasValue ? GameplayTagExtensions.TagId(tsTag.GetValueOrDefault()) : 0);
		bool flag = num2 != DEFAULT_TAG;
		float num3 = TsInnerRadius * TsInnerRadius;
		float num4 = num * num;
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(val2, num, (EEntityTypeQuery)(flag ? 511 : 496), TmpHandles);
		int num5 = -1;
		double num6 = double.MaxValue;
		bool flag2 = false;
		foreach (EntityHandle tmpHandle in TmpHandles)
		{
			WorldEntity entity = tmpHandle.Entity;
			if (entity == null || !((ObjectBase)entity).Valid || !((Entity)entity).Active || ((ObjectBase)entity).Id == id)
			{
				continue;
			}
			if (flag)
			{
				BaseTagComponent component2 = ((Entity)entity).GetComponent<BaseTagComponent>();
				if (component2 == null || !component2.HasTag(num2))
				{
					continue;
				}
			}
			else
			{
				CreatureDataComponent component3 = ((Entity)entity).GetComponent<CreatureDataComponent>();
				BaseTagComponent component4 = ((Entity)entity).GetComponent<BaseTagComponent>();
				if ((component4 != null && component4.HasTag(IGNORE_TAG)) || (TsTargetCamp != ECamp.Camp_None && component3?.GetEntityCamp() != TsTargetCamp) || component3 == null || !component3.IsMonster())
				{
					continue;
				}
			}
			BaseActorComponent component5 = ((Entity)entity).GetComponent<BaseActorComponent>();
			if (component5 == null || !((EntityComponent)component5).Valid)
			{
				continue;
			}
			Vector actorLocationProxy = component5.ActorLocationProxy;
			Vector val3 = actorLocationProxy.Subtraction(val2, TmpDirToTarget);
			double num7 = val3.SizeSquared();
			if (num7 < (double)num3 || num7 > (double)num4)
			{
				continue;
			}
			val3.ToOrientationRotator((IRotator)(object)TmpRotator);
			float pitch = TmpRotator.Pitch;
			if (!(pitch > TsElevationUpLimit) && !(pitch < 0f - TsDepressionDownLimit))
			{
				double angleByVectorDot = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(worldSightDirect), Vector.op_Implicit(val3));
				if (!(angleByVectorDot >= num6) && (!TsEnableLineOfSight || !IsBlocked((UObject?)(object)actor, val2, actorLocationProxy, component5.Owner)))
				{
					num6 = angleByVectorDot;
					num5 = ((ObjectBase)entity).Id;
					TmpSelectedTargetLocation.DeepCopy(actorLocationProxy);
					flag2 = true;
				}
			}
		}
		BlackboardController.Instance.SetIntValueByEntity(id, TsOutBlackboardKey, num5);
		if (!string.IsNullOrEmpty(TsOutEntityIdBlackboardKey))
		{
			if (num5 == -1)
			{
				BlackboardController.Instance.RemoveValueByEntity(id, TsOutEntityIdBlackboardKey);
			}
			else
			{
				BlackboardController.Instance.SetEntityIdByEntity(id, TsOutEntityIdBlackboardKey, num5);
			}
		}
		DebugLogSelection(id, num, TmpHandles.Count, num5, num6);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	private void DebugLogSelection(int selfId, float searchRadius, int queriedCount, int targetId, double bestAngle)
	{
	}

	private void DrawRingDebug(Vector center, float searchRadius)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = center.ToUeVector(false);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val, TsInnerRadius, 24, (Nullable)innerRingColor, 1f, 2f);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val, searchRadius, 24, (Nullable)outerRingColor, 1f, 2f);
	}

	private void DrawCurrentSightDebug(Vector origin, Vector worldSightDir)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		TmpDebugArrowEnd.DeepCopy(worldSightDir);
		TmpDebugArrowEnd.MultiplyEqual(300.0);
		TmpDebugArrowEnd.AdditionEqual(origin);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, origin.ToUeVector(false), TmpDebugArrowEnd.ToUeVector(false), 30f, currentSightColor, 1f, 2f);
	}

	private void DrawSelectionDebug(Vector origin, Vector? targetLocation, int targetId, double bestAngle)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (targetLocation != null)
		{
			FVectorDouble val = targetLocation.ToUeVector(false);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)this, origin.ToUeVector(false), val, selectedTargetColor, 1f, 2f);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val, 30f, 24, (Nullable)selectedTargetColor, 1f, 2f);
			TmpDebugTextLocation.DeepCopy(targetLocation);
			Vector tmpDebugTextLocation = TmpDebugTextLocation;
			tmpDebugTextLocation.Z += 50.0;
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)this, TmpDebugTextLocation.ToUeVector(false), $"TargetId={targetId} Angle={bestAngle.ToString("F2")}", (AActor)null, (Nullable)selectedTargetColor, 1f);
		}
		else
		{
			TmpDebugTextLocation.DeepCopy(origin);
			Vector tmpDebugTextLocation2 = TmpDebugTextLocation;
			tmpDebugTextLocation2.Z += 50.0;
			UKismetSystemLibrary.D_DrawDebugString((UObject)(object)this, TmpDebugTextLocation.ToUeVector(false), "No Target", (AActor)null, (Nullable)noTargetColor, 1f);
		}
	}

	private bool IsBlocked(UObject? worldContext, Vector from, Vector to, AActor? targetActor)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (LineTrace == null)
		{
			LineTrace = new UTraceLineElement();
			((UTraceBaseElement)LineTrace).bIsSingle = true;
			((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
			((UTraceBaseElement)LineTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		}
		((UTraceBaseElement)LineTrace).WorldContextObject = worldContext;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)from);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)to);
		if (!TraceElementCommon.Instance.LineTrace(LineTrace, "TsTaskSelectTargetInRing_LOS"))
		{
			return false;
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)LineTrace).HitResult;
		if (!hitResult.bBlockingHit)
		{
			return false;
		}
		TWeakObjectPtr<AActor> val = hitResult.Actors.Get(0);
		if (val.Get() == targetActor)
		{
			return false;
		}
		return CreatureModel.Instance.GetEntityActorByChildActor(TWeakObjectPtr<AActor>.op_Implicit(val)) != targetActor;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSelectTargetInRing.TsTaskSelectTargetInRing_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskSelectTargetInRing()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskSelectTargetInRing(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskSelectTargetInRing(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	static TsTaskSelectTargetInRing()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
	}
}
