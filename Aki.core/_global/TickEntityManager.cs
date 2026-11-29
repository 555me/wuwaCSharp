using System.Collections.Generic;

public class TickEntityManager
{
	private readonly Dictionary<int, TickEntityGroup> TickEntityMap = new Dictionary<int, TickEntityGroup>();

	private readonly List<TickEntityGroup> TickEntityQueue = new List<TickEntityGroup>();

	private readonly Dictionary<int, int> EntityPriority = new Dictionary<int, int>();

	private bool Ticking;

	private readonly List<Entity> CreateEntities = new List<Entity>();

	private readonly List<int> DestroyEntities = new List<int>();

	[StaticVariableRuleIgnore]
	private static readonly Stat ForceTickStat = Stat.Create("TickEntityManager.ForceTick");

	[StaticVariableRuleIgnore]
	private static readonly Stat TickStat = Stat.Create("TickEntityManager.Tick");

	[StaticVariableRuleIgnore]
	private static readonly Stat ForceAfterTickStat = Stat.Create("TickEntityManager.ForceAfterTick");

	[StaticVariableRuleIgnore]
	private static readonly Stat AfterTickStat = Stat.Create("TickEntityManager.AfterTick");

	private const int BINARY_SEARCH_THREADHOLD = 4;

	public void Add(Entity entity, int priority)
	{
		EntityPriority[entity.Id] = priority;
		if (Ticking)
		{
			CreateEntities.Add(entity);
		}
		else
		{
			AddInternal(entity, priority);
		}
	}

	private void AddInternal(Entity entity, int priority)
	{
		if (!TickEntityMap.TryGetValue(priority, out TickEntityGroup value))
		{
			value = new TickEntityGroup(priority);
			TickEntityMap[priority] = value;
			TickEntityQueue.Insert(SearchQueue(priority), value);
		}
		value.Entities[entity.Id] = entity;
	}

	private int SearchQueue(int priority)
	{
		int count = TickEntityQueue.Count;
		if (count < 4)
		{
			for (int i = 0; i < count; i++)
			{
				if (TickEntityQueue[i].Priority < priority)
				{
					return i;
				}
			}
			return count;
		}
		if (TickEntityQueue[0].Priority < priority)
		{
			return 0;
		}
		int num = 0;
		int num2 = count;
		while (num2 - num > 1)
		{
			int num3 = num + num2 >> 1;
			if (TickEntityQueue[num3].Priority > priority)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		return num2;
	}

	public void Delete(int entityId)
	{
		if (EntityPriority.TryGetValue(entityId, out var value))
		{
			if (Ticking)
			{
				DestroyEntities.Add(entityId);
			}
			else
			{
				DeleteInternal(entityId, value);
			}
		}
	}

	private void DeleteInternal(int entityId, int priority)
	{
		EntityPriority.Remove(entityId);
		TickEntityMap[priority].Entities.Remove(entityId);
	}

	public void ForceTick(float delta)
	{
		Ticking = true;
		foreach (TickEntityGroup item in TickEntityQueue)
		{
			foreach (Entity value in item.Entities.Values)
			{
				if (value.Valid && value.IsInit)
				{
					value.ForceTick(delta);
				}
			}
		}
		Ticking = false;
		CreateAndDestroyInternal();
	}

	public void Tick(float delta)
	{
		if (GameBudgetInterfaceController.IsOpen)
		{
			return;
		}
		Ticking = true;
		foreach (TickEntityGroup item in TickEntityQueue)
		{
			foreach (Entity value in item.Entities.Values)
			{
				if (value.Valid && value.IsInit)
				{
					value.Tick(delta);
				}
			}
		}
		Ticking = false;
		CreateAndDestroyInternal();
	}

	public void ForceAfterTick(float delta)
	{
		Ticking = true;
		foreach (TickEntityGroup item in TickEntityQueue)
		{
			foreach (Entity value in item.Entities.Values)
			{
				if (value.Valid && value.IsInit)
				{
					value.ForceAfterTick(delta);
				}
			}
		}
		Ticking = false;
		CreateAndDestroyInternal();
	}

	public void AfterTick(float delta)
	{
		if (GameBudgetInterfaceController.IsOpen)
		{
			return;
		}
		Ticking = true;
		foreach (TickEntityGroup item in TickEntityQueue)
		{
			foreach (Entity value in item.Entities.Values)
			{
				if (value.Valid && value.IsInit)
				{
					value.AfterTick(delta);
				}
			}
		}
		Ticking = false;
		CreateAndDestroyInternal();
	}

	private void CreateAndDestroyInternal()
	{
		foreach (Entity createEntity in CreateEntities)
		{
			if (createEntity.Valid && EntityPriority.TryGetValue(createEntity.Id, out var value))
			{
				AddInternal(createEntity, value);
			}
		}
		CreateEntities.Clear();
		foreach (int destroyEntity in DestroyEntities)
		{
			if (EntityPriority.TryGetValue(destroyEntity, out var value2))
			{
				DeleteInternal(destroyEntity, value2);
			}
		}
		DestroyEntities.Clear();
	}

	public void Clear()
	{
		TickEntityMap.Clear();
		TickEntityQueue.Clear();
	}
}
