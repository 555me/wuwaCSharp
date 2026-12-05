using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraSplineMoveController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	protected float YawAngle;

	protected float PitchAngle;

	protected float RollAngle;

	protected float FadeInTime;

	protected int? SplineId;

	protected USplineComponent? Spline;

	protected bool? IsSyncRoll;

	private bool IsModifyingRoll;

	private const float ROLL_FADE_OUT_TIME = 0.1f;

	private readonly bool IsDebugSyncRoll;

	private readonly Rotator StartRotator = Rotator.Create();

	private readonly Vector SplineDirect = Vector.Create();

	private readonly Vector SplineUp = Vector.Create();

	private float CurrentFadeIn;

	private float CurrentFadeOut;

	private float RollFadeOutStart;

	private bool IsRollFadeOut;

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Rotator TmpRotator2 = Rotator.Create();

	public override string Name()
	{
		return "SplineMoveController";
	}

	protected override void OnInit()
	{
		Lock(this);
	}

	public void ApplyCameraSpline(int splineId, float yawAngle, float pitchAngle, float fadeInTime, bool? isSyncRoll, float? rollAngle = 0f)
	{
		if (SplineId == splineId)
		{
			ApplyCameraSplineInternal(splineId, Spline, yawAngle, pitchAngle, fadeInTime, isSyncRoll, rollAngle);
			return;
		}
		if (SplineId.HasValue)
		{
			GameSplineModel.Instance.ReleaseSpline(SplineId.Value, ((ObjectBase)((EntityComponent)Camera).Entity).Id, EIdType.EntityId);
		}
		USplineComponent spline = GameSplineModel.Instance.LoadAndGetSplineComponent(splineId, ((ObjectBase)((EntityComponent)Camera).Entity).Id, EIdType.EntityId);
		ApplyCameraSplineInternal(splineId, spline, yawAngle, pitchAngle, fadeInTime, isSyncRoll, rollAngle);
	}

	public void ApplyCameraSplineInternal(int splineId, USplineComponent? spline, float yawAngle, float pitchAngle, float fadeInTime, bool? isSyncRoll, float? rollAngle = 0f)
	{
		if (!SplineId.HasValue)
		{
			Unlock(this);
		}
		TmpRotator.Set(pitchAngle, yawAngle, rollAngle.GetValueOrDefault());
		CameraUtility.GetRotatorInGravity(TmpRotator, TmpRotator);
		SplineId = splineId;
		Spline = spline;
		YawAngle = TmpRotator.Yaw;
		PitchAngle = TmpRotator.Pitch;
		RollAngle = ((isSyncRoll.HasValue && isSyncRoll.Value) ? TmpRotator.Roll : 0f);
		FadeInTime = fadeInTime;
		CurrentFadeIn = 0f;
		CurrentFadeOut = 0f;
		RollFadeOutStart = 0f;
		IsRollFadeOut = false;
		IsSyncRoll = isSyncRoll;
		StartRotator.DeepCopy(Camera.CameraRotationInGravity);
	}

	public void EndCameraSpline()
	{
		if (SplineId.HasValue)
		{
			GameSplineModel.Instance.ReleaseSpline(SplineId.Value, ((ObjectBase)((EntityComponent)Camera).Entity).Id, EIdType.EntityId);
			SplineId = null;
			Spline = null;
			IsSyncRoll = null;
			Lock(this);
		}
	}

	protected override void OnEnable()
	{
		Camera.CameraAdjustController.Lock(this);
		Camera.CameraInputController.Lock(this);
		Camera.CameraClimbController.Lock(this);
		Camera.CameraFocusController.Lock(this);
		Camera.CameraModifyController.Lock(this);
	}

	protected override void OnDisable()
	{
		Camera.CameraAdjustController.Unlock(this);
		Camera.CameraInputController.Unlock(this);
		Camera.CameraClimbController.Unlock(this);
		Camera.CameraFocusController.Unlock(this);
		Camera.CameraModifyController.Unlock(this);
		if (IsModifyingRoll)
		{
			StartRollFadeOut();
		}
	}

	private void StartRollFadeOut()
	{
		CurrentFadeOut = 0f;
		RollFadeOutStart = CameraUtility.GetRollInGravity(Camera.DesiredCamera.ArmRotation);
		IsRollFadeOut = true;
	}

	private void UpdateRollFadeOut(float deltaTime)
	{
		if (IsRollFadeOut)
		{
			CurrentFadeOut = Math.Min(0.1f, CurrentFadeOut + deltaTime);
			float num = (float)MathUtils.Instance.GetCubicValue((double)(CurrentFadeOut / 0.1f));
			CameraUtility.GetRotatorInGravity(Camera.DesiredCamera.ArmRotation, TmpRotator);
			TmpRotator.Roll = Rotator.AxisLerp(RollFadeOutStart, 0f, num);
			CameraUtility.SetRotatorInGravity(Camera.DesiredCamera.ArmRotation, TmpRotator);
			if (CurrentFadeOut >= 0.1f)
			{
				CurrentFadeOut = 0f;
				RollFadeOutStart = 0f;
				IsRollFadeOut = false;
				TmpRotator.Roll = 0f;
				CameraUtility.SetRotatorInGravity(Camera.DesiredCamera.ArmRotation, TmpRotator);
			}
			CheckAndApplyRollSuppression();
		}
	}

	protected override void UpdateInternal(float deltaTime)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (Spline != null && Global.BaseCharacter != null)
		{
			USplineComponent? spline = Spline;
			FVectorDouble val = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy.ToUeVector(false);
			float num = spline.D_FindInputKeyClosestToWorldLocation(ref val);
			Vector splineDirect = SplineDirect;
			FVector directionAtSplineInputKey = Spline.GetDirectionAtSplineInputKey(num, (ESplineCoordinateSpace)1);
			splineDirect.FromUeVector(ref directionAtSplineInputKey);
			CameraUtility.GetVectorInGravity(SplineDirect, SplineDirect);
			float num2 = (float)(SplineDirect.HeadingAngle() * 57.295780181884766);
			float num3 = 0f;
			if (IsSyncRoll.HasValue && IsSyncRoll.Value)
			{
				Vector splineUp = SplineUp;
				directionAtSplineInputKey = Spline.GetUpVectorAtSplineInputKey(num, (ESplineCoordinateSpace)1);
				splineUp.FromUeVector(ref directionAtSplineInputKey);
				CameraUtility.GetVectorInGravity(SplineUp, SplineUp);
				MathUtils.Instance.LookRotationForwardFirst(SplineDirect, SplineUp, (object)TmpRotator2);
				num3 = TmpRotator2.Roll;
			}
			if (CurrentFadeIn < FadeInTime)
			{
				CurrentFadeIn = Math.Min(FadeInTime, CurrentFadeIn + deltaTime);
				float num4 = (float)MathUtils.Instance.GetCubicValue((double)(CurrentFadeIn / FadeInTime));
				TmpRotator.Set(PitchAngle, num2 + YawAngle, num3 + RollAngle);
				Rotator.Lerp(StartRotator, TmpRotator, num4, TmpRotator);
			}
			else
			{
				TmpRotator.Set(PitchAngle, num2 + YawAngle, num3 + RollAngle);
			}
			CameraUtility.SetRotatorInGravity(Camera.DesiredCamera.ArmRotation, TmpRotator);
			Camera.IsModifiedArmRotationPitch = true;
			Camera.IsModifiedArmRotationYaw = true;
			CheckAndApplyRollSuppression();
			if (IsDebugSyncRoll)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("SplineRoll", num3);
				buffer[1] = ("FinalRoll", TmpRotator.Roll);
				instance.Info((ELogModule)28, (ELogAuthor)104, "CameraSplineMoveController Update", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	protected override void UpdateDeactivateInternal(float deltaTime)
	{
		UpdateRollFadeOut(deltaTime);
	}

	private void CheckAndApplyRollSuppression()
	{
		IsModifyingRoll = !MathUtils.Instance.IsNearlyZero((double)CameraUtility.GetRollInGravity(Camera.DesiredCamera.ArmRotation), (double?)null);
		if (IsModifyingRoll)
		{
			Camera.SetSuppressClearRoll(ESuppressClearRollFlag.SplineMove);
		}
		else
		{
			Camera.ClearSuppressClearRoll(ESuppressClearRollFlag.SplineMove);
		}
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "YawAngle":
			value = YawAngle;
			return true;
		case "PitchAngle":
			value = PitchAngle;
			return true;
		case "RollAngle":
			value = RollAngle;
			return true;
		case "FadeInTime":
			value = FadeInTime;
			return true;
		case "SplineId":
			value = SplineId;
			return true;
		case "Spline":
			value = Spline;
			return true;
		case "IsSyncRoll":
			value = IsSyncRoll;
			return true;
		case "IsModifyingRoll":
			value = IsModifyingRoll;
			return true;
		case "IsDebugSyncRoll":
			value = IsDebugSyncRoll;
			return true;
		case "StartRotator":
			value = StartRotator;
			return true;
		case "SplineDirect":
			value = SplineDirect;
			return true;
		case "SplineUp":
			value = SplineUp;
			return true;
		case "CurrentFadeIn":
			value = CurrentFadeIn;
			return true;
		case "CurrentFadeOut":
			value = CurrentFadeOut;
			return true;
		case "RollFadeOutStart":
			value = RollFadeOutStart;
			return true;
		case "IsRollFadeOut":
			value = IsRollFadeOut;
			return true;
		case "TmpRotator":
			value = TmpRotator;
			return true;
		case "TmpRotator2":
			value = TmpRotator2;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected Obj, but got Unknown
		switch (key)
		{
		case "YawAngle":
		{
			float rollFadeOutStart;
			if (value is double num21)
			{
				rollFadeOutStart = (float)num21;
			}
			else if (value is float num22)
			{
				rollFadeOutStart = num22;
			}
			else if (value is int num23)
			{
				rollFadeOutStart = num23;
			}
			else
			{
				rollFadeOutStart = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			YawAngle = rollFadeOutStart;
			break;
		}
		case "PitchAngle":
		{
			float rollFadeOutStart;
			if (value is double num13)
			{
				rollFadeOutStart = (float)num13;
			}
			else if (value is float num14)
			{
				rollFadeOutStart = num14;
			}
			else if (value is int num15)
			{
				rollFadeOutStart = num15;
			}
			else
			{
				rollFadeOutStart = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			PitchAngle = rollFadeOutStart;
			break;
		}
		case "RollAngle":
		{
			float rollFadeOutStart;
			if (value is double num9)
			{
				rollFadeOutStart = (float)num9;
			}
			else if (value is float num10)
			{
				rollFadeOutStart = num10;
			}
			else if (value is int num11)
			{
				rollFadeOutStart = num11;
			}
			else
			{
				rollFadeOutStart = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			RollAngle = rollFadeOutStart;
			break;
		}
		case "FadeInTime":
		{
			float rollFadeOutStart;
			if (value is double num5)
			{
				rollFadeOutStart = (float)num5;
			}
			else if (value is float num6)
			{
				rollFadeOutStart = num6;
			}
			else if (value is int num7)
			{
				rollFadeOutStart = num7;
			}
			else
			{
				rollFadeOutStart = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			FadeInTime = rollFadeOutStart;
			break;
		}
		case "SplineId":
			SplineId = (int?)value;
			break;
		case "Spline":
			Spline = (USplineComponent)value;
			break;
		case "IsSyncRoll":
			IsSyncRoll = (bool?)value;
			break;
		case "IsModifyingRoll":
			IsModifyingRoll = (bool)value;
			break;
		case "CurrentFadeIn":
		{
			float rollFadeOutStart;
			if (value is double num17)
			{
				rollFadeOutStart = (float)num17;
			}
			else if (value is float num18)
			{
				rollFadeOutStart = num18;
			}
			else if (value is int num19)
			{
				rollFadeOutStart = num19;
			}
			else
			{
				rollFadeOutStart = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			CurrentFadeIn = rollFadeOutStart;
			break;
		}
		case "CurrentFadeOut":
		{
			float rollFadeOutStart;
			if (value is double num25)
			{
				rollFadeOutStart = (float)num25;
			}
			else if (value is float num26)
			{
				rollFadeOutStart = num26;
			}
			else if (value is int num27)
			{
				rollFadeOutStart = num27;
			}
			else
			{
				rollFadeOutStart = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			CurrentFadeOut = rollFadeOutStart;
			break;
		}
		case "RollFadeOutStart":
		{
			float rollFadeOutStart;
			if (value is double num)
			{
				rollFadeOutStart = (float)num;
			}
			else if (value is float num2)
			{
				rollFadeOutStart = num2;
			}
			else if (value is int num3)
			{
				rollFadeOutStart = num3;
			}
			else
			{
				rollFadeOutStart = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			RollFadeOutStart = rollFadeOutStart;
			break;
		}
		case "IsRollFadeOut":
			IsRollFadeOut = (bool)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("YawAngle", YawAngle);
		yield return ("PitchAngle", PitchAngle);
		yield return ("RollAngle", RollAngle);
		yield return ("FadeInTime", FadeInTime);
		yield return ("SplineId", SplineId);
		yield return ("Spline", Spline);
		yield return ("IsSyncRoll", IsSyncRoll);
		yield return ("IsModifyingRoll", IsModifyingRoll);
		yield return ("IsDebugSyncRoll", IsDebugSyncRoll);
		yield return ("StartRotator", StartRotator);
		yield return ("SplineDirect", SplineDirect);
		yield return ("SplineUp", SplineUp);
		yield return ("CurrentFadeIn", CurrentFadeIn);
		yield return ("CurrentFadeOut", CurrentFadeOut);
		yield return ("RollFadeOutStart", RollFadeOutStart);
		yield return ("IsRollFadeOut", IsRollFadeOut);
		yield return ("TmpRotator", TmpRotator);
		yield return ("TmpRotator2", TmpRotator2);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
