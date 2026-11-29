using System;

namespace CSharpScript.Game.LevelGamePlay;

public class TriggerContext : GeneralContext
{
	public int? TriggerEntityId = 0;

	public int? OtherEntityId = 0;

	public ETriggerEventType TriggerType;

	public bool IsClientTrigger;

	public TriggerContext()
	{
		Type = EGeneralContextType.Trigger;
	}

	public static TriggerContext Create(int triggerEntityId = 0, int otherEntityId = 0, Nullable subType = null, ETriggerEventType? tiggerType = null, bool? isClientTrigger = null)
	{
		TriggerContext obj = GeneralContext.GetObj(EGeneralContextType.Trigger, subType, () => new TriggerContext()) as TriggerContext;
		obj.TriggerEntityId = triggerEntityId;
		obj.OtherEntityId = otherEntityId;
		obj.TriggerType = tiggerType.GetValueOrDefault();
		obj.IsClientTrigger = isClientTrigger == true;
		return obj;
	}
}
