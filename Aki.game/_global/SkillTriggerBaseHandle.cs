using System;
using AkiClient.Game.Aki.Character.BaseCharacter;

public abstract class SkillTriggerBaseHandle
{
	protected readonly Entity Entity;

	protected SkillTriggerBaseHandle(Entity entity)
	{
		Entity = entity;
	}

	public static T Spawn<T>(Entity entity) where T : SkillTriggerBaseHandle
	{
		T val = (T)Activator.CreateInstance(typeof(T), entity);
		val.Create();
		return val;
	}

	public virtual void Create()
	{
	}

	public virtual void Destroy()
	{
	}

	public virtual void AddSkillTrigger(SkillTriggerBase skillTrigger, int skillId, SSkillInfo info)
	{
	}
}
