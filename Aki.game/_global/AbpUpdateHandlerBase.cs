using UnrealEngine;

public abstract class AbpUpdateHandlerBase
{
	public virtual void OnCreate(UAnimInstance abp, int entityId)
	{
	}

	public abstract void Update(UAnimInstance abp, int entityId, float deltaTime);

	public virtual void OnRelease()
	{
	}
}
