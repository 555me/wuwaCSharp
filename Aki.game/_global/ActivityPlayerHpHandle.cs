public class ActivityPlayerHpHandle
{
	private bool IsInit;

	private float LastHp;

	private CharacterGameplayCueComponent? CueComp;

	private int LowHpCueHandleId;

	private int HurtCueHandleId;

	private TimerHandle? TimerId;

	private int Duration = 500;

	public long LowHpCueId = 2710000002L;

	public long HurtCueId = 2710000001L;

	public float LowHpPercent = 0.3f;

	public void Init(long? lowHpCueId = null, float? lowHpPercent = null, long? hurtCueId = null, int? duration = null)
	{
		IsInit = true;
		if (lowHpCueId.HasValue)
		{
			LowHpCueId = lowHpCueId.Value;
		}
		if (hurtCueId.HasValue)
		{
			HurtCueId = hurtCueId.Value;
		}
		if (lowHpPercent.HasValue)
		{
			LowHpPercent = lowHpPercent.Value;
		}
		if (duration.HasValue)
		{
			Duration = duration.Value;
		}
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		if (entityHandle != null && entityHandle.Valid)
		{
			CueComp = ((Entity)entityHandle.Entity).GetComponent<CharacterGameplayCueComponent>();
		}
	}

	public void OnPlayerHpChange(KscHeadStateData kscPlayerHeadStateData)
	{
		if (IsInit && kscPlayerHeadStateData.MaxHp > 0)
		{
			if ((float)kscPlayerHeadStateData.Hp < LastHp && kscPlayerHeadStateData.Hp < kscPlayerHeadStateData.MaxHp)
			{
				AddHurtGameplayCue();
			}
			LastHp = kscPlayerHeadStateData.Hp;
			if ((float)kscPlayerHeadStateData.Hp / (float)kscPlayerHeadStateData.MaxHp <= LowHpPercent)
			{
				AddLowHpGameplayCue();
			}
			else
			{
				RemoveLowHpGameplayCue();
			}
		}
	}

	private void AddLowHpGameplayCue()
	{
		if (LowHpCueHandleId <= 0 && CueComp != null && LowHpCueId > 0)
		{
			LowHpCueHandleId = CueComp.AddCue(LowHpCueId);
		}
	}

	private void RemoveLowHpGameplayCue()
	{
		if (LowHpCueHandleId > 0)
		{
			CueComp?.RemoveCueByHandle(LowHpCueHandleId);
			LowHpCueHandleId = 0;
		}
	}

	private void AddHurtGameplayCue()
	{
		if (HurtCueHandleId <= 0 && CueComp != null && HurtCueId > 0)
		{
			HurtCueHandleId = CueComp.AddCue(HurtCueId);
			AddTimer();
		}
	}

	private void RemoveHurtGameplayCue()
	{
		if (HurtCueHandleId > 0)
		{
			CueComp?.RemoveCueByHandle(HurtCueHandleId);
			HurtCueHandleId = 0;
		}
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		TimerId = TimerSystem.Instance.Delay((TTimerAction)OnTimer, (float)Duration, (Stat)null, (string)null, true, 1f);
	}

	private void RemoveTimer()
	{
		if (TimerId != null)
		{
			TimerSystem.Instance.Remove(TimerId);
			TimerId = null;
		}
	}

	private void OnTimer(float time)
	{
		TimerId = null;
		RemoveHurtGameplayCue();
	}

	public void Clear()
	{
		RemoveLowHpGameplayCue();
		RemoveHurtGameplayCue();
		RemoveTimer();
		IsInit = false;
	}
}
