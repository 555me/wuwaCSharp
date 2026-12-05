using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class SyncGameplayCue : BuffEffect
{
	private EntityHandle? Instigator;

	private BaseGameplayCueComponent? OwnerCueComp;

	private BaseGameplayCueComponent? InstigatorCueComp;

	private long[] SyncCueIds = Array.Empty<long>();

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null)
		{
			string[] array = extraEffectParameters_[0].Split('#');
			SyncCueIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				SyncCueIds[i] = long.Parse(array[i]);
			}
		}
	}

	public override void OnCreated()
	{
		EntityHandle? instigatorEntity = InstigatorEntity;
		if (instigatorEntity == null || !instigatorEntity.Valid || InstigatorEntityId == ((ObjectBase)(OwnerEntity?)).Id)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, OwnerEntity, "SyncGameplayCue效果的双方不能是同一人", ("Buff", (object)BuffId));
			return;
		}
		Instigator = InstigatorEntity;
		Entity? ownerEntity = OwnerEntity;
		OwnerCueComp = ((ownerEntity != null) ? ownerEntity.GetComponent<BaseGameplayCueComponent>() : null);
		EntityHandle? instigator = Instigator;
		object instigatorCueComp;
		if (instigator == null)
		{
			instigatorCueComp = null;
		}
		else
		{
			WorldEntity? entity = instigator.Entity;
			instigatorCueComp = ((entity != null) ? ((Entity)entity).GetComponent<BaseGameplayCueComponent>() : null);
		}
		InstigatorCueComp = (BaseGameplayCueComponent?)instigatorCueComp;
		if (InstigatorCueComp != null && OwnerCueComp != null)
		{
			SyncCueOnCreated(InstigatorCueComp);
		}
		EventSystem.Instance.AddWithTarget<bool, long>(Instigator, EEventName.CharGameplayCueChanged, OnCharGameplayCueChanged);
	}

	public override void OnRemoved(bool bPremature)
	{
		if (Instigator != null)
		{
			EventSystem.Instance.RemoveWithTarget<bool, long>(Instigator, EEventName.CharGameplayCueChanged, OnCharGameplayCueChanged);
		}
	}

	private void OnCharGameplayCueChanged(bool enable, long cueId)
	{
		if (ShouldSyncCue(cueId))
		{
			if (enable)
			{
				AddCue(cueId, bSyncMagnitude: true);
			}
			else
			{
				RemoveCue(cueId);
			}
		}
	}

	private void SyncCueOnCreated(BaseGameplayCueComponent instigatorCueComp)
	{
		BaseGameplayCueComponent ownerCueComp = OwnerCueComp;
		if (ownerCueComp == null)
		{
			return;
		}
		HashSet<long> hashSet = new HashSet<long>();
		foreach (GameplayCueBase item in instigatorCueComp.GetAllCurrentCueRef())
		{
			hashSet.Add(item.CueConfig.Id);
		}
		HashSet<long> hashSet2 = new HashSet<long>();
		foreach (GameplayCueBase item2 in ownerCueComp.GetAllCurrentCueRef())
		{
			hashSet2.Add(item2.CueConfig.Id);
		}
		foreach (long item3 in hashSet)
		{
			if (ShouldSyncCue(item3))
			{
				if (!hashSet2.Contains(item3))
				{
					AddCue(item3, bSyncMagnitude: true);
				}
				else
				{
					SyncMagnitudeIfNeeded(item3);
				}
			}
		}
		foreach (long item4 in hashSet2)
		{
			if (!hashSet.Contains(item4) || !ShouldSyncCue(item4))
			{
				RemoveCue(item4);
			}
		}
	}

	private void AddCue(long cueId, bool bSyncMagnitude)
	{
		OwnerCueComp?.AddCue(cueId);
		if (bSyncMagnitude)
		{
			SyncMagnitudeIfNeeded(cueId);
		}
	}

	private void RemoveCue(long cueId)
	{
		OwnerCueComp?.RemoveCue(cueId);
	}

	private void SyncMagnitudeIfNeeded(long cueId)
	{
		if (OwnerCueComp != null && InstigatorCueComp != null)
		{
			GameplayCueBase? cueByCueId = OwnerCueComp.GetCueByCueId(cueId);
			GameplayCueBase cueByCueId2 = InstigatorCueComp.GetCueByCueId(cueId);
			if (cueByCueId is GameplayCueMagnitude gameplayCueMagnitude && cueByCueId2 is GameplayCueMagnitude cueRef)
			{
				gameplayCueMagnitude.SyncMagnitude(cueRef);
			}
		}
	}

	private bool ShouldSyncCue(long cueId)
	{
		if (SyncCueIds.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < SyncCueIds.Length; i++)
		{
			if (SyncCueIds[i] == cueId)
			{
				return true;
			}
		}
		return false;
	}

	public SyncGameplayCue(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}
}
