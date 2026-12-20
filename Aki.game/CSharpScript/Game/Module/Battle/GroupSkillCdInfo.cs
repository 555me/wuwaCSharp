using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Battle;

public class GroupSkillCdInfo
{
	public int GroupId;

	public int ConfigMaxCount;

	public int LimitCountModify;

	public int LimitCountAdd;

	public int LimitCount;

	public int RemainingCount;

	public readonly Dictionary<int, SkillCdInfo> SkillCdInfoMap = new Dictionary<int, SkillCdInfo>();

	public readonly HashSet<int> EntityIds = new HashSet<int>();

	public readonly Queue<int> SkillIdQueue = new Queue<int>(4);

	public readonly Queue<float> CdQueue = new Queue<float>(4);

	public float CurMaxCd;

	public double SkillCdFinishStamp;

	public long CurSkillId;

	private TimerHandle? SkillDelayTimer;

	private TimerHandle? SkillCdTimer;

	public int CurDelaySkillId;

	public float CurDelaySkillCd;

	private EntityHandle? EntityHandle;

	public readonly List<int> CdTags = new List<int>();

	private readonly List<int> CdTagsHandles = new List<int>();

	private bool IsInDelayInner;

	public float CurRemainingCd
	{
		get
		{
			if (SkillCdFinishStamp != 0.0)
			{
				return (float)((SkillCdFinishStamp - Time.Instance.FlowTime) * TimeUtil.Instance.Millisecond);
			}
			return 0f;
		}
	}

	public bool IsInCd()
	{
		return RemainingCount < LimitCount;
	}

	public bool HasRemainingCount()
	{
		return RemainingCount > 0;
	}

	public bool IsInDelay()
	{
		return IsInDelayInner;
	}

	public bool StartCd(int skillId, float cdProportion, EntityHandle? handle, CharacterSkillCdComponent cdComp, IReadOnlyList<ESkillGenre> skillGenres)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		EntityHandle = handle;
		if (!SkillCdInfoMap.TryGetValue(skillId, out SkillCdInfo value))
		{
			return false;
		}
		if (RemainingCount <= 0)
		{
			return false;
		}
		float num = cdComp.CalcExtraEffectCd(value.SkillCd, skillId, skillGenres) * cdProportion;
		if (IsInDelay())
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "技能CD延迟期间，不能再用一次技能，必须先打断前一次技能", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
			return false;
		}
		float cdDelay = value.CdDelay;
		if (cdDelay > 0f)
		{
			CurDelaySkillId = skillId;
			CurDelaySkillCd = num;
			IsInDelayInner = true;
			float num2 = Math.Max(20f, cdDelay * (float)TimeUtil.Instance.InverseMillisecond);
			SkillDelayTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)OnDelayFinish, num2, (Stat)null, (string)null, true, 1f);
			return true;
		}
		if (num <= 0f)
		{
			return true;
		}
		if (!IsInCd())
		{
			StartSkillCdTimer(skillId, num);
		}
		else
		{
			CdQueue.Push(num);
			SkillIdQueue.Push(skillId);
		}
		RemainingCount--;
		OnCountChanged();
		return true;
	}

	public bool StartTargetCd(int skillId, float targetCd, float cdProportion, EntityHandle? handle, CharacterSkillCdComponent cdComp, IReadOnlyList<ESkillGenre> skillGenres)
	{
		EntityHandle = handle;
		if (!SkillCdInfoMap.TryGetValue(skillId, out SkillCdInfo _))
		{
			return false;
		}
		float num = cdComp.CalcExtraEffectCd(targetCd, skillId, skillGenres) * cdProportion;
		if (num <= 0f)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "新技能CD为0，不作修改", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
			return true;
		}
		if (IsInCd())
		{
			if (CurRemainingCd >= num)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "新技能CD小于当前剩余CD，不作修改", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
				return true;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("skillId", skillId);
			buffer[1] = ("newCd", num);
			instance.Info((ELogModule)35, (ELogAuthor)17, "当前处于技能CD中，修改为新的技能CD", (ReadOnlySpan<(string, object)>)buffer);
			ChangeSkillCd(num);
			EventSystem.Instance.Emit(EEventName.CharSkillRemainCdChanged, this);
			return true;
		}
		if (RemainingCount <= 0)
		{
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "该技能没有使用次数，不能修改CD", new ReadOnlySpan<(string, object)>(("skillId", (object)skillId)));
			return false;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("skillId", skillId);
		buffer2[1] = ("newCd", num);
		instance2.Info((ELogModule)35, (ELogAuthor)17, "当前不在技能CD中，进入指定技能CD", (ReadOnlySpan<(string, object)>)buffer2);
		StartSkillCdTimer(skillId, num);
		RemainingCount--;
		OnCountChanged();
		return true;
	}

	private void OnDelayFinish(float delta)
	{
		SkillDelayTimer = null;
		IsInDelayInner = false;
		if (RemainingCount <= 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)36, "技能CD延迟计时结束时，可用次数为0，不能进入CD", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int curDelaySkillId = CurDelaySkillId;
		float curDelaySkillCd = CurDelaySkillCd;
		if (!IsInCd())
		{
			RemainingCount--;
			OnCountChanged();
			StartSkillCdTimer(curDelaySkillId, curDelaySkillCd);
		}
		else
		{
			CdQueue.Push(curDelaySkillCd);
			SkillIdQueue.Push(curDelaySkillId);
			RemainingCount--;
			OnCountChanged();
		}
	}

	private void OnSkillCdFinish(float delta)
	{
		double skillCdFinishStamp = SkillCdFinishStamp;
		SkillCdTimer = null;
		SkillCdFinishStamp = 0.0;
		RemainingCount++;
		float num = (float)(Math.Max(0.0, Time.Instance.FlowTime - skillCdFinishStamp) * TimeUtil.Instance.Millisecond);
		var (num2, num3) = GetNextSkill();
		while (num3.HasValue && num >= num3.Value)
		{
			RemainingCount++;
			num -= num3.Value;
			(num2, num3) = GetNextSkill();
		}
		if (RemainingCount > LimitCount)
		{
			RemainingCount = LimitCount;
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "技能CD结束，可用次数已达上限", default(ReadOnlySpan<(string, object)>));
		}
		OnCountChanged();
		if (num2.HasValue && num3.HasValue)
		{
			StartSkillCdTimer(num2.Value, num3.Value - num);
		}
	}

	private (int?, float?) GetNextSkill()
	{
		if (SkillIdQueue.Size <= 0 || CdQueue.Size <= 0)
		{
			return (null, null);
		}
		return (SkillIdQueue.Pop(), CdQueue.Pop());
	}

	private void AheadFinishSkillDelay()
	{
		if (SkillDelayTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(SkillDelayTimer);
			IsInDelayInner = false;
			SkillDelayTimer = null;
		}
	}

	private void AheadFinishSkillCd()
	{
		if (SkillCdTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(SkillCdTimer);
			OnSkillCdFinish(0f);
		}
	}

	private void ChangeSkillCd(float newCd)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		SkillCdFinishStamp = ((newCd <= 0f) ? Time.Instance.FlowTime : (Time.Instance.FlowTime + (double)(newCd * (float)TimeUtil.Instance.InverseMillisecond)));
		if (SkillCdTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(SkillCdTimer);
			float num = Math.Max(20f, newCd * (float)TimeUtil.Instance.InverseMillisecond);
			SkillCdTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)OnSkillCdFinish, num, (Stat)null, (string)null, true, 1f);
		}
	}

	public void StartSkillCdTimer(int skillId, float cdSecond)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		CurMaxCd = cdSecond;
		CurSkillId = skillId;
		float num = cdSecond * (float)TimeUtil.Instance.InverseMillisecond;
		float num2 = Math.Max(20f, num);
		SkillCdTimer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)OnSkillCdFinish, num2, (Stat)null, (string)null, true, 1f);
		SkillCdFinishStamp = Time.Instance.FlowTime + (double)num;
	}

	public void SetLimitCount(int? count = null)
	{
		LimitCountModify = count ?? ConfigMaxCount;
		LimitCount = LimitCountModify + LimitCountAdd;
		ResetAllCd();
	}

	public void AddLimitCount(int count)
	{
		if (count == 0)
		{
			return;
		}
		LimitCountAdd += count;
		if (LimitCountAdd < 0)
		{
			Log.Instance.Error((ELogModule)35, (ELogAuthor)17, "技能次数叠加不能小于0", default(ReadOnlySpan<(string, object)>));
			LimitCountAdd = 0;
		}
		int num = LimitCount - RemainingCount;
		LimitCount = LimitCountModify + LimitCountAdd;
		RemainingCount = LimitCount - num;
		if (count < 0 && RemainingCount < 0)
		{
			for (int num2 = 0; num2 > RemainingCount; num2--)
			{
				if (CdQueue.Size > 0)
				{
					CdQueue.Pop();
				}
				if (SkillIdQueue.Size > 0)
				{
					SkillIdQueue.Pop();
				}
			}
			RemainingCount = 0;
		}
		OnCountChanged();
	}

	public void ResetAllCd()
	{
		CdQueue.Clear();
		SkillIdQueue.Clear();
		AheadFinishSkillDelay();
		if (SkillCdTimer != null)
		{
			TimerSystem.FlowTimeInstance.Remove(SkillCdTimer);
			SkillCdTimer = null;
			SkillCdFinishStamp = 0.0;
		}
		RemainingCount = LimitCount;
		OnCountChanged();
	}

	public bool ResetDelayCd()
	{
		if (SkillDelayTimer == null)
		{
			return false;
		}
		AheadFinishSkillDelay();
		return true;
	}

	public void ModifyRemainingCd(float modifyTime, float changeTimePercentage)
	{
		if (IsInCd())
		{
			float num = CurRemainingCd + modifyTime + CurMaxCd * changeTimePercentage;
			if (num <= 0f)
			{
				AheadFinishSkillCd();
				return;
			}
			ChangeSkillCd(num);
			EventSystem.Instance.Emit(EEventName.CharSkillRemainCdChanged, this);
		}
	}

	public void OnCountChanged()
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle != null && entityHandle.Valid)
		{
			CharacterBuffComponent component = ((Entity)EntityHandle.Entity).GetComponent<CharacterBuffComponent>();
			if (RemainingCount <= 0)
			{
				int item = component.AddTagWithReturnHandle(CdTags);
				CdTagsHandles.Add(item);
			}
			else
			{
				foreach (int cdTagsHandle in CdTagsHandles)
				{
					component.RemoveBuffByHandle(cdTagsHandle, -1, "技能CD结束移除");
				}
				CdTagsHandles.Clear();
			}
		}
		DispatchCountChangedEvent();
	}

	public void InitCdTags(EntityHandle? handle)
	{
		EntityHandle = handle;
		if (RemainingCount <= 0 && CdTagsHandles.Count <= 0)
		{
			EntityHandle? entityHandle = EntityHandle;
			if (entityHandle != null && entityHandle.Valid)
			{
				int item = ((Entity)EntityHandle.Entity).GetComponent<CharacterBuffComponent>().AddTagWithReturnHandle(CdTags);
				CdTagsHandles.Add(item);
			}
		}
	}

	public void ClearCdTags(int entityId)
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || entityHandle.Id != entityId)
		{
			return;
		}
		EntityHandle? entityHandle2 = EntityHandle;
		if (entityHandle2 != null && entityHandle2.Valid)
		{
			CharacterBuffComponent component = ((Entity)EntityHandle.Entity).GetComponent<CharacterBuffComponent>();
			foreach (int cdTagsHandle in CdTagsHandles)
			{
				component.RemoveBuffByHandle(cdTagsHandle, -1, "实体清理时移除技能CDTag");
			}
		}
		EntityHandle = null;
		CdTagsHandles.Clear();
	}

	public void ClearLimitCountChange()
	{
		if (ConfigMaxCount != LimitCount)
		{
			SetLimitCount(ConfigMaxCount);
		}
	}

	private void DispatchCountChangedEvent()
	{
		EventSystem.Instance.Emit(EEventName.CharSkillCountChanged, this);
	}

	public void CheckConfigValid()
	{
	}
}
