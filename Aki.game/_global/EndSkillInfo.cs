using Aki.Protocol;

public class EndSkillInfo
{
	public EEndSkillReason Reason;

	public long EntityId;

	public int SkillId;

	public long BulletId;

	public void Reset()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Reason = (EEndSkillReason)0;
		EntityId = 0L;
		SkillId = 0;
		BulletId = 0L;
	}
}
