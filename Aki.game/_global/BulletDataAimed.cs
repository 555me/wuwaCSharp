using AkiClient.Game.Aki.Core.Fight;

public class BulletDataAimed
{
	private readonly SReBulletDataAimed Data;

	private bool? AimedCtrlDirInternal;

	private float? AngleOffsetInternal;

	private float? DistLimitInternal;

	public bool AimedCtrlDir
	{
		get
		{
			if (!AimedCtrlDirInternal.HasValue)
			{
				AimedCtrlDirInternal = Data.瞄准发射;
			}
			return AimedCtrlDirInternal.Value;
		}
	}

	public float AngleOffset
	{
		get
		{
			if (!AngleOffsetInternal.HasValue)
			{
				AngleOffsetInternal = Data.瞄准子弹最大偏转角度;
			}
			return AngleOffsetInternal.Value;
		}
	}

	public float DistLimit
	{
		get
		{
			if (!DistLimitInternal.HasValue)
			{
				DistLimitInternal = Data.瞄准子弹最大射程;
			}
			return DistLimitInternal.Value;
		}
	}

	public BulletDataAimed(SReBulletDataAimed data)
	{
		Data = data;
	}
}
