using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

public class CameraGravityLerpConfig
{
	public ECameraGravityLerpMode LerpMode;

	public float LerpTime;

	public UCurveFloat? LerpTimeCurve;

	public float LerpAngleVelocity;

	public bool LerpAngleWhenFinish;

	public void SetConfig(SCamera_ChangeGravity config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealScriptStructProxy)(object)config == (UnrealScriptStructProxy)null))
		{
			LerpMode = TEnumAsByte<ECameraGravityLerpMode>.op_Implicit(config.LerpMode);
			LerpTime = config.LerpTime;
			LerpAngleVelocity = config.LerpAngleVelocity;
			LerpAngleWhenFinish = config.LerpAngleWhenFinish;
		}
	}

	public void DeepCopy(CameraGravityLerpConfig config)
	{
		if (config != null)
		{
			LerpMode = config.LerpMode;
			LerpTime = config.LerpTime;
			LerpTimeCurve = config.LerpTimeCurve;
			LerpAngleVelocity = config.LerpAngleVelocity;
			LerpAngleWhenFinish = config.LerpAngleWhenFinish;
		}
	}

	public void Reset()
	{
		LerpMode = ECameraGravityLerpMode.None;
		LerpTime = 0f;
		LerpTimeCurve = null;
		LerpAngleVelocity = 0f;
		LerpAngleWhenFinish = false;
	}

	public override string ToString()
	{
		return $"LerpMode:{LerpMode}, LerpTime:{LerpTime}, LerpAngleVelocity:{LerpAngleVelocity}, LerpAngleWhenFinish:{LerpAngleWhenFinish}";
	}
}
