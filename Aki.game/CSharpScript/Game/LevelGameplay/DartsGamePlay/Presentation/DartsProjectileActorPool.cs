using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsProjectileActorPool
{
	private readonly DartsProjectileActor[] Actors;

	private readonly bool[] InUse;

	private readonly DartsProjectileActor[] BatchScratch;

	private bool Destroyed;

	public int Capacity => Actors.Length;

	private DartsProjectileActorPool(int capacity)
	{
		Actors = new DartsProjectileActor[capacity];
		InUse = new bool[capacity];
		BatchScratch = new DartsProjectileActor[capacity];
	}

	public static DartsValueResult<DartsProjectileActorPool> Create(int capacity, float scale = 1f)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (capacity < 6)
		{
			return DartsResult.FailValue<DartsProjectileActorPool>(EDartsResultCode.InvalidConfig, $"Darts projectile actor pool capacity must be at least {6}: {capacity}");
		}
		DartsProjectileActorPool dartsProjectileActorPool = new DartsProjectileActorPool(capacity);
		for (int i = 0; i < capacity; i++)
		{
			AActor val = ActorSystem.Instance.Get(AStaticMeshActor.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true);
			AStaticMeshActor val2 = (AStaticMeshActor)(object)((val is AStaticMeshActor) ? val : null);
			if (val2 == null || !((UnrealObject)val2).IsValid() || val2.StaticMeshComponent == null)
			{
				dartsProjectileActorPool.Destroy();
				return DartsResult.FailValue<DartsProjectileActorPool>(EDartsResultCode.ResourceMissing, $"Failed to prewarm darts projectile actor pool at slot {i}");
			}
			dartsProjectileActorPool.Actors[i] = new DartsProjectileActor(val2, scale);
		}
		return DartsResult.OkValue(dartsProjectileActorPool);
	}

	public bool TryAcquireBatch(int count, DartsProjectileActor[] destination)
	{
		if (Destroyed || count <= 0 || count > Actors.Length || destination.Length < count)
		{
			return false;
		}
		int num = 0;
		for (int i = 0; i < Actors.Length; i++)
		{
			if (num >= count)
			{
				break;
			}
			if (!InUse[i])
			{
				DartsProjectileActor obj = Actors[i];
				if (obj != null && obj.IsValid)
				{
					BatchScratch[num++] = Actors[i];
				}
			}
		}
		if (num != count)
		{
			ClearBatchScratch(num);
			return false;
		}
		for (int j = 0; j < count; j++)
		{
			DartsProjectileActor dartsProjectileActor = (destination[j] = BatchScratch[j]);
			for (int k = 0; k < Actors.Length; k++)
			{
				if (Actors[k] == dartsProjectileActor)
				{
					InUse[k] = true;
					break;
				}
			}
		}
		ClearBatchScratch(count);
		return true;
	}

	public void Release(DartsProjectileActor actor)
	{
		for (int i = 0; i < Actors.Length; i++)
		{
			if (Actors[i] == actor)
			{
				actor.ResetForPool();
				InUse[i] = false;
				break;
			}
		}
	}

	public void Tick(float deltaSeconds)
	{
		if (Destroyed)
		{
			return;
		}
		for (int i = 0; i < Actors.Length; i++)
		{
			if (InUse[i])
			{
				Actors[i].Tick(deltaSeconds);
			}
		}
	}

	public void ReleaseAll()
	{
		ReleaseTurnDarts(EDartsProjectileRecycleMode.ReleaseAll);
	}

	public void ReleaseTurnDarts(EDartsProjectileRecycleMode mode)
	{
		int num;
		if (mode == EDartsProjectileRecycleMode.PreserveScoreBlocking)
		{
			DartsModel instance = DartsModel.Instance;
			num = ((instance != null && instance.RuntimeConfig?.NeedRemainProjectile == true) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		for (int i = 0; i < Actors.Length; i++)
		{
			if (InUse[i] && (!flag || Actors[i].Lifetime != EDartsProjectileLifetime.ThroughNextPlayerTurn))
			{
				Actors[i].ResetForPool();
				InUse[i] = false;
			}
		}
	}

	public void Destroy()
	{
		if (!Destroyed)
		{
			Destroyed = true;
			for (int i = 0; i < Actors.Length; i++)
			{
				Actors[i]?.Destroy();
				InUse[i] = false;
			}
			ClearBatchScratch(BatchScratch.Length);
		}
	}

	private void ClearBatchScratch(int count)
	{
		for (int i = 0; i < count; i++)
		{
			BatchScratch[i] = null;
		}
	}
}
