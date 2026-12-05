using System;
using System.Collections.Generic;
using Aki.Core.Utils;
using CSharpScript.Typing;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class ChairSummonEvaluator
{
	private const string TRACE_KEY_DOWN_RAY = "ChairSummon.DownRay";

	private const string TRACE_KEY_WATER = "ChairSummon.Water";

	private const string TRACE_KEY_BLOCK_TRACE_BOX = "ChairSummon.BlockTraceBox";

	private const string TRACE_KEY_BLOCK_OBJECT_BOX = "ChairSummon.BlockObjectBox";

	private const string TRACE_KEY_BLOCK_PROFILE_BOX = "ChairSummon.BlockProfileBox";

	private const float BLOCK_BOX_TRACE_HALF_DISTANCE = 0.5f;

	private const float WATER_PROBE_END_TOLERANCE = 1f;

	private const string PERF_TAG_EVALUATE = "ChairSummon.Evaluate";

	private const string PERF_TAG_DOWN_RAY = "ChairSummon.Trace.DownRay";

	private const string PERF_TAG_WATER = "ChairSummon.Trace.Water";

	private const string PERF_TAG_BLOCK_TRACE = "ChairSummon.Trace.BlockTrace";

	private const string PERF_TAG_BLOCK_OBJECT = "ChairSummon.Trace.BlockObject";

	private const string PERF_TAG_BLOCK_PROFILE = "ChairSummon.Trace.BlockProfile";

	[StaticVariableRuleIgnore]
	private static readonly (int, int)[] FivePointSigns = new (int, int)[5]
	{
		(0, 0),
		(1, 1),
		(1, -1),
		(-1, 1),
		(-1, -1)
	};

	private UTraceLineElement? DownRayLineElement;

	private UTraceBoxElement? ObjectTypeBoxElement;

	private UTraceBoxElement? TraceTypeBoxElement;

	private UTraceLineElement? WaterLineElement;

	[StaticVariableRuleIgnore]
	public static bool DebugDraw { get; set; }

	[StaticVariableRuleIgnore]
	public static float DebugDrawDuration { get; private set; }

	public static void SetDebugDraw(bool enable, float duration = 5f)
	{
		DebugDraw = enable;
		DebugDrawDuration = (enable ? duration : 0f);
	}

	public IChairSummonResult Evaluate(Entity chairEntity, ChairFollowerConfig chairConfig)
	{
		FKuroPerfSightHelper.BeginExtTag("ChairSummon.Evaluate");
		IChairSummonResult result = EvaluateInternal(chairEntity, chairConfig);
		FKuroPerfSightHelper.EndExtTag("ChairSummon.Evaluate");
		return result;
	}

	public string? EvaluateTickGroundCheck(Entity chairEntity, ChairFollowerConfig chairConfig)
	{
		WorldEntity? worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		CharacterActorComponent characterActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterActorComponent>() : null);
		CharacterMoveComponent characterMoveComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterMoveComponent>() : null);
		BaseActorComponent component = chairEntity.GetComponent<BaseActorComponent>();
		AActor val = component?.Owner;
		if (characterActorComponent == null || characterMoveComponent == null || component == null || val == null)
		{
			return "缺少玩家或椅子的组件(ActorComponent/MoveComponent)";
		}
		Vector val2 = Vector.Create((IVector)(object)characterMoveComponent.GravityUp);
		Vector val3 = Vector.Create((IVector)(object)component.ActorLocationProxy);
		Vector val4 = Vector.Create((IVector)(object)val2);
		val4.MultiplyEqual((double)chairConfig.SummonHeightOffset);
		val3.SubtractionEqual(val4);
		float yaw = component.ActorRotationProxy.Yaw;
		IChairSummonResult result = CreateSummonResult();
		FillDownRayGeometry(result, yaw, val3, val2, chairConfig);
		Vector centerHitLocation;
		return CheckGroundByDownRays(characterActorComponent, chairEntity, val2, chairConfig, result, checkGroundMobility: false, out centerHitLocation);
	}

	private IChairSummonResult EvaluateInternal(Entity chairEntity, ChairFollowerConfig chairConfig)
	{
		WorldEntity? worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		CharacterActorComponent characterActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterActorComponent>() : null);
		CharacterMoveComponent characterMoveComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterMoveComponent>() : null);
		AActor val = chairEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (characterActorComponent == null || characterMoveComponent == null || val == null)
		{
			IChairSummonResult chairSummonResult = CreateSummonResult();
			chairSummonResult.FailReason = "缺少玩家或椅子的组件(ActorComponent/MoveComponent)";
			return chairSummonResult;
		}
		Vector gravityUp = Vector.Create((IVector)(object)characterMoveComponent.GravityUp);
		return EvaluateAtPlayerLocation(chairEntity, characterActorComponent, gravityUp, chairConfig);
	}

	private IChairSummonResult EvaluateAtPlayerLocation(Entity chairEntity, CharacterActorComponent playerActorComp, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		IChairSummonResult chairSummonResult = CreateSummonResult();
		chairSummonResult.Yaw = playerActorComp.ActorRotationProxy.Yaw - chairConfig.ChairFrontYawOffset;
		Vector targetLoc = Vector.Create((IVector)(object)playerActorComp.ActorLocationProxy);
		Vector val = Vector.Create((IVector)(object)playerActorComp.FloorLocation);
		FillDownRayGeometry(chairSummonResult, chairSummonResult.Yaw, val, gravityUp, chairConfig);
		string text = CheckGroundByDownRays(playerActorComp, chairEntity, gravityUp, chairConfig, chairSummonResult, chairConfig.CheckGroundMobility, out Vector centerHitLocation);
		if (text != null)
		{
			chairSummonResult.FailReason = text;
			return chairSummonResult;
		}
		Vector val2 = Vector.Create((IVector)(object)centerHitLocation);
		val2.SubtractionEqual(val);
		float num = (float)val2.DotProduct(gravityUp);
		if (num > chairConfig.MaxSummonHeightUp)
		{
			chairSummonResult.FailReason = "落点比玩家高出过多(防坐下卡点)";
			return chairSummonResult;
		}
		if (num < 0f - chairConfig.MaxSummonHeightDown)
		{
			chairSummonResult.FailReason = "落点比玩家低出过多(悬崖下/深坑)";
			return chairSummonResult;
		}
		string text2 = CheckWaterDepth(playerActorComp, chairEntity, targetLoc, centerHitLocation, gravityUp, chairConfig);
		if (text2 != null)
		{
			chairSummonResult.FailReason = text2;
			return chairSummonResult;
		}
		if (IsTraceTypeBoxBlocked(playerActorComp, chairEntity, centerHitLocation, gravityUp, chairConfig))
		{
			chairSummonResult.FailReason = "椅子占用空间被阻挡(TraceType)";
			return chairSummonResult;
		}
		if (IsObjectTypeBoxBlocked(playerActorComp, chairEntity, centerHitLocation, gravityUp, chairConfig))
		{
			chairSummonResult.FailReason = "椅子占用空间被阻挡(ObjectType)";
			return chairSummonResult;
		}
		if (IsProfileBoxBlocked(playerActorComp, chairEntity, centerHitLocation, gravityUp, chairConfig))
		{
			chairSummonResult.FailReason = "椅子占用空间被阻挡(Profile)";
			return chairSummonResult;
		}
		Vector val3 = Vector.Create((IVector)(object)centerHitLocation);
		Vector val4 = Vector.Create((IVector)(object)gravityUp);
		val4.MultiplyEqual((double)chairConfig.SummonHeightOffset);
		val3.AdditionEqual(val4);
		chairSummonResult.FinalLocation.Set(val3.X, val3.Y, val3.Z);
		chairSummonResult.Success = true;
		return chairSummonResult;
	}

	private string? CheckWaterDepth(CharacterActorComponent playerActorComp, Entity chairEntity, Vector targetLoc, Vector realGround, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0064: Expected Obj, but got Unknown
		if (chairConfig.MaxWaterDepth <= 0f)
		{
			Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[ChairSummonEvaluator] MaxWaterDepth 小于等于 0,跳过水深检测", new ReadOnlySpan<(string, object)>(("MaxWaterDepth", (object)chairConfig.MaxWaterDepth)));
			return null;
		}
		FKuroPerfSightHelper.BeginExtTag("ChairSummon.Trace.Water");
		UTraceLineElement obj = WaterLineElement;
		if (obj == null)
		{
			UTraceLineElement val = new UTraceLineElement();
			UTraceLineElement val2 = val;
			WaterLineElement = val;
			obj = val2;
		}
		UTraceLineElement val3 = obj;
		((UTraceBaseElement)val3).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val3).bIsSingle = true;
		((UTraceBaseElement)val3).bIgnoreSelf = true;
		((UTraceBaseElement)val3).bIsProfile = false;
		((UTraceBaseElement)val3).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		ApplyDebugDrawSettings((UTraceBaseElement?)(object)val3);
		((UTraceBaseElement)val3).ActorsToIgnore.Empty(true);
		((UTraceBaseElement)val3).ActorsToIgnore.Add((AActor)(object)playerActorComp.Actor);
		List<AActor> list = CollectChairIgnoreActors(chairEntity);
		for (int i = 0; i < list.Count; i++)
		{
			((UTraceBaseElement)val3).ActorsToIgnore.Add(list[i]);
		}
		Vector val4 = Vector.Create((IVector)(object)gravityUp);
		val4.MultiplyEqual((double)playerActorComp.ScaledHalfHeight);
		val4.AdditionEqual(targetLoc);
		Vector val5 = Vector.Create((IVector)(object)gravityUp);
		val5.MultiplyEqual(-1.0);
		val5.AdditionEqual(realGround);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)val3, (IVector)(object)val4);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)val3, (IVector)(object)val5);
		bool flag = TraceElementCommon.Instance.LineTrace(val3, "ChairSummon.Water");
		UKuroHitResult hitResult = ((UTraceBaseElement)val3).HitResult;
		string result = null;
		if (flag && hitResult != null && hitResult.bBlockingHit)
		{
			Vector val6 = Vector.Create();
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)val6);
			val6.SubtractionEqual(realGround);
			if (val6.DotProduct(gravityUp) > (double)chairConfig.MaxWaterDepth)
			{
				result = "水深超过椅子召唤上限";
			}
		}
		((UTraceBaseElement)val3).ClearCacheData(true);
		FKuroPerfSightHelper.EndExtTag("ChairSummon.Trace.Water");
		return result;
	}

	private static IChairSummonResult CreateSummonResult()
	{
		return new ChairSummonResult
		{
			Success = false,
			FailReason = "",
			FinalLocation = Vector.Create(),
			Yaw = 0f,
			DownRayLines = new List<(Vector, Vector)>()
		};
	}

	private static Vector ComputeBoxCenter(Vector realGround, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		Vector val = Vector.Create((IVector)(object)gravityUp);
		val.MultiplyEqual((double)(chairConfig.SummonHeightOffset + chairConfig.BoxCenterOffsetZ));
		val.AdditionEqual(realGround);
		return val;
	}

	private static void FillDownRayGeometry(IChairSummonResult result, float chairYaw, Vector groundRef, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		double num = (double)chairYaw * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		Vector val = Vector.Create(num2, num3, 0.0);
		Vector val2 = Vector.Create(0.0 - num3, num2, 0.0);
		float num4 = chairConfig.SummonHeightOffset + chairConfig.BoxCenterOffsetZ + chairConfig.BoxHalfSizeZ;
		float groundProbeDepth = chairConfig.GroundProbeDepth;
		(int, int)[] fivePointSigns = FivePointSigns;
		result.DownRayLines.Clear();
		(int, int)[] array = fivePointSigns;
		for (int i = 0; i < array.Length; i++)
		{
			(int, int) tuple = array[i];
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			Vector val3 = Vector.Create((IVector)(object)groundRef);
			if (item != 0 || item2 != 0)
			{
				Vector val4 = Vector.Create((IVector)(object)val);
				val4.MultiplyEqual((double)((float)item * chairConfig.BoxHalfSizeX));
				Vector val5 = Vector.Create((IVector)(object)val2);
				val5.MultiplyEqual((double)((float)item2 * chairConfig.BoxHalfSizeY));
				val3.AdditionEqual(val4);
				val3.AdditionEqual(val5);
			}
			Vector val6 = Vector.Create((IVector)(object)gravityUp);
			val6.MultiplyEqual((double)num4);
			val6.AdditionEqual(val3);
			Vector val7 = Vector.Create((IVector)(object)gravityUp);
			val7.MultiplyEqual((double)(0f - groundProbeDepth));
			val7.AdditionEqual(val3);
			result.DownRayLines.Add((val6, val7));
		}
	}

	private string? CheckGroundByDownRays(CharacterActorComponent playerActorComp, Entity chairEntity, Vector gravityUp, ChairFollowerConfig chairConfig, IChairSummonResult result, bool checkGroundMobility, out Vector centerHitLocation)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0022: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		FKuroPerfSightHelper.BeginExtTag("ChairSummon.Trace.DownRay");
		UTraceLineElement obj = DownRayLineElement;
		if (obj == null)
		{
			UTraceLineElement val = new UTraceLineElement();
			UTraceLineElement val2 = val;
			DownRayLineElement = val;
			obj = val2;
		}
		UTraceLineElement val3 = obj;
		((UTraceBaseElement)val3).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val3).bIsSingle = true;
		((UTraceBaseElement)val3).bIgnoreSelf = true;
		((UTraceBaseElement)val3).bIsProfile = false;
		((UTraceBaseElement)val3).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		ApplyDebugDrawSettings((UTraceBaseElement?)(object)val3);
		List<AActor> list = CollectChairIgnoreActors(chairEntity);
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		string text = null;
		centerHitLocation = Vector.Create();
		List<(Vector, Vector)> downRayLines = result.DownRayLines;
		for (int i = 0; i < downRayLines.Count; i++)
		{
			var (val4, val5) = downRayLines[i];
			((UTraceBaseElement)val3).ActorsToIgnore.Empty(true);
			((UTraceBaseElement)val3).ActorsToIgnore.Add((AActor)(object)playerActorComp.Actor);
			foreach (AActor item in list)
			{
				((UTraceBaseElement)val3).ActorsToIgnore.Add(item);
			}
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)val3, (IVector)(object)val4);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)val3, (IVector)(object)val5);
			bool flag = TraceElementCommon.Instance.LineTrace(val3, "ChairSummon.DownRay");
			UKuroHitResult hitResult = ((UTraceBaseElement)val3).HitResult;
			if (!flag || hitResult == null || !hitResult.bBlockingHit)
			{
				((UTraceBaseElement)val3).ClearCacheData(true);
				text = "向下五点射线: 存在未命中地面的点(悬空)";
				break;
			}
			if (checkGroundMobility)
			{
				UPrimitiveComponent val6 = ((hitResult != null) ? hitResult.Components.Get(0).Get() : null);
				if (val6 != null && ((USceneComponent)val6).Mobility == TEnumAsByte<EComponentMobility>.op_Implicit((EComponentMobility)2))
				{
					((UTraceBaseElement)val3).ClearCacheData(true);
					text = "向下五点射线: 地面为可移动物体(Movable)";
					break;
				}
			}
			Vector val7 = Vector.Create();
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)val7);
			if (i == 0)
			{
				centerHitLocation.Set(val7.X, val7.Y, val7.Z);
			}
			float num3 = (float)val7.DotProduct(gravityUp);
			if (num3 < num)
			{
				num = num3;
			}
			if (num3 > num2)
			{
				num2 = num3;
			}
			((UTraceBaseElement)val3).ClearCacheData(false);
		}
		if (text == null && num2 - num > chairConfig.GroundFlatTolerance)
		{
			text = "向下五点射线: 地面不平整(五点高度差过大)";
		}
		((UTraceBaseElement)val3).ClearCacheData(true);
		FKuroPerfSightHelper.EndExtTag("ChairSummon.Trace.DownRay");
		return text;
	}

	private static List<AActor> CollectChairIgnoreActors(Entity chairEntity)
	{
		List<AActor> list = new List<AActor>();
		AActor val = chairEntity.GetComponent<BaseActorComponent>()?.Owner;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			list.Add(val);
		}
		TArray<AActor> val2 = chairEntity.GetComponent<SceneItemActorComponent>()?.GetAllActorsInSceneInteractionLevel();
		if (val2 == null)
		{
			return list;
		}
		for (int i = 0; i < val2.Num(); i++)
		{
			AActor val3 = val2.Get(i);
			if (val3 != null && ((UnrealObject)val3).IsValid())
			{
				list.Add(val3);
			}
		}
		return list;
	}

	private bool IsTraceTypeBoxBlocked(CharacterActorComponent playerActorComp, Entity chairEntity, Vector realGround, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002c: Expected Obj, but got Unknown
		if (!chairConfig.EnableBlockTraceCheck)
		{
			return false;
		}
		FKuroPerfSightHelper.BeginExtTag("ChairSummon.Trace.BlockTrace");
		UTraceBoxElement obj = TraceTypeBoxElement;
		if (obj == null)
		{
			UTraceBoxElement val = new UTraceBoxElement();
			UTraceBoxElement val2 = val;
			TraceTypeBoxElement = val;
			obj = val2;
		}
		UTraceBoxElement val3 = obj;
		((UTraceBaseElement)val3).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val3).bIsSingle = true;
		((UTraceBaseElement)val3).bIgnoreSelf = true;
		((UTraceBaseElement)val3).bIsProfile = false;
		((UTraceBaseElement)val3).bTraceComplex = false;
		((UTraceBaseElement)val3).SetTraceTypeQuery(chairConfig.BlockCheckTraceType);
		ApplyDebugDrawSettings((UTraceBaseElement?)(object)val3);
		try
		{
			ConfigureBlockBoxElement(val3, playerActorComp, chairEntity, realGround, gravityUp, chairConfig);
			return HasBlockingActor(val3, (AActor)(object)playerActorComp.Actor, chairEntity, "ChairSummon.BlockTraceBox");
		}
		finally
		{
			((UTraceBaseElement)val3).ClearCacheData(true);
			FKuroPerfSightHelper.EndExtTag("ChairSummon.Trace.BlockTrace");
		}
	}

	private bool IsObjectTypeBoxBlocked(CharacterActorComponent playerActorComp, Entity chairEntity, Vector realGround, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		//IL_0054: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (!chairConfig.EnableBlockObjectCheck)
		{
			return false;
		}
		if (chairConfig.BlockCheckObjectTypes.Length == 0)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)80, "[ChairSummonEvaluator] 已开启ObjectType检测,但BlockCheckObjectTypes为空", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		FKuroPerfSightHelper.BeginExtTag("ChairSummon.Trace.BlockObject");
		UTraceBoxElement obj = ObjectTypeBoxElement;
		if (obj == null)
		{
			UTraceBoxElement val = new UTraceBoxElement();
			UTraceBoxElement val2 = val;
			ObjectTypeBoxElement = val;
			obj = val2;
		}
		UTraceBoxElement val3 = obj;
		((UTraceBaseElement)val3).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)val3).bIsSingle = true;
		((UTraceBaseElement)val3).bIgnoreSelf = true;
		((UTraceBaseElement)val3).bIsProfile = false;
		((UTraceBaseElement)val3).bTraceComplex = false;
		TArray<TEnumAsByte<EObjectTypeQuery>> val4 = new TArray<TEnumAsByte<EObjectTypeQuery>>();
		EObjectTypeQuery[] blockCheckObjectTypes = chairConfig.BlockCheckObjectTypes;
		foreach (EObjectTypeQuery val5 in blockCheckObjectTypes)
		{
			val4.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(val5));
		}
		((UTraceBaseElement)val3).SetObjectTypesQuery(ref val4);
		ApplyDebugDrawSettings((UTraceBaseElement?)(object)val3);
		try
		{
			ConfigureBlockBoxElement(val3, playerActorComp, chairEntity, realGround, gravityUp, chairConfig);
			return HasBlockingActor(val3, (AActor)(object)playerActorComp.Actor, chairEntity, "ChairSummon.BlockObjectBox");
		}
		finally
		{
			((UTraceBaseElement)val3).ClearCacheData(true);
			FKuroPerfSightHelper.EndExtTag("ChairSummon.Trace.BlockObject");
		}
	}

	private bool IsProfileBoxBlocked(CharacterActorComponent playerActorComp, Entity chairEntity, Vector realGround, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (!chairConfig.EnableBlockProfileCheck)
		{
			return false;
		}
		FKuroPerfSightHelper.BeginExtTag("ChairSummon.Trace.BlockProfile");
		try
		{
			Vector val = ComputeBoxCenter(realGround, gravityUp, chairConfig);
			float num = playerActorComp.ActorRotationProxy.Yaw - chairConfig.ChairFrontYawOffset;
			TArray<AActor> val2 = new TArray<AActor>();
			val2.Add((AActor)(object)playerActorComp.Actor);
			foreach (AActor item in CollectChairIgnoreActors(chairEntity))
			{
				val2.Add(item);
			}
			return OverlapTestUtils.BoxOverlapAnyTestByProfile((UObject)(object)GlobalData.World, (IVector)(object)val, new FVector(chairConfig.BoxHalfSizeX, chairConfig.BoxHalfSizeY, chairConfig.BoxHalfSizeZ), Rotator.Create(0f, num, 0f).ToUeRotator(), chairConfig.BlockCheckProfileName, false, val2, "ChairSummon.BlockProfileBox");
		}
		finally
		{
			FKuroPerfSightHelper.EndExtTag("ChairSummon.Trace.BlockProfile");
		}
	}

	private static void ConfigureBlockBoxElement(UTraceBoxElement element, CharacterActorComponent playerActorComp, Entity chairEntity, Vector realGround, Vector gravityUp, ChairFollowerConfig chairConfig)
	{
		Vector val = ComputeBoxCenter(realGround, gravityUp, chairConfig);
		((UTraceBaseElement)element).ActorsToIgnore.Empty(true);
		((UTraceBaseElement)element).ActorsToIgnore.Add((AActor)(object)playerActorComp.Actor);
		List<AActor> list = CollectChairIgnoreActors(chairEntity);
		for (int i = 0; i < list.Count; i++)
		{
			((UTraceBaseElement)element).ActorsToIgnore.Add(list[i]);
		}
		element.HalfSizeX = chairConfig.BoxHalfSizeX;
		element.HalfSizeY = chairConfig.BoxHalfSizeY;
		element.HalfSizeZ = chairConfig.BoxHalfSizeZ;
		Vector val2 = Vector.Create((IVector)(object)gravityUp);
		val2.MultiplyEqual(0.5);
		Vector val3 = Vector.Create((IVector)(object)val);
		val3.AdditionEqual(val2);
		Vector val4 = Vector.Create((IVector)(object)val);
		val4.SubtractionEqual(val2);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)element, (IVector)(object)val3);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)element, (IVector)(object)val4);
		float num = playerActorComp.ActorRotationProxy.Yaw - chairConfig.ChairFrontYawOffset;
		TraceElementCommon.Instance.SetBoxOrientation(element, (IRotator)(object)Rotator.Create(0f, num, 0f));
	}

	private static bool HasBlockingActor(UTraceBoxElement element, AActor playerActor, Entity chairEntity, string traceKey)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = TraceElementCommon.Instance.BoxTrace(element, traceKey);
		UKuroHitResult hitResult = ((UTraceBaseElement)element).HitResult;
		if (!flag || hitResult == null || !hitResult.bBlockingHit)
		{
			return false;
		}
		int hitCount = hitResult.GetHitCount();
		List<AActor> list = CollectChairIgnoreActors(chairEntity);
		bool result = false;
		for (int i = 0; i < hitCount; i++)
		{
			AActor val = hitResult.Actors.Get(i).Get();
			if (val != null && val != playerActor && !list.Contains(val))
			{
				result = true;
				if (!DebugDraw)
				{
					break;
				}
				LogHitActorCollisionResponses(traceKey, hitResult, i);
			}
		}
		return result;
	}

	private static void LogHitActorCollisionResponses(string traceKey, UKuroHitResult hitResult, int hitIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected I4, but got Unknown
		AActor val = hitResult.Actors.Get(hitIndex).Get();
		UPrimitiveComponent val2 = hitResult.Components.Get(hitIndex).Get();
		if (val == null || val2 == null)
		{
			return;
		}
		int num = hitResult.ItemArray.Get(hitIndex);
		FBodyInstance bodyInstance = UKuroCollisionLibrary.GetBodyInstance(hitResult, hitIndex);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		for (int i = 0; i < 33; i++)
		{
			ECollisionChannel val3 = (ECollisionChannel)i;
			string item = Enum.GetName<ECollisionChannel>(val3) ?? i.ToString();
			ECollisionResponse val4 = TEnumAsByte<ECollisionResponse>.op_Implicit(UKuroCollisionLibrary.GetCollisionResponseToChannel(val2, val3, num));
			switch ((int)val4)
			{
			case 2:
				list.Add(item);
				break;
			case 1:
				list2.Add(item);
				break;
			case 0:
				list3.Add(item);
				break;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray12<(string, object)> buffer = default;
		buffer[0] = ("TraceKey", traceKey);
		buffer[1] = ("Actor", val);
		buffer[2] = ("ActorName", ((UnrealUObject)val).GetName());
		ref(string, object) reference = ref buffer[3];
		UClassStackOnlyPtr val5 = ((UnrealUObject)val).GetClass();
		reference = ("ActorClass", val5.GetName());
		buffer[4] = ("Component", val2);
		buffer[5] = ("ComponentName", ((UnrealUObject)val2).GetName());
		buffer[6] = ("HitItem", num);
		buffer[7] = ("CollisionEnabled", bodyInstance.CollisionEnabled);
		buffer[8] = ("CollisionObjectType", bodyInstance.ObjectType);
		buffer[9] = ("BlockChannels", string.Join(",", list));
		buffer[10] = ("OverlapChannels", string.Join(",", list2));
		buffer[11] = ("IgnoreChannels", string.Join(",", list3));
		instance.Info((ELogModule)74, (ELogAuthor)80, "[ChairSummonEvaluator] 椅子占用空间检测命中Actor", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void StopDebugDraw()
	{
		UTraceLineElement? waterLineElement = WaterLineElement;
		if (waterLineElement != null)
		{
			((UTraceBaseElement)waterLineElement).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		UTraceLineElement? downRayLineElement = DownRayLineElement;
		if (downRayLineElement != null)
		{
			((UTraceBaseElement)downRayLineElement).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		UTraceBoxElement? traceTypeBoxElement = TraceTypeBoxElement;
		if (traceTypeBoxElement != null)
		{
			((UTraceBaseElement)traceTypeBoxElement).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		UTraceBoxElement? objectTypeBoxElement = ObjectTypeBoxElement;
		if (objectTypeBoxElement != null)
		{
			((UTraceBaseElement)objectTypeBoxElement).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
	}

	private static void ApplyDebugDrawSettings(UTraceBaseElement? element)
	{
		if (element != null)
		{
			if (!DebugDraw)
			{
				element.SetDrawDebugTrace((EDrawDebugTrace)0);
				return;
			}
			if (DebugDrawDuration < 0f)
			{
				element.SetDrawDebugTrace((EDrawDebugTrace)3);
				return;
			}
			element.DrawTime = DebugDrawDuration;
			element.SetDrawDebugTrace((EDrawDebugTrace)2);
		}
	}

	public void Dispose()
	{
		StopDebugDraw();
		UTraceLineElement? waterLineElement = WaterLineElement;
		if (waterLineElement != null)
		{
			((UTraceBaseElement)waterLineElement).Dispose();
		}
		WaterLineElement = null;
		UTraceLineElement? downRayLineElement = DownRayLineElement;
		if (downRayLineElement != null)
		{
			((UTraceBaseElement)downRayLineElement).Dispose();
		}
		DownRayLineElement = null;
		UTraceBoxElement? traceTypeBoxElement = TraceTypeBoxElement;
		if (traceTypeBoxElement != null)
		{
			((UTraceBaseElement)traceTypeBoxElement).Dispose();
		}
		TraceTypeBoxElement = null;
		UTraceBoxElement? objectTypeBoxElement = ObjectTypeBoxElement;
		if (objectTypeBoxElement != null)
		{
			((UTraceBaseElement)objectTypeBoxElement).Dispose();
		}
		ObjectTypeBoxElement = null;
	}
}
