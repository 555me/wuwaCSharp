using System;

public class ModifyBuffTimeScale(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private bool ChangePreBuff;

	private bool ChangeBuffIfInDuration;

	private long[] BuffIds = Array.Empty<long>();

	private float TimeScale = 1f;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ != null && extraEffectParameters_.Length >= 3)
		{
			string[] array = extraEffectParameters_[0].Split('#');
			if (array.Length != 0)
			{
				ChangePreBuff = int.Parse(array[0]) == 1;
			}
			if (array.Length > 1)
			{
				ChangeBuffIfInDuration = int.Parse(array[1]) == 1;
			}
			string[] array2 = extraEffectParameters_[1].Split('#');
			BuffIds = new long[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				BuffIds[i] = long.Parse(array2[i]);
			}
			TimeScale = (float)int.Parse(extraEffectParameters_[2]) * 0.0001f;
		}
	}

	public override void OnCreated()
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null)
		{
			return;
		}
		if (ChangePreBuff)
		{
			long[] buffIds = BuffIds;
			foreach (long buffId in buffIds)
			{
				foreach (ActiveBuffInternal item in ownerBuffComponent.GetAllBuffById(buffId))
				{
					item.SetBuffTimeScale(ActiveHandleId, TimeScale);
				}
			}
		}
		Entity ownerEntity = OwnerEntity;
		if (ChangeBuffIfInDuration && ownerEntity != null)
		{
			long[] buffIds = BuffIds;
			foreach (long key in buffIds)
			{
				AbilityEvent.Instance.Add(ownerEntity, EAbilityEventName.OnBuffAdd, key, new Action<long, int>(OnBuffAdd));
			}
		}
	}

	private void OnBuffAdd(long buffId, int handle)
	{
		(OwnerBuffComponent?.GetBuffByHandle(handle))?.SetBuffTimeScale(ActiveHandleId, TimeScale);
	}

	public override void OnRemoved(bool bPremature)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent == null)
		{
			return;
		}
		long[] buffIds = BuffIds;
		foreach (long buffId in buffIds)
		{
			foreach (ActiveBuffInternal item in ownerBuffComponent.GetAllBuffById(buffId))
			{
				item.RemoveBuffTimeScale(ActiveHandleId);
			}
		}
		Entity ownerEntity = OwnerEntity;
		if (ChangeBuffIfInDuration && ownerEntity != null)
		{
			buffIds = BuffIds;
			foreach (long key in buffIds)
			{
				AbilityEvent.Instance.Remove(ownerEntity, EAbilityEventName.OnBuffAdd, key, new Action<long, int>(OnBuffAdd));
			}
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
