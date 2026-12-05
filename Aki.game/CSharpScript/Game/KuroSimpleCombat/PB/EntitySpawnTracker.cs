using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.KuroSimpleCombat.PB;

public class EntitySpawnTracker
{
	private readonly HashSet<int> PendingCreatureIds = new HashSet<int>();

	public readonly List<AKSC_Entity> SpawnedEntities = new List<AKSC_Entity>();

	private bool IsServerDataAllReceived;

	public Action? OnAllSpawned;

	public void Add(int creatureId)
	{
		if (!IsServerDataAllReceived)
		{
			PendingCreatureIds.Add(creatureId);
		}
	}

	public void Complete(int creatureId, AKSC_Entity? entity = null)
	{
		if (entity != null)
		{
			SpawnedEntities.Add(entity);
		}
		PendingCreatureIds.Remove(creatureId);
		TryTrigger();
	}

	public void MarkServerDone()
	{
		IsServerDataAllReceived = true;
		TryTrigger();
	}

	private void TryTrigger()
	{
		if (IsServerDataAllReceived && PendingCreatureIds.Count == 0)
		{
			OnAllSpawned?.Invoke();
			Reset();
		}
	}

	public void Reset()
	{
		IsServerDataAllReceived = false;
		PendingCreatureIds.Clear();
		SpawnedEntities.Clear();
	}
}
