using System.Collections.Generic;

public class PerformActionChangeBuffEffect : PerformAction
{
	public new EPerformActionType Type = EPerformActionType.ChangeBuffEffect;

	public List<int> BuffEffectIds = new List<int>();

	public BaseGameplayCueComponent? CueComp;

	private readonly List<int> CueHandles = new List<int>();

	public override void Register(Entity entity)
	{
		base.Register(entity);
		CueComp = entity.GetComponent<BaseGameplayCueComponent>();
	}

	public override void UnRegister()
	{
		CueComp = null;
		base.UnRegister();
	}

	public override void Begin()
	{
		if (Entity == null)
		{
			return;
		}
		foreach (int buffEffectId in BuffEffectIds)
		{
			int num = CueComp?.AddCue(buffEffectId) ?? 0;
			if (num != 0 && num != -1)
			{
				CueHandles.Add(num);
			}
		}
	}

	public override void End()
	{
		if (Entity == null)
		{
			return;
		}
		foreach (int cueHandle in CueHandles)
		{
			CueComp?.RemoveCueByHandle(cueHandle);
		}
		CueHandles.Clear();
	}
}
