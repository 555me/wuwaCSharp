using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class RemoveBuff : BuffEffect
{
	private int[]? TriggerTypes;

	public RemoveBuff(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		string text = ((extraEffectParameters_ != null && extraEffectParameters_.Length != 0) ? extraEffectParameters_[0] : "0");
		if (string.IsNullOrEmpty(text))
		{
			text = "0";
		}
		string[] array = text.Split('#');
		TriggerTypes = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			TriggerTypes[i] = int.Parse(array[i]);
		}
	}

	public override void OnCreated()
	{
		EntityHandle? instigatorEntity = InstigatorEntity;
		if (instigatorEntity == null || !instigatorEntity.Valid || TriggerTypes == null)
		{
			return;
		}
		int[] triggerTypes = TriggerTypes;
		for (int i = 0; i < triggerTypes.Length; i++)
		{
			switch (triggerTypes[i])
			{
			case 0:
				EventSystem.Instance.AddWithTarget(InstigatorEntity.Entity, EEventName.CharOnRoleDeadTargetSelf, OnInstigatorDead);
				break;
			case 1:
				EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(InstigatorEntity, EEventName.RemoveEntity, OnInstigatorRemoved);
				break;
			}
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		EntityHandle? instigatorEntity = InstigatorEntity;
		if (instigatorEntity == null || !instigatorEntity.Valid || TriggerTypes == null)
		{
			return;
		}
		int[] triggerTypes = TriggerTypes;
		for (int i = 0; i < triggerTypes.Length; i++)
		{
			switch (triggerTypes[i])
			{
			case 0:
				EventSystem.Instance.RemoveWithTarget(InstigatorEntity.Entity, EEventName.CharOnRoleDeadTargetSelf, OnInstigatorDead);
				break;
			case 1:
				EventSystem.Instance.RemoveWithTarget((object)InstigatorEntity, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnInstigatorRemoved));
				break;
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	private void OnInstigatorDead()
	{
		if (OwnerBuffComponent.HasBuffAuthority())
		{
			OwnerBuffComponent.RemoveBuffByHandle(ActiveHandleId, -1, "buff施加者死亡导致移除");
		}
	}

	private void OnInstigatorRemoved(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (handle == InstigatorEntity && OwnerBuffComponent.HasBuffAuthority())
		{
			OwnerBuffComponent.RemoveBuffByHandle(ActiveHandleId, -1, "buff施加者被移除导致移除");
		}
	}
}
