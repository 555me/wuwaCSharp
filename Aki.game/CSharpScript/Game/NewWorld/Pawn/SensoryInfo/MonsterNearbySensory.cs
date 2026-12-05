using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.Pawn.Controllers;

namespace CSharpScript.Game.NewWorld.Pawn.SensoryInfo;

public class MonsterNearbySensory : BaseSensoryInfo
{
	[StaticVariableRuleIgnore]
	private static readonly HashSet<ECamp> MonsterCamp = new HashSet<ECamp>
	{
		ECamp.Monster,
		ECamp.liufangzhe_e,
		ECamp.Common_enemy
	};

	protected readonly List<int> CacheEntityList = new List<int>();

	protected readonly HashSet<int> LastFindEntities = new HashSet<int>();

	public Func<Entity, bool>? OnEnterSensoryRange;

	public Action<int>? OnExitSensoryRange;

	public override ESensoryInfoType SensoryInfoType => ESensoryInfoType.EnterAndExit;

	protected override void OnInit(params object[] @params)
	{
		SensoryRange = (float)@params[0];
	}

	protected override void OnTick(float delta)
	{
	}

	protected override void OnClear()
	{
		LastFindEntities.Clear();
		CacheEntityList.Clear();
		OnEnterSensoryRange = null;
		OnExitSensoryRange = null;
	}

	public override void ClearCacheList()
	{
		CacheEntityList.Clear();
	}

	public override bool CheckEntity(Entity entity)
	{
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			if (component.IsMonster())
			{
				return MonsterCamp.Contains(component.GetEntityCamp());
			}
			return false;
		}
		return false;
	}

	public override void EnterRange(Entity entity)
	{
		InRange = true;
		if (LastFindEntities.Contains(((ObjectBase)entity).Id) || (SensoryInfoType & ESensoryInfoType.EnterAndExit) == 0 || OnEnterSensoryRange == null || OnEnterSensoryRange(entity))
		{
			CacheEntityList.Add(((ObjectBase)entity).Id);
			LastFindEntities.Remove(((ObjectBase)entity).Id);
		}
	}

	public override void ExitRange()
	{
		InRange = CacheEntityList.Count != 0;
		if ((SensoryInfoType & ESensoryInfoType.EnterAndExit) != 0)
		{
			foreach (int lastFindEntity in LastFindEntities)
			{
				OnExitSensoryRange?.Invoke(lastFindEntity);
			}
		}
		LastFindEntities.Clear();
		foreach (int cacheEntity in CacheEntityList)
		{
			LastFindEntities.Add(cacheEntity);
		}
	}
}
