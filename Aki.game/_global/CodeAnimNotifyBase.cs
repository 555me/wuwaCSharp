using UnrealEngine;

public abstract class CodeAnimNotifyBase
{
	public virtual void OnNotify(FKuroCodeFunctionPayload payload)
	{
	}

	public virtual void OnNotifyBegin(float totalDuration, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
	}

	public virtual void OnNotifyTick(float delta, FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
	}

	public virtual void OnNotifyEnd(FKuroCodeFunctionPayload payload, UAnimSequenceBase? animation)
	{
	}
}
public abstract class CodeAnimNotifyBase<TSpecialSkill> : CodeAnimNotifyBase where TSpecialSkill : SpecialSkillBase
{
	protected readonly TSpecialSkill SpecialSkill;

	public CodeAnimNotifyBase(TSpecialSkill specialSkill)
	{
		SpecialSkill = specialSkill;
	}
}
