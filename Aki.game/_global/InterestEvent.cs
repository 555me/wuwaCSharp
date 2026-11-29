using System;
using System.Collections.Generic;

public class InterestEvent : IStaticVariableResetter
{
	public Entity? OwnerEntity;

	public NpcInterestEventController? OwnerController;

	public int Id;

	public float Radius;

	public InterestItemBase? Target;

	public List<InterestConditionBase> Conditions = new List<InterestConditionBase>();

	public InterestActionBase? Action;

	public bool IsEntered;

	private static int IdGenerator;

	static InterestEvent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public InterestEvent(Entity ownerEntity)
	{
		Id = ++IdGenerator;
		OwnerEntity = ownerEntity;
		CommonNpcPerformComponent component = OwnerEntity.GetComponent<CommonNpcPerformComponent>();
		OwnerController = component.InterestEventController;
	}

	public int GetPriority()
	{
		return Action.GetPriority(OwnerEntity, Target);
	}

	public bool CheckCondition()
	{
		foreach (InterestConditionBase condition in Conditions)
		{
			if (!condition.CheckCondition(OwnerEntity, Target))
			{
				return false;
			}
		}
		return true;
	}

	public void TryEnterRange()
	{
		if (!IsEntered)
		{
			IsEntered = true;
			OwnerController.RegisterActiveEvent(this);
			Action?.OnEnter(OwnerEntity, Target);
		}
	}

	public void TryLeaveRange()
	{
		if (IsEntered)
		{
			Action?.OnLeave(OwnerEntity, Target);
			OwnerController.UnRegisterActiveEvent(this);
			IsEntered = false;
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		IdGenerator = 0;
	}
}
