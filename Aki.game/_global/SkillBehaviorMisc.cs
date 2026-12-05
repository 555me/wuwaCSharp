using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class SkillBehaviorMisc : IStaticVariableResetter
{
	private enum ETraceType
	{
		Static,
		Water
	}

	[StaticVariableRuleIgnore]
	public static readonly int[] Angles;

	public static Dictionary<Skill, List<EndSkillBehaviorParam>> ParamMap;

	public const string CONTEXT = "SkillBehaviorAction.SetLocation";

	private const float DELTA_HEIGHT = 2500f;

	private const float WATER_DETECT_HEIGHT = 500f;

	private static UTraceLineElement? _lineTraceStatic;

	private static UTraceLineElement? _lineTraceWater;

	static SkillBehaviorMisc()
	{
		Angles = new int[4] { 0, 270, 90, 180 };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static List<EndSkillBehaviorParam> GetEndSkillBehaviorParamList(Skill skill)
	{
		if (!ParamMap.ContainsKey(skill))
		{
			ParamMap.Add(skill, new List<EndSkillBehaviorParam>());
		}
		return ParamMap[skill];
	}

	public static (FVectorDouble, FVectorDouble) GetLocationAndDirection(AActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return (actor.D_K2_GetActorLocation(), actor.D_GetActorForwardVector());
	}

	private static void SetupLineTrace(UTraceLineElement lineTrace, FLinearColor traceColor, FLinearColor hitColor, object queryType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		((UTraceBaseElement)lineTrace).bIsSingle = true;
		((UTraceBaseElement)lineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)lineTrace).DrawTime = 5f;
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)lineTrace, traceColor);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)lineTrace, hitColor);
		if (queryType is Array array)
		{
			for (int i = 0; i < array.Length; i++)
			{
				((UTraceBaseElement)lineTrace).AddObjectTypeQuery((EObjectTypeQuery)array.GetValue(i));
			}
		}
		else
		{
			((UTraceBaseElement)lineTrace).SetTraceTypeQuery((ETraceTypeQuery)queryType);
		}
	}

	private static UTraceLineElement GetLineTrace(AActor myActor, bool draw, ETraceType type)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected I4, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		UTraceLineElement val = null;
		switch (type)
		{
		case ETraceType.Static:
			if (_lineTraceStatic == null)
			{
				_lineTraceStatic = new UTraceLineElement();
				SetupLineTrace(_lineTraceStatic, ColorUtils.LinearGreen, ColorUtils.LinearRed, new EObjectTypeQuery[2]
				{
					(EObjectTypeQuery)(int)KuroObjectTypeQuery.WorldStatic,
					(EObjectTypeQuery)(int)KuroObjectTypeQuery.WorldStaticIgnoreBullet
				});
			}
			val = _lineTraceStatic;
			break;
		case ETraceType.Water:
			if (_lineTraceWater == null)
			{
				_lineTraceWater = new UTraceLineElement();
				SetupLineTrace(_lineTraceWater, ColorUtils.LinearBlue, ColorUtils.LinearYellow, KuroTraceTypeQuery.Water);
			}
			val = _lineTraceWater;
			break;
		}
		if (draw)
		{
			((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)2);
		}
		else
		{
			((UTraceBaseElement)val).SetDrawDebugTrace((EDrawDebugTrace)0);
		}
		((UTraceBaseElement)val).WorldContextObject = (UObject)(object)myActor;
		((UTraceBaseElement)val).ClearCacheData(false);
		return val;
	}

	private static void Backward(float distance, Vector start, Vector end, Vector @out)
	{
		Vector val = Vector.Create();
		end.Subtraction(start, val);
		val.Normalize(9.99999993922529E-09);
		val.Multiply((double)distance, val);
		@out.Subtraction(val, @out);
	}

	public static (UKuroHitResult?, Vector)? TraceWall(CharacterActorComponent myActorComp, Vector start, Vector end, bool draw)
	{
		UTraceLineElement lineTrace = GetLineTrace((AActor)(object)myActorComp.Actor, draw, ETraceType.Static);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)end);
		bool flag = TraceElementCommon.Instance.LineTrace(lineTrace, "SkillBehaviorAction.SetLocation.traceWall");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)end);
			if (start.Equals(end, 9.999999747378752E-05))
			{
				return null;
			}
			Backward(myActorComp.ScaledRadius, start, end, end);
			return (hitResult, end);
		}
		return (null, end);
	}

	private static (bool, Vector?) TraceWater(CharacterActorComponent myActorComp, Vector start, Vector end, bool draw)
	{
		UTraceLineElement lineTrace = GetLineTrace((AActor)(object)myActorComp.Actor, draw, ETraceType.Water);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)end);
		bool flag = TraceElementCommon.Instance.LineTrace(lineTrace, "SkillBehaviorAction.SetLocation.traceWater");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			Vector val = Vector.Create();
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)val);
			return (true, val);
		}
		return (false, null);
	}

	public static (bool, Vector?) TraceGroundWithGravity(CharacterActorComponent myActorComp, Vector start, bool draw, float traceHeight = 2500f)
	{
		CharacterMoveComponent component = ((EntityComponent)myActorComp).Entity.GetComponent<CharacterMoveComponent>();
		CharacterSwimComponent component2 = ((EntityComponent)myActorComp).Entity.GetComponent<CharacterSwimComponent>();
		Vector val = Vector.Create();
		Vector val2 = val;
		component.GravityUp.Multiply((double)traceHeight, val2);
		start.Subtraction(val2, val);
		UTraceLineElement lineTrace = GetLineTrace((AActor)(object)myActorComp.Actor, draw, ETraceType.Static);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)val);
		bool flag = TraceElementCommon.Instance.LineTrace(lineTrace, "SkillBehaviorAction.SetLocation.traceGround");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		if (flag && hitResult.bBlockingHit)
		{
			Vector val3 = Vector.Create();
			Vector val4 = Vector.Create();
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)val3);
			component.GravityUp.Multiply((double)myActorComp.ScaledHalfHeight, val2);
			start.Addition(val2, val4);
			(bool, Vector) tuple = TraceWater(myActorComp, val4, val3, draw);
			if (tuple.Item1 && tuple.Item2.Subtraction(val3, val4).DotProduct(component.GravityUp) >= (double)(myActorComp.ScaledHalfHeight * 2f) * 0.7)
			{
				return (false, null);
			}
			if (component2 != null)
			{
				Vector val5 = Vector.Create();
				start.Addition(val2, val5);
				Vector val6 = Vector.Create();
				component.GravityUp.Multiply(500.0, val6);
				val6.AdditionEqual(val5);
				if (TraceWater(myActorComp, val6, val5, draw).Item1)
				{
					return (false, null);
				}
			}
			val3.AdditionEqual(val2);
			return (true, val3);
		}
		return (false, null);
	}

	public static bool Compare(ESkillBehaviorComparisonLogic logic, float lValue, float rValue, float lRange, float rRange)
	{
		switch (logic)
		{
		case ESkillBehaviorComparisonLogic.Greater:
			return lValue > rValue;
		case ESkillBehaviorComparisonLogic.GreaterEqual:
			return lValue >= rValue;
		case ESkillBehaviorComparisonLogic.Equal:
			return lValue == rValue;
		case ESkillBehaviorComparisonLogic.Less:
			return lValue < rValue;
		case ESkillBehaviorComparisonLogic.LessEqual:
			return lValue <= rValue;
		case ESkillBehaviorComparisonLogic.Range:
			if (lValue >= lRange)
			{
				return lValue <= rRange;
			}
			return false;
		default:
			return false;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ParamMap = new Dictionary<Skill, List<EndSkillBehaviorParam>>();
	}

	public static void ResetStaticDefaultValue()
	{
		ParamMap = null;
		_lineTraceStatic = null;
		_lineTraceWater = null;
	}
}
