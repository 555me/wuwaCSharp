using AkiClient.Game.Aki.Character.BaseCharacter;

public class RotationSetting : IClear
{
	protected float MinSpeed = 360f;

	protected float MaxSpeed = 600f;

	protected float MinOffset;

	protected float MaxOffset = 180f;

	protected CurveBase Curve = (CurveBase)(object)CurveUtils.DefaultLinear;

	public bool ClearObject()
	{
		MinSpeed = 360f;
		MaxSpeed = 600f;
		MinOffset = 0f;
		MaxOffset = 180f;
		Curve = (CurveBase)(object)CurveUtils.DefaultLinear;
		return true;
	}

	public void UpdateSettings(SMovementRotationSetting setting)
	{
		MinSpeed = setting.最小旋转速度;
		MaxSpeed = setting.最大旋转速度;
		MinOffset = setting.最小角度差;
		MaxOffset = setting.最大角度差;
		Curve = CurveUtils.CreateCurveByStruct(setting.渐变曲线);
	}

	public float GetMaxSpeed()
	{
		return MaxSpeed;
	}

	public float GetMaxOffset()
	{
		return MaxOffset;
	}

	public float GetSpeed(float offset)
	{
		float num = (offset - MinOffset) / (MaxOffset - MinOffset);
		return MinSpeed + Curve.GetCurrentValue(num) * (MaxSpeed - MinSpeed);
	}
}
