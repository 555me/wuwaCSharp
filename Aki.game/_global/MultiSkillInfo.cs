public class MultiSkillInfo
{
	public int FirstSkillId;

	public int CurSkillId;

	public int? NextSkillId;

	public float StartTime;

	public double MultiSkillStartStamp;

	public float StopTime;

	public double MultiSkillStopStamp;

	public bool IsReset;

	public bool IsResetOnChangeRole;

	public TimerHandle? MultiSkillStartTimer;

	public TimerHandle? MultiSkillStopTimer;

	public double RemainingStartTime
	{
		get
		{
			if (MultiSkillStartStamp != 0.0)
			{
				return (MultiSkillStartStamp - Time.Instance.FlowTime) * TimeUtil.Instance.Millisecond;
			}
			return 0.0;
		}
	}

	public double RemainingStopTime
	{
		get
		{
			if (MultiSkillStopStamp != 0.0)
			{
				return (MultiSkillStopStamp - Time.Instance.FlowTime) * TimeUtil.Instance.Millisecond;
			}
			return 0.0;
		}
	}
}
