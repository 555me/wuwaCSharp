using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCurveMove.TsAnimNotifyStateCurveMove_C")]
public class TsAnimNotifyStateCurveMove : TsAnimNotifyStateBase, IUnrealUObject, IUnrealObject
{
	public TArray<SSkillBehaviorCondition>? SkillBehaviorCondition;

	public string SkillBehaviorConditionFormula = "";

	public bool IgnoreObstacle;

	public SplineCurve? SplineCurves;

	public bool ContinuallyUpdateTargetPosition;

	public EPositionDatumTarget PositionDatumTarget;

	public string TargetSocketPosition = "None";

	public string TargetParam = "None";

	public ECurveMoveTargetBlackboardType TargetParamType;

	public EOffsetDirectionDatum OffsetDirectionDatum;

	public bool ProjectionGravityDirection;

	public Vector? TargetPositionOffset;

	public bool MakePositionCorrection;

	public SSkillBehaviorAction? PositionCorrectionConfig;

	public UCurveFloat? MovementPositionCurve;

	public EMovementProcessDirection MovementProcessDirection;

	public bool EndLocationDetection;

	public float EndLocationDetectionDist = 1000f;

	public float MaxMoveDistance = 3000f;

	public float MaxMoveSpeed = -1f;

	private Vector? TmpVector;

	private Vector? TmpVector2;

	private Vector? TmpVector3;

	private Vector? TmpVector4;

	private Rotator? TmpRotator;

	private Quat? TmpQuat;

	private Quat? TmpQuat2;

	private Transform? TmpTransform;

	private bool InitCacheVar;

	private List<CurveMoveParams>? ParamPool;

	private Dictionary<int, CurveMoveParams>? ParamMap;

	[StaticVariableRuleIgnore]
	public static readonly int[] angles = new int[4] { 0, 270, 90, 180 };

	private const float MIN_MOVE_DISTANCE = 50f;

	private const float MIN_MOVE_DISTANCE_SQUARED = 2500f;

	private const float MIN_UPDATE_SPLINE_LENGTH = 100f;

	private const float MIN_UPDATE_SPLINE_LENGTH_SQUARED = 10000f;

	private const string PROFILE_KEY = "TsAnimNotifyStateCurveMove";

	private const float INVALID_LAST_LOCATION_THRESHOLD_SQUARED = 1000000f;

	private const float DEBUG_RADIUS = 30f;

	private const int DEBUG_DURATION = 5;

	private const int DEBUG_SEGMENTS = 10;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCurveMove.TsAnimNotifyStateCurveMove_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DebugMode;

	private static int __PropertyOffset_技能条件;

	private TArray<SSkillBehaviorCondition>? _技能条件;

	private static int __PropertyOffset_技能条件公式;

	private static int __PropertyOffset_无视障碍阻挡;

	private static int __PropertyOffset_运动轨迹曲线;

	private FSoftObjectPath? _运动轨迹曲线;

	private static int __PropertyOffset_持续更新目标位置;

	private static int __PropertyOffset_位置基准目标;

	private static int __PropertyOffset_基于目标骨骼位置;

	private static int __PropertyOffset_目标参数;

	private static int __PropertyOffset_目标参数类型;

	private static int __PropertyOffset_偏移方向基准;

	private static int __PropertyOffset_偏移基准消除重力分量;

	private static int __PropertyOffset_目标位置偏移;

	private static int __PropertyOffset_位置修正;

	private static int __PropertyOffset_位置修正配置;

	private SSkillBehaviorAction? _位置修正配置;

	private static int __PropertyOffset_运动位置曲线;

	private static int __PropertyOffset_运动过程朝向;

	private static int __PropertyOffset_自动更新运动轨迹曲线关键点;

	private static int __PropertyOffset_运动轨迹曲线关键点;

	private TArray<FSplinePoint>? _运动轨迹曲线关键点;

	private static int __PropertyOffset_运动轨迹曲线插值ReparamTable;

	private TArray<FInterpCurvePointFloat>? _运动轨迹曲线插值ReparamTable;

	private static int __PropertyOffset_终点贴地检测;

	private static int __PropertyOffset_终点贴地检测距离;

	private static int __PropertyOffset_最大位移距离;

	private static int __PropertyOffset_最大移动速度;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool DebugMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<SSkillBehaviorCondition> 技能条件
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _技能条件 ?? (_技能条件 = new TArray<SSkillBehaviorCondition>(((UnrealObject)this).NativePtr + __PropertyOffset_技能条件, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SSkillBehaviorCondition>(技能条件, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 技能条件公式
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能条件公式));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_技能条件公式), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 无视障碍阻挡
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_无视障碍阻挡);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_无视障碍阻挡) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public FSoftObjectPath 运动轨迹曲线
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _运动轨迹曲线;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹曲线, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_运动轨迹曲线 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹曲线, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 持续更新目标位置
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续更新目标位置);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_持续更新目标位置) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EPositionDatumTarget 位置基准目标
	{
		get
		{
			return *(EPositionDatumTarget*)(((UnrealObject)this).NativePtr + __PropertyOffset_位置基准目标);
		}
		set
		{
			*(EPositionDatumTarget*)(((UnrealObject)this).NativePtr + __PropertyOffset_位置基准目标) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 基于目标骨骼位置
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_基于目标骨骼位置));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_基于目标骨骼位置), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName 目标参数
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标参数));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标参数), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECurveMoveTargetBlackboardType 目标参数类型
	{
		get
		{
			return *(ECurveMoveTargetBlackboardType*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标参数类型);
		}
		set
		{
			*(ECurveMoveTargetBlackboardType*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标参数类型) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EOffsetDirectionDatum 偏移方向基准
	{
		get
		{
			return *(EOffsetDirectionDatum*)(((UnrealObject)this).NativePtr + __PropertyOffset_偏移方向基准);
		}
		set
		{
			*(EOffsetDirectionDatum*)(((UnrealObject)this).NativePtr + __PropertyOffset_偏移方向基准) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 偏移基准消除重力分量
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_偏移基准消除重力分量);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_偏移基准消除重力分量) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector 目标位置偏移
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标位置偏移));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_目标位置偏移), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 位置修正
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_位置修正);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_位置修正) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public SSkillBehaviorAction 位置修正配置
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _位置修正配置 ?? (_位置修正配置 = new SSkillBehaviorAction(((UnrealObject)this).NativePtr + __PropertyOffset_位置修正配置, (UnrealObject?)(object)this));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SSkillBehaviorAction.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_位置修正配置, (value != null) ? ((UnrealObject)value).NativePtr : 0, 1, false);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCurveFloat? 运动位置曲线
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_运动位置曲线));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_运动位置曲线), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe EMovementProcessDirection 运动过程朝向
	{
		get
		{
			return *(EMovementProcessDirection*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动过程朝向);
		}
		set
		{
			*(EMovementProcessDirection*)(((UnrealObject)this).NativePtr + __PropertyOffset_运动过程朝向) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 自动更新运动轨迹曲线关键点
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动更新运动轨迹曲线关键点);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动更新运动轨迹曲线关键点) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FSplinePoint> 运动轨迹曲线关键点
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _运动轨迹曲线关键点 ?? (_运动轨迹曲线关键点 = new TArray<FSplinePoint>(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹曲线关键点, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FSplinePoint>(运动轨迹曲线关键点, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<FInterpCurvePointFloat> 运动轨迹曲线插值ReparamTable
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _运动轨迹曲线插值ReparamTable ?? (_运动轨迹曲线插值ReparamTable = new TArray<FInterpCurvePointFloat>(((UnrealObject)this).NativePtr + __PropertyOffset_运动轨迹曲线插值ReparamTable, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FInterpCurvePointFloat>(运动轨迹曲线插值ReparamTable, value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool 终点贴地检测
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点贴地检测);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点贴地检测) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 终点贴地检测距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点贴地检测距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终点贴地检测距离) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 最大位移距离
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大位移距离);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大位移距离) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float 最大移动速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大移动速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_最大移动速度) = value;
		}
	}

	private void EditorUpdateSplineCurve()
	{
	}

	private void Initialize()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		SkillBehaviorCondition = 技能条件;
		SkillBehaviorConditionFormula = ((object)技能条件公式/*cast due to constrained. prefix*/).ToString() ?? "";
		IgnoreObstacle = 无视障碍阻挡;
		ContinuallyUpdateTargetPosition = 持续更新目标位置;
		PositionDatumTarget = 位置基准目标;
		TargetSocketPosition = ((object)基于目标骨骼位置/*cast due to constrained. prefix*/).ToString() ?? "None";
		TargetParam = ((object)目标参数/*cast due to constrained. prefix*/).ToString() ?? "None";
		TargetParamType = 目标参数类型;
		OffsetDirectionDatum = 偏移方向基准;
		ProjectionGravityDirection = 偏移基准消除重力分量;
		MakePositionCorrection = 位置修正;
		PositionCorrectionConfig = 位置修正配置;
		MovementPositionCurve = 运动位置曲线;
		MovementProcessDirection = 运动过程朝向;
		EndLocationDetection = 终点贴地检测;
		EndLocationDetectionDist = 终点贴地检测距离;
		MaxMoveDistance = 最大位移距离;
		MaxMoveSpeed = 最大移动速度;
		if (运动轨迹曲线关键点 != null && SplineCurves == null)
		{
			SplineCurves = new SplineCurve(10);
		}
		_ = 目标位置偏移;
		if (TargetPositionOffset != null)
		{
			Vector? targetPositionOffset = TargetPositionOffset;
			FVector val = 目标位置偏移;
			FVectorDouble val2 = FVectorDouble.op_Implicit(ref val);
			targetPositionOffset.DeepCopy(ref val2);
		}
		else
		{
			_ = 目标位置偏移;
			TargetPositionOffset = Vector.Create((IVector)(object)目标位置偏移);
		}
	}

	private void InitCacheVariable()
	{
		if (!InitCacheVar)
		{
			InitCacheVar = true;
			TmpVector = Vector.Create();
			TmpVector2 = Vector.Create();
			TmpVector3 = Vector.Create();
			TmpVector4 = Vector.Create();
			TmpRotator = Rotator.Create();
			TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
			TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);
			TmpTransform = Transform.Create();
			ParamMap = new Dictionary<int, CurveMoveParams>();
			ParamPool = new List<CurveMoveParams>();
		}
	}

	private CurveMoveParams? InitCharacterParam(CharacterActorComponent actorComp, double totalDuration)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		CharacterSkillComponent component = ((EntityComponent)actorComp).Entity.GetComponent<CharacterSkillComponent>();
		if (component == null)
		{
			Log.Instance.Warn((ELogModule)84, (ELogAuthor)43, "TsAnimNotifyStateCurveMove.InitCharacterParam没有技能组件", new ReadOnlySpan<(string, object)>(("Actor", (object)((UnrealUObject)actorComp.Actor).GetName())));
			return null;
		}
		if (!ParamMap.TryGetValue(((ObjectBase)((EntityComponent)actorComp).Entity).Id, out CurveMoveParams value))
		{
			value = ((ParamPool.Count > 0) ? ParamPool[ParamPool.Count - 1] : new CurveMoveParams());
			if (ParamPool.Count > 0)
			{
				ParamPool.RemoveAt(ParamPool.Count - 1);
			}
		}
		value.InitLocation.DeepCopy(actorComp.ActorLocationProxy);
		value.CharActorComp = actorComp;
		value.CharUnifiedComp = ((EntityComponent)actorComp).Entity.GetComponent<CharacterUnifiedStateComponent>();
		value.CharSkillComp = component;
		value.RefreshTarget(TargetParam, TargetSocketPosition, PositionDatumTarget, TargetParamType);
		value.LastSplineDistance = 0f;
		value.NowTime = 0.0;
		value.TotalTime = totalDuration;
		CurveMoveParams curveMoveParams = value;
		UCharacterMovementComponent? characterMovement = value.CharActorComp.MoveComp.CharacterMovement;
		Nullable val = ((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		int flyingMove;
		if (!val.HasValue || val.GetValueOrDefault() != val2)
		{
			UCharacterMovementComponent? characterMovement2 = value.CharActorComp.MoveComp.CharacterMovement;
			val = ((characterMovement2 != null) ? new Nullable(characterMovement2.MovementMode) : ((Nullable)null));
			val2 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2);
			flyingMove = ((!val.HasValue || val.GetValueOrDefault() != val2) ? 1 : 0);
		}
		else
		{
			flyingMove = 0;
		}
		curveMoveParams.FlyingMove = (byte)flyingMove != 0;
		ParamMap.Add(((ObjectBase)((EntityComponent)actorComp).Entity).Id, value);
		if (value.TargetActorComp == null)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove.InitCharacterParam没有目标", default(ReadOnlySpan<(string, object)>));
			return value;
		}
		return value;
	}

	private bool CheckUseCondition(TsBaseCharacter owner)
	{
		TArray<SSkillBehaviorCondition>? skillBehaviorCondition = SkillBehaviorCondition;
		if (skillBehaviorCondition == null || skillBehaviorCondition.Num() == 0)
		{
			return true;
		}
		Entity entity = ((EntityComponent)owner.CharacterActorComponent).Entity;
		CharacterSkillComponent component = entity.GetComponent<CharacterSkillComponent>();
		Skill skill = entity.GetComponent<CharacterSkillComponent>()?.CurrentSkill;
		if (component == null || skill == null)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove.CheckUseCondition没有技能组件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		BeginSkillBehaviorConditionParam param = new BeginSkillBehaviorConditionParam
		{
			Entity = entity,
			SkillComponent = component,
			Skill = skill
		};
		if (!global::SkillBehaviorCondition.SatisfyGroup(SkillBehaviorCondition, SkillBehaviorConditionFormula, param))
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove.CheckUseCondition不满足使用条件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyBegin(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCurveMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyBegin"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyBegin_Implementation(meshComp, animation, totalDuration);
		}
		__K2_NotifyBegin_FunctionParams* ptr = (__K2_NotifyBegin_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyBegin_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyBegin_FunctionParams)ptr).TotalDuration = totalDuration;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyBegin_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyBegin_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float totalDuration)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.GameInstance == null)
		{
			EditorUpdateSplineCurve();
			return false;
		}
		InitCacheVariable();
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		if (characterActorComponent == null)
		{
			return false;
		}
		Initialize();
		CurveMoveParams curveMoveParams = InitCharacterParam(characterActorComponent, totalDuration);
		if (curveMoveParams == null)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove初始化角色参数失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (curveMoveParams.AllowMovement)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove正在移动中", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SplineCurve? splineCurves = SplineCurves;
		if (splineCurves != null)
		{
			splineCurves.Init(运动轨迹曲线关键点, 运动轨迹曲线插值ReparamTable, (FInterpCurveQuat)null, (FInterpCurveVector)null);
		}
		if (SkillBehaviorCondition != null && !CheckUseCondition(owner as TsBaseCharacter))
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove不满足技能使用条件", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Vector targetOffset = curveMoveParams.TargetOffset;
		FVector val = 目标位置偏移;
		FVectorDouble val2 = FVectorDouble.op_Implicit(ref val);
		targetOffset.DeepCopy(ref val2);
		GetTargetPos(curveMoveParams, curveMoveParams.TargetPos);
		curveMoveParams.LastTargetPos.DeepCopy(curveMoveParams.TargetPos);
		double towardVector = GetTowardVector(curveMoveParams, curveMoveParams.TargetVec);
		if (towardVector < 50.0 || curveMoveParams.TargetVec.SizeSquared2D() < 2500.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CurrentLocation", curveMoveParams.CharActorComp.ActorLocationProxy);
			buffer[1] = ("TargetPos", curveMoveParams.TargetPos);
			buffer[2] = ("dist", towardVector);
			buffer[3] = ("distSquared2D", curveMoveParams.TargetVec.SizeSquared2D());
			instance.Warn((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove距离异常，不移动", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (IgnoreObstacle)
		{
			((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterMoveComponent>()?.SetStepHeight(curveMoveParams.CharActorComp.HalfHeight);
		}
		if (运动轨迹曲线关键点 != null && SplineCurves != null && InitSplineTransform(curveMoveParams))
		{
			curveMoveParams.AlongStraightLine = false;
			curveMoveParams.AllowMovement = true;
			return true;
		}
		curveMoveParams.AlongStraightLine = true;
		curveMoveParams.AllowMovement = true;
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyTick(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCurveMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyTick"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyTick_Implementation(meshComp, animation, frameDeltaTime);
		}
		__K2_NotifyTick_FunctionParams* ptr = (__K2_NotifyTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyTick_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		((__K2_NotifyTick_FunctionParams)ptr).FrameDeltaTime = frameDeltaTime;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyTick_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyTick_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation, float frameDeltaTime)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if ((double)frameDeltaTime < 0.0001)
		{
			return false;
		}
		if (!(((UActorComponent)meshComp).GetOwner() is TsBaseCharacter tsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
		CurveMoveParams valueOrDefault = ParamMap.GetValueOrDefault(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
		if (valueOrDefault == null || !valueOrDefault.AllowMovement)
		{
			return false;
		}
		CharacterSkillComponent? charSkillComp = valueOrDefault.CharSkillComp;
		if (charSkillComp != null && charSkillComp.IsSkillMontageInvalid(((UnrealUObject)animation).GetName()))
		{
			return false;
		}
		valueOrDefault.CanSetActorTargetPos = false;
		if (SplineCurves != null && !valueOrDefault.AlongStraightLine)
		{
			valueOrDefault.RefreshTarget(TargetParam, TargetSocketPosition, PositionDatumTarget, TargetParamType);
			if (valueOrDefault.TargetActorComp != null)
			{
				MoveToTargetAlongSpline(frameDeltaTime, valueOrDefault);
				valueOrDefault.LastLocation.DeepCopy(valueOrDefault.CharActorComp.ActorLocationProxy);
			}
			valueOrDefault.NowTime += frameDeltaTime;
			if (DebugMode)
			{
				int splinePointsNum = SplineCurves.GetSplinePointsNum();
				for (int i = 0; i < splinePointsNum; i++)
				{
					SplineCurves.GetWorldLocationAtSplinePoint(i, TmpVector);
					DebugDraw(TmpVector.ToUeVector(false), ColorUtils.LinearYellow);
				}
			}
			return true;
		}
		if (valueOrDefault.AlongStraightLine)
		{
			valueOrDefault.RefreshTarget(TargetParam, TargetSocketPosition, PositionDatumTarget, TargetParamType);
			if (valueOrDefault.TargetActorComp != null)
			{
				MoveToTarget(frameDeltaTime, valueOrDefault);
				valueOrDefault.LastLocation.DeepCopy(valueOrDefault.CharActorComp.ActorLocationProxy);
			}
			valueOrDefault.NowTime += frameDeltaTime;
			return true;
		}
		return false;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool K2_NotifyEnd(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCurveMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("K2_NotifyEnd"), StaticClass(), ref num, ref num2))
		{
			return K2_NotifyEnd_Implementation(meshComp, animation);
		}
		__K2_NotifyEnd_FunctionParams* ptr = (__K2_NotifyEnd_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__K2_NotifyEnd_FunctionParams)ptr).MeshComp = ((meshComp != null) ? ((UnrealObject)meshComp).NativePtr : 0);
		((__K2_NotifyEnd_FunctionParams)ptr).Animation = ((animation != null) ? ((UnrealObject)animation).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__K2_NotifyEnd_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool K2_NotifyEnd_Implementation(USkeletalMeshComponent? meshComp, UAnimSequenceBase? animation)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)meshComp).GetOwner();
		if (!(owner is TsBaseCharacter))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (owner as TsBaseCharacter).CharacterActorComponent;
		CurveMoveParams valueOrDefault = ParamMap.GetValueOrDefault(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
		if (valueOrDefault == null)
		{
			return false;
		}
		if (IgnoreObstacle)
		{
			((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterMoveComponent>()?.ResetStepHeight();
		}
		valueOrDefault.AllowMovement = false;
		if (IgnoreObstacle)
		{
			if (valueOrDefault.CanSetActorTargetPos && Vector.Dist(valueOrDefault.TargetPos, valueOrDefault.CharActorComp.ActorLocationProxy) > 50.0)
			{
				valueOrDefault.CharActorComp.SetActorLocation(valueOrDefault.TargetPos.ToUeVector(false), "TsAnimNotifyStateCurveMove.技能曲线移动穿越障碍物结束", sweep: false);
				Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "技能曲线移动穿越障碍物结束SetActorLocation到终点", default(ReadOnlySpan<(string, object)>));
			}
			valueOrDefault.CanSetActorTargetPos = false;
		}
		ParamMap.Remove(((ObjectBase)((EntityComponent)characterActorComponent).Entity).Id);
		valueOrDefault.Clear();
		ParamPool.Add(valueOrDefault);
		return true;
	}

	private bool InitSplineTransform(CurveMoveParams @params)
	{
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		SplineCurve? splineCurves = SplineCurves;
		float? num = ((splineCurves != null) ? new float?(splineCurves.GetSplineLength()) : ((float?)null));
		if (!num.HasValue || num <= 0f)
		{
			return false;
		}
		double num2 = @params.TargetVec.Size();
		int splinePointsNum = SplineCurves.GetSplinePointsNum();
		SplineCurves.GetWorldLocationAtSplinePoint(0, TmpVector3);
		SplineCurves.GetWorldLocationAtSplinePoint(splinePointsNum - 1, TmpVector2);
		TmpVector3.SubtractionEqual(TmpVector2);
		double num3 = TmpVector3.Size();
		if (num < 100f || num2 < 100.0 || num3 < 1.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("splineLen", num);
			buffer[1] = ("distance", num2);
			buffer[2] = ("splineLineLength", num3);
			instance.Error((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove.样条总长度太短", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		TmpVector.DeepCopy(Vector.ForwardVectorProxy);
		MathUtils.Instance.LookRotationForwardFirst(@params.TargetVec, Vector.UpVectorProxy, (object)TmpQuat);
		MathUtils.Instance.LookRotationForwardFirst(TmpVector3, Vector.UpVectorProxy, (object)TmpQuat2);
		TmpQuat2.Inverse(TmpQuat2);
		TmpQuat.RotateVector(TmpVector, TmpVector);
		TmpQuat2.RotateVector(TmpVector, TmpVector);
		TmpVector.UnaryNegation(TmpVector);
		TmpVector.Z = 0.0 - TmpVector.Z;
		TmpVector.ToOrientationQuat((IQuat)(object)TmpQuat2);
		double num4 = num2 / num3;
		TmpVector2.DeepCopy(SplineCurves.SplineTransform.GetScale3D());
		if (num4 > 0.0001)
		{
			TmpVector2.MultiplyEqual(num4);
		}
		if (DebugMode)
		{
			int num5 = 30;
			DebugDraw(@params.TargetPos.ToUeVector(false), ColorUtils.LinearBlack, num5 + 10);
		}
		TmpTransform.Set((IVector)(object)@params.InitLocation, (IQuat)(object)TmpQuat2, (IVector)(object)TmpVector2);
		SplineCurves.SetSplineTransform(TmpTransform, false);
		SplineCurves.GetWorldLocationAtSplinePoint(0, TmpVector);
		double num6 = Vector.DistSquared(TmpVector, @params.InitLocation);
		double num7 = Vector.DistSquared(TmpVector, @params.CharActorComp.ActorLocationProxy);
		if (num6 > 10000.0 || num7 > 10000.0)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("样条点和初始点距离Squared", num6);
			buffer2[1] = ("样条点和当前坐标距离Squared", num7);
			buffer2[2] = ("startLocation", TmpVector);
			buffer2[3] = ("ActorLocation", @params.CharActorComp?.ActorLocationProxy);
			instance2.Error((ELogModule)83, (ELogAuthor)43, "初始点位置和样条第一个点位置距离太远了。", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		return true;
	}

	private void GetTargetPos(CurveMoveParams @params, Vector outVector)
	{
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		if (TargetParamType == ECurveMoveTargetBlackboardType.LocationVector)
		{
			Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)((EntityComponent)@params.CharActorComp).Entity).Id, TargetParam);
			if (vectorValueByEntity == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)@params.CharActorComp).Entity).Id);
				buffer[1] = ("Key", TargetParam);
				buffer[2] = ("Value", vectorValueByEntity);
				instance.Error((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove 传入目标黑板类型为坐标点，但是黑板里没有这个Vector", (ReadOnlySpan<(string, object)>)buffer);
				outVector.DeepCopy(@params.CharActorComp.ActorLocationProxy);
				return;
			}
			outVector.Set((double)vectorValueByEntity.X, (double)vectorValueByEntity.Y, (double)vectorValueByEntity.Z);
		}
		else
		{
			if (!@params.RefreshTarget(TargetParam, TargetSocketPosition, PositionDatumTarget, TargetParamType))
			{
				outVector.DeepCopy(@params.CharActorComp.ActorLocationProxy);
				return;
			}
			if (@params.SocketName != null && @params.SocketName.Length > 0)
			{
				if (@params.TargetCharActorComp?.Actor != null)
				{
					FVectorDouble val = ((USceneComponent)((ACharacter)@params.TargetCharActorComp.Actor).Mesh).D_GetSocketLocation(FNameUtil.GetDynamicFName(@params.SocketName).Value);
					outVector.FromUeVector(ref val);
				}
				else
				{
					outVector.DeepCopy(@params.TargetActorComp.ActorLocationProxy);
				}
			}
			else
			{
				outVector.DeepCopy(@params.TargetActorComp.ActorLocationProxy);
			}
		}
		if (TargetPositionOffset == null)
		{
			return;
		}
		if (DebugMode)
		{
			DebugDraw(outVector.ToUeVector(false), new FLinearColor(1f, 0.5f, 0f, 0f));
		}
		@params.TargetOffset.DeepCopy(TargetPositionOffset);
		TmpVector.Reset();
		switch (OffsetDirectionDatum)
		{
		case EOffsetDirectionDatum.User:
			if (@params.CharActorComp != null)
			{
				TmpVector.DeepCopy(@params.CharActorComp.ActorForwardProxy);
			}
			break;
		case EOffsetDirectionDatum.UserToTarget:
			if (@params.CharActorComp != null)
			{
				if (TargetParamType == ECurveMoveTargetBlackboardType.LocationVector)
				{
					TmpVector.DeepCopy(outVector);
					TmpVector.SubtractionEqual(@params.CharActorComp.ActorLocationProxy);
				}
				else if (@params.TargetActorComp != null)
				{
					TmpVector.DeepCopy(@params.TargetActorComp.ActorLocationProxy);
					TmpVector.SubtractionEqual(@params.CharActorComp.ActorLocationProxy);
				}
			}
			break;
		case EOffsetDirectionDatum.TargetPosition:
			if (TargetParamType == ECurveMoveTargetBlackboardType.LocationVector)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)@params.CharActorComp).Entity).Id);
				buffer2[1] = ("Key", TargetParam);
				instance2.Error((ELogModule)83, (ELogAuthor)43, "TsAnimNotifyStateCurveMove 传入目标黑板类型为坐标点，偏移方向基准不应该选TargetPosition", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else if (@params.TargetActorComp != null)
			{
				TmpVector.DeepCopy(@params.TargetActorComp.ActorForwardProxy);
			}
			break;
		}
		if (!TmpVector.IsNearlyZero(9.999999747378752E-05))
		{
			if (ProjectionGravityDirection)
			{
				GravityUtils.Instance.ConvertToPlanarVectorForActor(@params.CharActorComp, TmpVector);
			}
			TmpVector.Normalize(9.99999993922529E-09);
			TmpVector.Rotation((IRotator)(object)TmpRotator);
			TmpRotator.Quaternion(TmpQuat);
			TmpQuat.RotateVector(@params.TargetOffset, @params.TargetOffset);
		}
		outVector.AdditionEqual(@params.TargetOffset);
		if (EndLocationDetection && @params.CharActorComp != null)
		{
			DetectFloor(@params.CharActorComp, outVector);
		}
	}

	private bool DetectFloor(CharacterActorComponent actor, Vector @out)
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)actor.Actor;
		actorTrace.Radius = actor.ScaledRadius;
		if (DebugMode)
		{
			((UTraceBaseElement)actorTrace).SetDrawDebugTrace((EDrawDebugTrace)2);
		}
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Add((AActor)(object)actor.Actor);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		TmpVector.DeepCopy(@out);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		TmpVector.DeepCopy(@out);
		GravityUtils.Instance.AddZnInGravityForActor(actor, TmpVector, 0f - EndLocationDetectionDist);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector);
		if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)actor.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "TsAnimNotifyStateCurveMove", "TsAnimNotifyStateCurveMove"))
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)@out);
			GravityUtils.Instance.AddZnInGravityForActor(actor, @out, actor.ScaledHalfHeight);
			if (DebugMode)
			{
				DebugDraw(@out.ToUeVector(false), ColorUtils.LinearCyan);
				((UTraceBaseElement)actorTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			}
			return true;
		}
		if (DebugMode)
		{
			((UTraceBaseElement)actorTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		return false;
	}

	private void PositionCorrection(CurveMoveParams @params, Vector targetPos, Vector outPos)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Unknown result type (might be due to invalid IL or missing references)
		if (!MakePositionCorrection || (UnrealScriptStructProxy)(object)PositionCorrectionConfig == (UnrealScriptStructProxy)null || PositionCorrectionConfig.ActionType != TEnumAsByte<ESkillBehaviorActionType>.op_Implicit(ESkillBehaviorActionType.设置位置))
		{
			return;
		}
		CharacterActorComponent charActorComp = @params.CharActorComp;
		FVectorDouble val = targetPos.ToUeVector(false);
		FVectorDouble val2 = charActorComp.ActorForward;
		Vector tmpVector = TmpVector2;
		tmpVector.DeepCopy(ref val);
		_ = PositionCorrectionConfig.LocationOffset;
		FVector val3 = PositionCorrectionConfig.LocationOffset;
		FVectorDouble val5;
		if (!val3.IsNearlyZero(0.0001f))
		{
			switch (TEnumAsByte<ESkillBehaviorLocationType>.op_Implicit(PositionCorrectionConfig.LocationType))
			{
			case 1:
				if (!(!(EntityComponent)(object)@params.CharSkillComp) && @params.CharSkillComp.SkillTarget != null)
				{
					(FVectorDouble, FVectorDouble) locationAndDirection = SkillBehaviorMisc.GetLocationAndDirection(((Entity)@params.CharSkillComp.SkillTarget.Entity).GetComponent<BaseActorComponent>().Owner);
					val = locationAndDirection.Item1;
					val2 = locationAndDirection.Item2;
					FTransformDouble targetTransform = @params.CharSkillComp.GetTargetTransform();
					val = targetTransform.GetLocation();
				}
				break;
			case 2:
			{
				EntityHandle currentTarget = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterLockOnComponent>().GetCurrentTarget();
				if (currentTarget != null)
				{
					(val, val2) = SkillBehaviorMisc.GetLocationAndDirection(((Entity)currentTarget.Entity).GetComponent<BaseActorComponent>().Owner);
				}
				break;
			}
			case 3:
				(val, val2) = SkillBehaviorMisc.GetLocationAndDirection((AActor)(object)Global.BaseCharacter);
				break;
			case 4:
				if (@params.CharActorComp != null)
				{
					EntityHandle? entity = CreatureModel.Instance.GetEntity(((EntityComponent)@params.CharActorComp).Entity.GetComponent<CreatureDataComponent>().GetSummonerId());
					object obj;
					if (entity == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity2 = entity.Entity;
						obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
					}
					(val, val2) = SkillBehaviorMisc.GetLocationAndDirection(((BaseActorComponent)obj).Owner);
				}
				break;
			case 5:
				(val, val2) = SkillBehaviorMisc.GetLocationAndDirection((AActor)(object)((Entity)CameraModel.Instance.MainModel.FightCamera).GetComponent<FightCameraDisplayComponent>().CameraActor);
				break;
			case 6:
				if (@params.CharActorComp != null)
				{
					val = WorldGlobal.ToUeVector((IVector?)(object)BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)((EntityComponent)@params.CharActorComp).Entity).Id, TargetParam));
				}
				break;
			case 7:
				if (@params.CharActorComp != null)
				{
					int? intValueByEntity = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)((EntityComponent)@params.CharActorComp).Entity).Id, TargetParam);
					Entity val4 = EntitySystem.Instance.Get(intValueByEntity.Value);
					if (val4 != null && ((ObjectBase)val4).Valid)
					{
						(val, val2) = SkillBehaviorMisc.GetLocationAndDirection(val4.GetComponent<BulletActorComponent>().Owner);
					}
				}
				break;
			}
			switch (TEnumAsByte<ESkillBehaviorLocationForwardType>.op_Implicit(PositionCorrectionConfig.LocationForwardType))
			{
			case 1:
				val2 = ((AActor)charActorComp.Actor).D_GetActorForwardVector();
				break;
			case 2:
			{
				val5 = charActorComp.ActorLocation;
				FVectorDouble val7 = (ref val5) - (ref val);
				val2.Set(val7.X, val7.Y, 0.0);
				break;
			}
			case 3:
			{
				val5 = Global.CharacterCameraManager.D_GetCameraLocation();
				FVectorDouble val6 = (ref val) - (ref val5);
				val2.Set(val6.X, val6.Y, 0.0);
				break;
			}
			}
			tmpVector.DeepCopy(ref val);
			FRotator val8 = val2.Rotation();
			val3 = FVectorDouble.op_Implicit(ref Vector.OneVectorDouble);
			FTransformDouble val9 = new FTransformDouble(ref val8, ref val, ref val3);
			FVectorDouble val10 = UKismetMathLibrary.Conv_VectorToVectorDouble(PositionCorrectionConfig.LocationOffset);
			val = val9.TransformPositionNoScale(ref val10);
			_ = DebugMode;
		}
		if (PositionCorrectionConfig.Restrict)
		{
			FVectorDouble val11 = charActorComp.ActorLocation;
			switch (TEnumAsByte<ESkillBehaviorRestrictType>.op_Implicit(PositionCorrectionConfig.RestrictType))
			{
			case 0:
				val11 = ((AActor)Global.BaseCharacter).D_K2_GetActorLocation();
				break;
			case 2:
				if (((EntityComponent)charActorComp).Entity.GetComponent<CreatureDataComponent>().IsMonster())
				{
					Vector initLocation = charActorComp.GetInitLocation();
					val11.Set((double)initLocation.X, (double)initLocation.Y, (double)initLocation.Z);
				}
				break;
			}
			val5 = (ref val) - (ref val11);
			double num = val5.Size();
			if (num > (double)PositionCorrectionConfig.RestrictDistance)
			{
				double num2 = (double)PositionCorrectionConfig.RestrictDistance / num;
				MathUtils.Instance.LerpVector(val11, val, (float)num2, ref val);
				_ = DebugMode;
			}
		}
		Vector val12 = TmpVector3;
		val12.DeepCopy(ref val);
		if (PositionCorrectionConfig.BestSpot)
		{
			switch (TEnumAsByte<ESkillBehaviorBestSpotType>.op_Implicit(PositionCorrectionConfig.Strategy))
			{
			case 0:
			{
				(UKuroHitResult, Vector)? tuple7 = SkillBehaviorMisc.TraceWall(charActorComp, tmpVector, val12, PositionCorrectionConfig.DebugTrace);
				if (!tuple7.HasValue)
				{
					return;
				}
				val12 = tuple7.Value.Item2;
				break;
			}
			case 2:
			{
				bool flag = false;
				TmpVector4.Reset();
				Vector tmpVector2 = TmpVector;
				Vector tmpVector3 = TmpVector4;
				val12.Subtraction(tmpVector, tmpVector2);
				int[] array = angles;
				foreach (int num3 in array)
				{
					tmpVector2.RotateAngleAxis((double)num3, Vector.UpVectorProxy, tmpVector3);
					tmpVector.Addition(tmpVector3, val12);
					(UKuroHitResult, Vector)? tuple6 = SkillBehaviorMisc.TraceWall(charActorComp, tmpVector, val12, PositionCorrectionConfig.DebugTrace);
					if (!tuple6.HasValue)
					{
						return;
					}
					if (tuple6.Value.Item1 == null)
					{
						flag = true;
						val12 = tuple6.Value.Item2;
						break;
					}
				}
				if (!flag)
				{
					return;
				}
				break;
			}
			}
			(bool, Vector) tuple8 = SkillBehaviorMisc.TraceGroundWithGravity(charActorComp, val12, PositionCorrectionConfig.DebugTrace);
			if (!tuple8.Item1)
			{
				return;
			}
			val12 = tuple8.Item2;
			@params.CanSetActorTargetPos = true;
			_ = DebugMode;
		}
		val = val12.ToUeVector(false);
		FVectorDouble val13 = new FVectorDouble();
		if (PositionCorrectionConfig.Navigation > 0 && !UNavigationSystemV1.D_K2_ProjectPointToNavigation((UObject)(object)GlobalData.World, ref val, ref val13, (ANavigationData)null, TSubclassOf<UNavigationQueryFilter>.op_Implicit((UClass)null), val13, -1.0))
		{
			FVectorDouble val14 = new FVectorDouble();
			if (UNavigationSystemV1.D_K2_GetRandomLocationInNavigableRadius((UObject)(object)GlobalData.World, ref val, ref val14, (float)PositionCorrectionConfig.Navigation, (ANavigationData)null, default(TSubclassOf<UNavigationQueryFilter>)))
			{
				outPos.DeepCopy(ref val14);
			}
			@params.CanSetActorTargetPos = true;
		}
		else
		{
			TmpVector.DeepCopy(ref val);
			TmpVector.SubtractionEqual(tmpVector);
			targetPos.Addition(TmpVector, outPos);
			_ = DebugMode;
		}
	}

	private double GetTowardVector(CurveMoveParams @params, Vector outVector)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		if (MakePositionCorrection && (UnrealScriptStructProxy)(object)PositionCorrectionConfig != (UnrealScriptStructProxy)null)
		{
			if (DebugMode)
			{
				int num = 30;
				DebugDraw(@params.TargetPos.ToUeVector(false), new FLinearColor(1f, 0.5f, 1f, 0f), num + 5);
			}
			PositionCorrection(@params, @params.LastTargetPos, @params.TargetPos);
		}
		CharacterUnifiedStateComponent? charUnifiedComp = @params.CharUnifiedComp;
		if (charUnifiedComp != null && charUnifiedComp.PositionState == ECharPositionState.Ground && Vector.DistSquared2D(@params.TargetPos, @params.CharActorComp.ActorLocationProxy) < 1.0)
		{
			return -1.0;
		}
		if (DebugMode)
		{
			int num2 = 30;
			DebugDraw(@params.TargetPos.ToUeVector(false), ColorUtils.LinearRed, num2 + 10);
		}
		@params.TargetPos.Subtraction(@params.CharActorComp.ActorLocationProxy, TmpVector);
		@params.TargetPos.Subtraction(@params.LastLocation, TmpVector2);
		double num3 = TmpVector.DotProduct(TmpVector2);
		double num4 = TmpVector.Size();
		if (num4 > (double)MaxMoveDistance)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("dist", num4);
			buffer[1] = ("current", @params.CharActorComp.ActorLocationProxy);
			buffer[2] = ("TargetPos", @params.TargetPos);
			instance.Warn((ELogModule)83, (ELogAuthor)43, "目标点距离太远了，不动", (ReadOnlySpan<(string, object)>)buffer);
			return -1.0;
		}
		outVector.DeepCopy(TmpVector);
		if (num3 < 0.0)
		{
			Log.Instance.Warn((ELogModule)83, (ELogAuthor)43, "和上一次移动相比在后退", default(ReadOnlySpan<(string, object)>));
			return -1.0;
		}
		return num4;
	}

	private double GetRate(double delta, CurveMoveParams @params)
	{
		double num = 1.0;
		double num2 = @params.NowTime + delta;
		if (@params.TotalTime <= num2)
		{
			num = 1.0;
		}
		else
		{
			num = ((MovementPositionCurve == null) ? MathUtils.Instance.GetCubicValue(@params.NowTime / @params.TotalTime) : ((double)MovementPositionCurve.GetFloatValue((float)(@params.NowTime / @params.TotalTime))));
		}
		if (num > 1.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("params.NowTime", @params.NowTime);
			buffer[1] = ("params.TotalTime", @params.TotalTime);
			instance.Error((ELogModule)83, (ELogAuthor)43, "rate > 1", (ReadOnlySpan<(string, object)>)buffer);
			return 1.0;
		}
		return num;
	}

	private void MoveToTarget(double delta, CurveMoveParams @params)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		@params.TargetPos.DeepCopy(@params.LastTargetPos);
		if (ContinuallyUpdateTargetPosition)
		{
			@params.LastTargetPos.DeepCopy(@params.TargetPos);
			GetTargetPos(@params, @params.TargetPos);
		}
		double towardVector = GetTowardVector(@params, @params.TargetVec);
		double rate = GetRate(delta, @params);
		if (rate <= 0.0 || towardVector < 0.0 || @params.TargetVec.IsNearlyZero(9.999999747378752E-05))
		{
			return;
		}
		Vector.Lerp(@params.InitLocation, @params.TargetPos, rate, @params.TargetVec);
		@params.TargetVec.Subtraction(@params.CharActorComp.ActorLocationProxy, TmpVector3);
		if (DebugMode)
		{
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, @params.CharActorComp.ActorLocation, @params.TargetVec.ToUeVector(false), (float)TmpVector3.Size(), ColorUtils.LinearWhite, 0f, 0f);
		}
		@params.TargetVec.DeepCopy(TmpVector3);
		double num = @params.TargetVec.Size();
		if ((double)MaxMoveSpeed > 0.0001)
		{
			num = Math.Min(num, delta * (double)MaxMoveSpeed);
		}
		CharacterUnifiedStateComponent? charUnifiedComp = @params.CharUnifiedComp;
		if (charUnifiedComp != null && charUnifiedComp.PositionState == ECharPositionState.Ground && num < 1.0)
		{
			return;
		}
		TmpVector3.Normalize(9.99999993922529E-09);
		TmpVector3.MultiplyEqual(num);
		@params.LastLocation.Subtraction(@params.CharActorComp.ActorLocationProxy, TmpVector);
		if (TmpVector.SizeSquared() > 1000000.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? charActorComp = @params.CharActorComp;
			object item;
			if (charActorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = charActorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[1] = ("Last", @params.LastLocation);
			buffer[2] = ("ActorLast", @params.CharActorComp?.LastActorLocation);
			buffer[3] = ("Now", @params.CharActorComp?.ActorLocationProxy);
			buffer[4] = ("TargetVec", @params.TargetVec);
			buffer[5] = ("TmpVector", TmpVector);
			buffer[6] = ("TmpVector3", TmpVector3);
			instance.Warn((ELogModule)83, (ELogAuthor)43, "LastLocation太远，很危险，无视掉", (ReadOnlySpan<(string, object)>)buffer);
			TmpVector3.Reset();
		}
		if (DebugMode)
		{
			TmpVector2.DeepCopy(@params.CharActorComp.ActorLocationProxy);
			TmpVector2.AdditionEqual(TmpVector3);
			DebugDraw(TmpVector2.ToUeVector(false), ColorUtils.LinearWhite);
		}
		TmpVector.DeepCopy(TmpVector3);
		@params.CharActorComp.MoveComp.ClampOffsetByChain(TmpVector);
		if (!@params.FlyingMove)
		{
			@params.CharActorComp.MoveComp.MoveCharacter(TmpVector, (float)delta, "TsAnimNotifyStateCurveMove直线移动");
		}
		else
		{
			@params.CharActorComp.AddActorWorldOffset(TmpVector.ToUeVector(false), "TsAnimNotifyStateCurveMove直线移动.AddActorWorldOffset");
			@params.CharActorComp.ResetAllCachedTime();
		}
		if (rate != 1.0)
		{
			switch (MovementProcessDirection)
			{
			case EMovementProcessDirection.TowardsTarget:
				@params.TargetPos.Subtraction(@params.CharActorComp.ActorLocationProxy, TmpVector);
				MathUtils.Instance.LookRotationUpFirst(TmpVector, Vector.UpVectorProxy, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
				@params.CharActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "TsAnimNotifyStateCurveMove.TowardsTarget", sweep: false);
				break;
			case EMovementProcessDirection.AlongTrack:
				@params.TargetPos.Subtraction(@params.InitLocation, TmpVector);
				MathUtils.Instance.LookRotationUpFirst(TmpVector, Vector.UpVectorProxy, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
				@params.CharActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "TsAnimNotifyStateCurveMove.AlongTrack", sweep: false);
				break;
			}
		}
	}

	private void MoveToTargetAlongSpline(double delta, CurveMoveParams @params)
	{
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		@params.TargetPos.DeepCopy(@params.LastTargetPos);
		if (ContinuallyUpdateTargetPosition)
		{
			@params.LastTargetPos.DeepCopy(@params.TargetPos);
			GetTargetPos(@params, @params.TargetPos);
		}
		double towardVector = GetTowardVector(@params, @params.TargetVec);
		double rate = GetRate(delta, @params);
		if (rate <= 0.0 || towardVector < 0.0)
		{
			return;
		}
		if (ContinuallyUpdateTargetPosition && rate > 0.0)
		{
			int splinePointsNum = SplineCurves.GetSplinePointsNum();
			SplineCurves.GetWorldLocationAtSplinePoint(splinePointsNum - 1, TmpVector);
			double num = Vector.DistSquared(TmpVector, @params.TargetPos);
			if (num > 100.0 && num < 1000000.0)
			{
				SplineCurves.SetLocationAtSplinePoint(splinePointsNum - 1, @params.TargetPos, (ESplineCoordinateSpace)1, true);
				_ = DebugMode;
			}
		}
		double num2 = (double)SplineCurves.GetSplineLength() * rate;
		double num3 = delta * (double)MaxMoveSpeed;
		@params.LastSplineDistance = (float)num2;
		if (num3 > 0.0001)
		{
			double val = (double)@params.LastSplineDistance + num3;
			@params.LastSplineDistance = (float)Math.Min(num2, val);
		}
		SplineCurves.GetTransformAtDistanceAlongSpline(Math.Min(@params.LastSplineDistance, SplineCurves.GetSplineLength() - 1f), (ESplineCoordinateSpace)1, TmpTransform);
		Vector location = TmpTransform.GetLocation();
		TmpVector.DeepCopy(location);
		TmpVector.SubtractionEqual(@params.CharActorComp.ActorLocationProxy);
		if (DebugMode)
		{
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, @params.CharActorComp.ActorLocation, location.ToUeVector(false), (float)TmpVector.Size(), ColorUtils.LinearWhite, 0f, 0f);
		}
		double num4 = TmpVector.Size();
		if (num3 > 0.0001)
		{
			num4 = Math.Min(num4, num3);
		}
		CharacterUnifiedStateComponent? charUnifiedComp = @params.CharUnifiedComp;
		if (charUnifiedComp != null && charUnifiedComp.PositionState == ECharPositionState.Ground && num4 < 1.0)
		{
			return;
		}
		TmpVector.Normalize(9.99999993922529E-09);
		TmpVector.MultiplyEqual(num4);
		if (DebugMode)
		{
			DebugDraw(location.ToUeVector(false), ColorUtils.LinearWhite);
		}
		@params.LastLocation.Subtraction(@params.CharActorComp.ActorLocationProxy, TmpVector2);
		if (TmpVector2.SizeSquared() > 1000000.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? charActorComp = @params.CharActorComp;
			object item;
			if (charActorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = charActorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[1] = ("Last", @params.LastLocation);
			buffer[2] = ("ActorLast", @params.CharActorComp?.LastActorLocation);
			buffer[3] = ("Now", @params.CharActorComp?.ActorLocationProxy);
			buffer[4] = ("TargetVec", @params.TargetVec);
			buffer[5] = ("TmpVector", TmpVector);
			instance.Warn((ELogModule)83, (ELogAuthor)43, "LastLocation太远，很危险，无视掉", (ReadOnlySpan<(string, object)>)buffer);
			TmpVector.Reset();
		}
		@params.CharActorComp.MoveComp.ClampOffsetByChain(TmpVector);
		if (!@params.FlyingMove)
		{
			@params.CharActorComp.MoveComp.MoveCharacter(TmpVector, (float)delta, "TsAnimNotifyStateCurveMove沿样条移动");
		}
		else
		{
			@params.CharActorComp.AddActorWorldOffset(TmpVector.ToUeVector(false), "TsAnimNotifyStateCurveMove沿样条移动.AddActorWorldOffset");
			@params.CharActorComp.ResetAllCachedTime();
		}
		if (rate != 1.0)
		{
			switch (MovementProcessDirection)
			{
			case EMovementProcessDirection.TowardsTarget:
				@params.TargetPos.Subtraction(@params.CharActorComp.ActorLocationProxy, TmpVector);
				MathUtils.Instance.LookRotationUpFirst(TmpVector, @params.CharActorComp.ActorUpProxy, (object)TmpQuat);
				TmpQuat.Rotator(TmpRotator);
				@params.CharActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "TsAnimNotifyStateCurveMove.TowardsTarget", sweep: false);
				break;
			case EMovementProcessDirection.AlongTrack:
				TmpQuat.FromUeQuat(TmpTransform.GetRotation());
				TmpRotator.DeepCopy(TmpQuat.Rotator((Rotator)null));
				@params.CharActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "TsAnimNotifyStateCurveMove.AlongTrack", sweep: false);
				break;
			}
		}
	}

	private void DebugDraw(FVectorDouble location, FLinearColor color, float radius = 30f, int duration = 5)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, location, radius, 10, (Nullable)color, (float)duration, 0f);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override string GetNotifyName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsAnimNotifyStateCurveMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetNotifyName"), StaticClass(), ref num, ref num2))
		{
			return ((UAnimNotifyState)this).GetNotifyName_Implementation();
		}
		__GetNotifyName_FunctionParams* ptr = (__GetNotifyName_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		string result = FString.ToString((void*)(&((__GetNotifyName_FunctionParams)ptr).__Result));
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return result;
	}

	protected override string GetNotifyName_Implementation()
	{
		return "曲线定点位移";
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AnimNotifyState/TsAnimNotifyStateCurveMove.TsAnimNotifyStateCurveMove_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsAnimNotifyStateCurveMove()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsAnimNotifyStateCurveMove(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsAnimNotifyStateCurveMove(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyBegin_Implementation(__K2_NotifyBegin_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyBegin_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyBegin_FunctionParams)__Params).Animation);
		((__K2_NotifyBegin_FunctionParams)__Params).__Result = K2_NotifyBegin_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyBegin_FunctionParams)__Params).TotalDuration);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyTick_Implementation(__K2_NotifyTick_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyTick_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyTick_FunctionParams)__Params).Animation);
		((__K2_NotifyTick_FunctionParams)__Params).__Result = K2_NotifyTick_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__K2_NotifyTick_FunctionParams)__Params).FrameDeltaTime);
	}

	protected unsafe virtual void __CPPCALL_K2_NotifyEnd_Implementation(__K2_NotifyEnd_FunctionParams* __Params)
	{
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__K2_NotifyEnd_FunctionParams)__Params).MeshComp);
		UAnimSequenceBase orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimSequenceBase>(((__K2_NotifyEnd_FunctionParams)__Params).Animation);
		((__K2_NotifyEnd_FunctionParams)__Params).__Result = K2_NotifyEnd_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_GetNotifyName_Implementation(__GetNotifyName_FunctionParams* __Params)
	{
		FString.CopyFrom((void*)(&((__GetNotifyName_FunctionParams)__Params).__Result), ((UAnimNotifyState)this).GetNotifyName_Implementation());
	}
}
