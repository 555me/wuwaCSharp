using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class ExtraEffectBuffCopy(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected long[] BuffIds = Array.Empty<long>();

	protected long BulletId;

	protected HashSet<int> EntityIds = new HashSet<int>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		string[] array = extraEffectParameters_[0].Split('#');
		BuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BuffIds[i] = long.Parse(array[i]);
		}
		BulletId = long.Parse(extraEffectParameters_[1]);
	}

	protected void AddEvent()
	{
		Entity ownerEntity = OwnerEntity;
		if (ownerEntity == null)
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)86, "buff监听实体不存在", new ReadOnlySpan<(string, object)>(("BuffId", (object)BuffId)));
		}
		if (!EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnHitLocal)))
		{
			EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(ownerEntity, EEventName.CharHitLocal, OnHitLocal);
		}
		if (!EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharHitRemote, (Delegate)new Action<HitContext>(OnHitRemote)))
		{
			EventSystem.Instance.AddWithTarget<HitContext>(ownerEntity, EEventName.CharHitRemote, OnHitRemote);
		}
	}

	public override void OnCreated()
	{
		EntityIds.Clear();
		AddEvent();
	}

	protected void OnHitLocal(HitInformation hitData, HitContext hitContext)
	{
		RecordHit(hitContext);
	}

	protected void OnHitRemote(HitContext hitContext)
	{
		RecordHit(hitContext);
	}

	protected void RecordHit(HitContext hitContext)
	{
		if (hitContext.BulletId == BulletId)
		{
			EntityIds.Add(((ObjectBase)hitContext.Target).Id);
		}
	}

	protected void CopyBuff(long buffId, BaseBuffComponent[] buffCompList, int[] buffStack)
	{
		int num = 0;
		for (int i = 0; i < buffCompList.Length; i++)
		{
			num = Math.Max(buffStack[i] = buffCompList[i].GetBuffTotalStackById(buffId), num);
		}
		if (num == 0)
		{
			return;
		}
		for (int j = 0; j < buffCompList.Length; j++)
		{
			int num2 = num - buffStack[j];
			if (num2 > 0)
			{
				buffCompList[j].AddIterativeBuff(buffId, PendingBuff, num2, isIterable: true, "buff的额外效果:复制buff");
			}
		}
	}

	protected void RemoveEvent()
	{
		Entity ownerEntity = OwnerEntity;
		if (ownerEntity != null)
		{
			if (EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnHitLocal)))
			{
				EventSystem.Instance.RemoveWithTarget((object)ownerEntity, EEventName.CharHitLocal, (Delegate)new Action<HitInformation, HitContext>(OnHitLocal));
			}
			if (EventSystem.Instance.HasWithTarget((object)ownerEntity, EEventName.CharHitRemote, (Delegate)new Action<HitContext>(OnHitRemote)))
			{
				EventSystem.Instance.RemoveWithTarget((object)ownerEntity, EEventName.CharHitRemote, (Delegate)new Action<HitContext>(OnHitRemote));
			}
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		RemoveEvent();
		List<BaseBuffComponent> list = new List<BaseBuffComponent>();
		foreach (int entityId in EntityIds)
		{
			Entity val = EntitySystem.Instance.Get(entityId);
			BaseBuffComponent baseBuffComponent = ((val != null) ? val.GetComponent<BaseBuffComponent>() : null);
			if (baseBuffComponent != null)
			{
				list.Add(baseBuffComponent);
			}
		}
		int[] buffStack = new int[list.Count];
		long[] buffIds = BuffIds;
		foreach (long buffId in buffIds)
		{
			CopyBuff(buffId, list.ToArray(), buffStack);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override string GetDebugEffectString()
	{
		return string.Empty;
	}
}
