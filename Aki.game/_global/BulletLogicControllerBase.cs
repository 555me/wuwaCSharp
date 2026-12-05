public abstract class BulletLogicControllerBase
{
	protected BulletEntity Bullet;

	private bool NeedTickInternal;

	public bool NeedTick
	{
		get
		{
			return NeedTickInternal;
		}
		set
		{
			NeedTickInternal = value;
		}
	}

	protected BulletLogicControllerBase(Entity bullet)
	{
		Bullet = bullet as BulletEntity;
		NeedTickInternal = false;
	}

	public virtual void OnInit()
	{
	}

	public abstract void BulletLogicActionFromBase(object? param = null);

	public abstract void BulletLogicActionOnHitObstaclesFromBase(object? param = null);

	protected virtual void Update(float deltaTime)
	{
	}

	public void Tick(float deltaTime)
	{
		Update(deltaTime);
	}

	public virtual void OnBulletDestroy()
	{
	}
}
