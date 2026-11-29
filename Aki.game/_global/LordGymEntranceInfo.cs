using Aki.Protocol;

public class LordGymEntranceInfo
{
	public int Id;

	public double EffectBeginTime;

	public double EffectEndTime;

	public void Phrase(LordGymEntranceInfo info)
	{
		Id = info.Id;
		EffectBeginTime = (double)MathUtils.Instance.LongToNumber(info.EffectBeginTime) / 1000.0;
		EffectEndTime = (double)MathUtils.Instance.LongToNumber(info.EffectEndTime) / 1000.0;
	}
}
