using CSharpScript.Game.World.Define;
using UnrealEngine;

public class BulletEntity(int id, int index) : Entity(id, index)
{
	private readonly BulletInfo Info = new BulletInfo();

	public override bool UsePool { get; } = true;

	public BulletDataMain Data => Info.BulletDataMain;

	public Entity BulletOwner => Info.BulletInitParams.Owner;

	public bool NeedDestroy => Info.NeedDestroy;

	protected override TsGameBudgetGroupConfig StaticGameBudgetConfig()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		return new TsGameBudgetGroupConfig(GameBudgetAllocatorConfigCreator.Instance.TsAlwaysTickConfig);
	}

	public BulletInfo GetBulletInfo()
	{
		return Info;
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		if (!(EntityComponent)(object)((Entity)this).AddComponent<BulletActorComponent>((int?)null, (IEntityArgs)null))
		{
			return false;
		}
		if (!(EntityComponent)(object)((Entity)this).AddComponent<BulletActionLogicComponent>((int?)null, (IEntityArgs)null))
		{
			return false;
		}
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return true;
	}

	protected override bool OnStart()
	{
		((Entity)this).SetTimeDilation(Time.Instance.TimeDilation);
		return true;
	}

	protected override bool OnClear()
	{
		Info.Clear();
		return true;
	}

	public override bool Respawn(IEntityArgs? args = null)
	{
		((Entity)this).RegisterToGameBudgetController((AActor)null);
		return ((Entity)this).Respawn(args);
	}
}
