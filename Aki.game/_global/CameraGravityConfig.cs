using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

public class CameraGravityConfig
{
	public ECameraGravityMode GravityMode;

	public Vector TargetGravity = Vector.Create();

	public ECameraGravityLerpMode LerpMode;

	public float LerpTime;

	public UCurveFloat? LerpTimeCurve;

	public float LerpAngleVelocity;

	public bool LerpAngleWhenFinish;

	public void SetConfig(SCamera_ChangeGravity config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealScriptStructProxy)(object)config == (UnrealScriptStructProxy)null))
		{
			GravityMode = TEnumAsByte<ECameraGravityMode>.op_Implicit(config.GravityMode);
			Vector targetGravity = TargetGravity;
			FVector targetGravity2 = config.TargetGravity;
			FVectorDouble val = FVectorDouble.op_Implicit(ref targetGravity2);
			targetGravity.DeepCopy(ref val);
			LerpMode = TEnumAsByte<ECameraGravityLerpMode>.op_Implicit(config.LerpMode);
			LerpTime = config.LerpTime;
			LerpTimeCurve = config.LerpTimeCurve;
			LerpAngleVelocity = config.LerpAngleVelocity;
			LerpAngleWhenFinish = config.LerpAngleWhenFinish;
		}
	}

	public void DeepCopy(CameraGravityConfig config)
	{
		if (config != null)
		{
			GravityMode = config.GravityMode;
			TargetGravity.DeepCopy(config.TargetGravity);
			LerpMode = config.LerpMode;
			LerpTime = config.LerpTime;
			LerpTimeCurve = config.LerpTimeCurve;
			LerpAngleVelocity = config.LerpAngleVelocity;
			LerpAngleWhenFinish = config.LerpAngleWhenFinish;
		}
	}

	public void Reset()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		GravityMode = ECameraGravityMode.CameraTargetGravityDirect;
		Vector targetGravity = TargetGravity;
		FVectorDouble val = FVectorDouble.op_Implicit(ref Vector.DownVector);
		targetGravity.DeepCopy(ref val);
		LerpMode = ECameraGravityLerpMode.None;
		LerpTime = 0f;
		LerpTimeCurve = null;
		LerpAngleVelocity = 0f;
		LerpAngleWhenFinish = false;
	}

	public override string ToString()
	{
		return $"GravityMode: {GravityMode}, TargetGravity: {((object)TargetGravity).ToString()}, LerpMode: {LerpMode}, LerpTime: {LerpTime}, LerpAngleVelocity: {LerpAngleVelocity}";
	}
}
