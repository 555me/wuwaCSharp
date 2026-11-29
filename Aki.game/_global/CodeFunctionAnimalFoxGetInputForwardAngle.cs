using System;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class CodeFunctionAnimalFoxGetInputForwardAngle(SpecialSkillBase specialSkill) : CodeFunctionBase<SpecialSkillBase>(specialSkill)
{
	public static readonly string FunctionName = "AnimalFox.GetInputForwardAngle";

	private const string ANGLE_RESULT = "Angle";

	private const string INPUT_ANGLE_RESULT = "InputAngle";

	private const string RAW_ANGLE_RESULT = "RawAngle";

	private const float INTERP_SPEED_DECREASE = 8f;

	private const float SMOOTHED_ANGLE_DEAD_ZONE = 0.01f;

	private const float MIN_SPEED_FOR_TURN = 10f;

	private const float FRONT_ANGULAR_SPEED = 90f;

	private const float FRONT_ANGULAR_SPEED_DECREASE = 240f;

	private const float FRONT_ANGLE_SCALE = 0.3f;

	private const float SATURATION_ANGLE_DEG = 45f;

	private const float MAX_FRAME_TIME = 0.08f;

	private const float PATH_LINE_MIN_INPUT_COS = 0.707f;

	private const bool DEBUG_DRAW = false;

	private float SmoothedAngle;

	private float TurnAngle;

	private readonly Vector PathLineInputDirection = Vector.Create();

	private FVectorDouble DebugJointPt = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble DebugForwardEndPt = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble DebugInputEndPt = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble DebugFrontHalfEndPt = new FVectorDouble(0.0, 0.0, 0.0);

	public override FKuroCodeFunctionResult Execute(FKuroCodeFunctionPayload payload)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		CharacterActorComponent component = ownerEntity.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return GetDefaultFailureResult("CharacterActorComponent not found");
		}
		BaseMoveComponent? moveComp = component.MoveComp;
		if (moveComp != null && moveComp.MoveController.IsMoving())
		{
			return GetDefaultFailureResult("处于非玩家控制的移动中");
		}
		Vector inputDirectProxy = component.InputDirectProxy;
		CharacterInputComponent component2 = ownerEntity.GetComponent<CharacterInputComponent>();
		Vector val = (Vector)((component2 != null) ? ((object)component2.GetWorldMoveDirectionCache()) : ((object)inputDirectProxy));
		CharacterSplineMoveComponent component3 = ownerEntity.GetComponent<CharacterSplineMoveComponent>();
		SplineMoveParams? splineMoveParams = component3?.CurrentSplineMoveParams;
		Vector val2 = component3?.SplineDirection ?? Vector.ZeroVectorProxy;
		bool flag = splineMoveParams?.OnlyForward ?? false;
		bool flag2 = flag && component3 != null && (int)component3.CurrentSplineMoveType == 0;
		if (flag2 && component2 != null && component2.TryGetManualWorldMoveDirection(PathLineInputDirection))
		{
			val = PathLineInputDirection;
		}
		bool flag3;
		if (component2 == null)
		{
			flag3 = !inputDirectProxy.IsNearlyZero(9.999999747378752E-05);
		}
		else
		{
			flag3 = (component.IsAutonomousProxy ? (!component2.GetMoveVectorCache().IsNearlyZero(9.999999747378752E-05)) : (!val.IsNearlyZero(9.999999747378752E-05)));
		}
		bool flag4 = flag2 && (val2.IsNearlyZero(9.999999747378752E-05) || val.DotProduct(val2) < 0.7070000171661377);
		Vector val3 = val;
		if ((!flag3 || val.IsNearlyZero(9.999999747378752E-05)) | flag4)
		{
			val3 = Vector.ZeroVectorProxy;
		}
		else if (flag2)
		{
			val3 = val2;
		}
		else if (flag)
		{
			val3 = inputDirectProxy;
		}
		bool num = flag3 && !val.IsNearlyZero(9.999999747378752E-05) && !flag;
		float num2 = Math.Min(0.08f, Time.Instance.DeltaTimeSeconds);
		Vector actorForwardProxy = component.ActorForwardProxy;
		float num3 = (float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)actorForwardProxy, (IVector)(object)val, (IVector)(object)Vector.UpVectorProxy);
		float num4 = (num ? (num3 / 180f) : 0f);
		if (!num)
		{
			SmoothedAngle = 0f;
		}
		else
		{
			SmoothedAngle = ((Math.Abs(num4) > Math.Abs(SmoothedAngle)) ? num4 : ((float)MathUtils.Instance.InterpTo((double)SmoothedAngle, (double)num4, (double)num2, 8.0)));
		}
		if (Math.Abs(SmoothedAngle) < 0.01f)
		{
			SmoothedAngle = 0f;
		}
		if ((component.MoveComp?.Speed ?? 0f) < 10f)
		{
			TurnAngle = MathUtils.Instance.InterpConstantTo(TurnAngle, 0f, num2, 90f);
		}
		else
		{
			Vector val4 = (val3.IsNearlyZero(9.999999747378752E-05) ? actorForwardProxy : val3);
			float num5 = (float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)actorForwardProxy, (IVector)(object)val4, (IVector)(object)Vector.UpVectorProxy) * 0.3f;
			if (Math.Abs(num5) <= Math.Abs(TurnAngle))
			{
				TurnAngle = MathUtils.Instance.InterpConstantTo(TurnAngle, num5, num2, 240f);
			}
			else
			{
				TurnAngle = MathUtils.Instance.InterpConstantTo(TurnAngle, num5, num2, 90f);
			}
		}
		float num6 = MathUtils.Instance.Clamp(TurnAngle / 45f, -0.5f, 0.5f);
		FKuroCodeFunctionResult cachedResult = GetCachedResult();
		cachedResult.Values.FloatValues.Add("Angle", num6);
		cachedResult.Values.FloatValues.Add("InputAngle", SmoothedAngle);
		cachedResult.Values.FloatValues.Add("RawAngle", num4);
		return cachedResult;
	}

	private void DrawDebug(Vector currentPos, Vector forward, Vector rawInputDirect)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		double z = currentPos.Z + 30.0;
		DebugJointPt.X = currentPos.X;
		DebugJointPt.Y = currentPos.Y;
		DebugJointPt.Z = z;
		DebugForwardEndPt.X = currentPos.X + forward.X * 80.0;
		DebugForwardEndPt.Y = currentPos.Y + forward.Y * 80.0;
		DebugForwardEndPt.Z = z;
		DebugInputEndPt.X = currentPos.X + rawInputDirect.X * 80.0;
		DebugInputEndPt.Y = currentPos.Y + rawInputDirect.Y * 80.0;
		DebugInputEndPt.Z = z;
		double num = (double)TurnAngle * Math.PI / 180.0;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		DebugFrontHalfEndPt.X = currentPos.X + (forward.X * num2 - forward.Y * num3) * 80.0;
		DebugFrontHalfEndPt.Y = currentPos.Y + (forward.X * num3 + forward.Y * num2) * 80.0;
		DebugFrontHalfEndPt.Z = z;
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, DebugJointPt, DebugForwardEndPt, 20f, ColorUtils.LinearYellow, 0f, 0f);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, DebugJointPt, DebugInputEndPt, 20f, ColorUtils.LinearCyan, 0f, 0f);
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, DebugJointPt, DebugFrontHalfEndPt, 20f, ColorUtils.LinearGreen, 0f, 0f);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, DebugJointPt, 8f, 6, (Nullable)ColorUtils.LinearWhite, 3f, 0f);
	}
}
