using System;
using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Pawn.SensoryInfo;

public class ConnectNearbySensory : BaseSensoryInfo
{
	protected readonly HashSet<int> CacheEntityList = new HashSet<int>();

	protected readonly HashSet<int> LastFindEntities = new HashSet<int>();

	public Func<Entity, bool>? OnEnterSensoryRange;

	public Action<int>? OnExitSensoryRange;

	public override ERangePerceptionType RangePerceptionType => ERangePerceptionType.Dynamic;

	protected override void OnInit(params object[] @params)
	{
		SensoryRange = Convert.ToDouble(@params[0]);
	}

	protected override void OnClear()
	{
		LastFindEntities.Clear();
		CacheEntityList.Clear();
		OnEnterSensoryRange = null;
		OnExitSensoryRange = null;
	}

	protected override void OnTick(float delta)
	{
	}

	public override bool CheckEntity(Entity entity)
	{
		return true;
	}

	public override void EnterRange(Entity entity)
	{
		InRange = true;
		if (LastFindEntities.Contains(((ObjectBase)entity).Id) || OnEnterSensoryRange == null || OnEnterSensoryRange(entity))
		{
			CacheEntityList.Add(((ObjectBase)entity).Id);
			LastFindEntities.Remove(((ObjectBase)entity).Id);
		}
	}

	public override void ExitRange()
	{
		InRange = CacheEntityList.Count != 0;
		foreach (int lastFindEntity in LastFindEntities)
		{
			OnExitSensoryRange?.Invoke(lastFindEntity);
			CacheEntityList.Remove(lastFindEntity);
		}
		LastFindEntities.Clear();
		foreach (int cacheEntity in CacheEntityList)
		{
			LastFindEntities.Add(cacheEntity);
		}
	}

	public void OnEntityExitConnectRange(int entityId)
	{
		LastFindEntities.Remove(entityId);
		CacheEntityList.Remove(entityId);
	}
}
