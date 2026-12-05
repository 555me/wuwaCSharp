using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class GameplayCueAdjacent : GameplayCueBase
{
	private readonly Dictionary<EntityHandle, List<int>> AdjacentCandidates = new Dictionary<EntityHandle, List<int>>();

	private readonly List<int> CueIds = new List<int>();

	private readonly List<int> TargetEntityTypes = new List<int>();

	private readonly List<(EntityHandle Handle, float ApplyTime)> PendingEntities = new List<(EntityHandle, float)>();

	private float Distance;

	private ERelation TargetRelation;

	private float SpreadDuration;

	private float ElapsedTime;

	protected override void OnInit()
	{
		CueIds.Clear();
		TargetEntityTypes.Clear();
		int parametersLength = CueConfig.ParametersLength;
		string text = ((parametersLength > 0) ? CueConfig.Parameters(0) : "");
		string[] array;
		if (!string.IsNullOrEmpty(text))
		{
			array = text.Split('#');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result) && result > 0)
				{
					CueIds.Add(result);
				}
			}
		}
		if (CueIds.Count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CueId", CueConfig.Id);
			buffer[1] = ("Parameters[0]", (parametersLength > 0) ? CueConfig.Parameters(0) : "");
			instance.Error((ELogModule)35, (ELogAuthor)29, "GameplayCueAdjacent配置错误: CueId列表为空", (ReadOnlySpan<(string, object)>)buffer);
		}
		Distance = ((parametersLength > 1 && float.TryParse(CueConfig.Parameters(1), out var result2)) ? result2 : 20000f);
		SpreadDuration = ((parametersLength > 2 && float.TryParse(CueConfig.Parameters(2), out var result3)) ? result3 : 0f);
		TargetRelation = ((parametersLength > 3 && int.TryParse(CueConfig.Parameters(3), out var result4)) ? ((ERelation)result4) : ERelation.None);
		array = ((parametersLength > 4) ? CueConfig.Parameters(4) : "0#2").Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result5))
			{
				TargetEntityTypes.Add(result5);
			}
		}
		if (TargetEntityTypes.Count == 0)
		{
			TargetEntityTypes.Add(0);
			TargetEntityTypes.Add(2);
		}
	}

	protected override void OnCreate()
	{
		if (CueIds.Count == 0)
		{
			return;
		}
		List<EntityHandle> entitiesToAdd = GetEntitiesToAdd();
		if (SpreadDuration <= 0f)
		{
			foreach (EntityHandle item in entitiesToAdd)
			{
				ApplyCueToEntity(item);
			}
			return;
		}
		SetupSpreadApplication(entitiesToAdd);
	}

	protected override void OnTick(float delta)
	{
		if (PendingEntities.Count != 0)
		{
			ElapsedTime += delta;
			while (PendingEntities.Count > 0 && ElapsedTime >= PendingEntities[0].ApplyTime)
			{
				(EntityHandle, float) tuple = PendingEntities[0];
				PendingEntities.RemoveAt(0);
				ApplyCueToEntity(tuple.Item1);
			}
		}
	}

	protected override void OnDestroy()
	{
		PendingEntities.Clear();
		foreach (var (entityHandle2, list2) in AdjacentCandidates)
		{
			if (!entityHandle2.Valid)
			{
				continue;
			}
			WorldEntity? entity = entityHandle2.Entity;
			BaseGameplayCueComponent baseGameplayCueComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseGameplayCueComponent>() : null);
			if (baseGameplayCueComponent == null)
			{
				continue;
			}
			foreach (int item in list2)
			{
				baseGameplayCueComponent.RemoveCueByHandle(item);
			}
		}
		AdjacentCandidates.Clear();
	}

	private void ApplyCueToEntity(EntityHandle entityHandle)
	{
		if (!entityHandle.Valid)
		{
			return;
		}
		WorldEntity? entity = entityHandle.Entity;
		BaseGameplayCueComponent baseGameplayCueComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseGameplayCueComponent>() : null);
		if (baseGameplayCueComponent == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int cueId in CueIds)
		{
			int num = baseGameplayCueComponent.AddCue(cueId);
			if (num != 0)
			{
				list.Add(num);
			}
		}
		if (list.Count > 0)
		{
			AdjacentCandidates[entityHandle] = list;
		}
	}

	private void SetupSpreadApplication(List<EntityHandle> candidates)
	{
		WorldEntity? entity = EntityHandle.Entity;
		BaseActorComponent baseActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null)
		{
			return;
		}
		Vector actorLocationProxy = baseActorComponent.ActorLocationProxy;
		List<(EntityHandle, double)> list = new List<(EntityHandle, double)>(candidates.Count);
		foreach (EntityHandle candidate in candidates)
		{
			WorldEntity? entity2 = candidate.Entity;
			BaseActorComponent baseActorComponent2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent2 != null)
			{
				Vector actorLocationProxy2 = baseActorComponent2.ActorLocationProxy;
				list.Add((candidate, Vector.Distance(actorLocationProxy, actorLocationProxy2)));
			}
		}
		list.Sort(((EntityHandle Handle, double Distance) a, (EntityHandle Handle, double Distance) b) => a.Distance.CompareTo(b.Distance));
		PendingEntities.Clear();
		foreach (var item in list)
		{
			PendingEntities.Add((item.Item1, (Distance > 0f) ? ((float)(item.Item2 / (double)Distance) * SpreadDuration) : 0f));
		}
		ElapsedTime = 0f;
	}

	private List<EntityHandle> GetEntitiesToAdd()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		List<EntityHandle> list = new List<EntityHandle>();
		List<EntityHandle> list2 = new List<EntityHandle>();
		CreatureModel.Instance.GetEntitiesInRange((int)Distance, (EEntityTypeQuery)496, list);
		ECamp targetCamp = ((ActorInternal is TsBaseCharacter tsBaseCharacter) ? tsBaseCharacter.Camp : ECamp.Player);
		foreach (EntityHandle item2 in list)
		{
			if (!LockOnUtils.IsValidLockOnTarget(item2))
			{
				continue;
			}
			WorldEntity? entity = item2.Entity;
			if (((entity != null) ? ((Entity)entity).GetComponent<BaseGameplayCueComponent>() : null) == null)
			{
				continue;
			}
			WorldEntity? entity2 = item2.Entity;
			BaseCharacterComponent baseCharacterComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseCharacterComponent>() : null);
			if (baseCharacterComponent == null)
			{
				continue;
			}
			ERelation campRelationship = CampUtils.GetCampRelationship(baseCharacterComponent.Actor.Camp, targetCamp);
			if (TargetRelation == ERelation.None || campRelationship == TargetRelation)
			{
				WorldEntity? entity3 = item2.Entity;
				CreatureDataComponent creatureDataComponent = ((entity3 != null) ? ((Entity)entity3).GetComponent<CreatureDataComponent>() : null);
				int item = ((creatureDataComponent == null) ? (-1) : ((int)creatureDataComponent.GetEntityType()));
				if (TargetEntityTypes.Contains(item))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}
}
