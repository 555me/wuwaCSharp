using System;

namespace CSharpScript.Game.Module.ActivityGamePlay.ActivityGameplayEntity.Component;

public abstract class ActivityGameplayComponentBase
{
	private bool NeedTickInternal;

	private ActivityGameplayEntity? OwnerEntityInternal;

	public virtual Type[]? Dependencies => null;

	public bool NeedTick => NeedTickInternal;

	protected ActivityGameplayEntity OwnerEntity => OwnerEntityInternal;

	public virtual void Create(ActivityGameplayEntity ownerEntity, object? args = null)
	{
		OwnerEntityInternal = ownerEntity;
	}

	public void Init()
	{
		OnInit();
	}

	public void Tick(float deltaTime)
	{
		if (NeedTickInternal)
		{
			OnTick(deltaTime);
		}
	}

	public void End()
	{
		OnEnd();
		OwnerEntityInternal = null;
	}

	protected void SetNeedTick(bool value)
	{
		NeedTickInternal = value;
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void OnEnd()
	{
	}
}
public class ActivityGameplayComponentBase<TParam> : ActivityGameplayComponentBase
{
	public override void Create(ActivityGameplayEntity ownerEntity, object? args = null)
	{
		base.Create(ownerEntity, args);
		OnCreate((args is TParam val) ? val : default(TParam));
	}

	protected virtual void OnCreate(TParam? args = default(TParam?))
	{
	}
}
