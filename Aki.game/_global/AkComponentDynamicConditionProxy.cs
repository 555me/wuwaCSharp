using System.Collections.Generic;
using Aki.Config;

public class AkComponentDynamicConditionProxy : IDynamicConditionSwitch
{
	private readonly List<IDynamicConditionSwitch> Conditions = new List<IDynamicConditionSwitch>();

	public void Init(CharacterActorComponent actor, EntityAudioConfig config)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Clear();
		if (config.BoneHiddenSwitchLength > 0)
		{
			BoneHiddenSwitch boneHiddenSwitch = new BoneHiddenSwitch();
			boneHiddenSwitch.Init(actor, config);
			Conditions.Add(boneHiddenSwitch);
		}
	}

	public void Do(CharacterActorComponent actor)
	{
		foreach (IDynamicConditionSwitch condition in Conditions)
		{
			condition.Do(actor);
		}
	}

	public void Clear()
	{
		foreach (IDynamicConditionSwitch condition in Conditions)
		{
			condition.Clear();
		}
		Conditions.Clear();
	}
}
