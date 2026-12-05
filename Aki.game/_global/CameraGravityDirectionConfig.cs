using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

public class CameraGravityDirectionConfig
{
	public ECameraGravityMode GravityMode;

	public Vector TargetGravity = Vector.Create();

	public void SetConfig(SCamera_ChangeGravity config)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealScriptStructProxy)(object)config == (UnrealScriptStructProxy)null))
		{
			GravityMode = TEnumAsByte<ECameraGravityMode>.op_Implicit(config.GravityMode);
			Vector targetGravity = TargetGravity;
			FVector targetGravity2 = config.TargetGravity;
			FVectorDouble val = FVectorDouble.op_Implicit(ref targetGravity2);
			targetGravity.DeepCopy(ref val);
		}
	}

	public void DeepCopy(CameraGravityDirectionConfig config)
	{
		if (config != null)
		{
			GravityMode = config.GravityMode;
			TargetGravity.DeepCopy(config.TargetGravity);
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
	}
}
