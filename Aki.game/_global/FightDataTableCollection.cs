using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class FightDataTableCollection
{
	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ECharacterLoadType, UDataTable> EmptyDebugTables = new Dictionary<ECharacterLoadType, UDataTable>();

	private readonly SkillDataTableRepository SkillRepository;

	private readonly BulletDataTableRepository BulletRepository;

	private readonly HitEffectDataTableRepository HitEffectRepository;

	private ISkillTableChangeListener? SkillTableChangeListener;

	public readonly int EntityId;

	public FightDataTableCollection(int entityId)
	{
		EntityId = entityId;
		SkillRepository = new SkillDataTableRepository(this);
		BulletRepository = new BulletDataTableRepository(this);
		HitEffectRepository = new HitEffectDataTableRepository(this);
	}

	public void SetSkillTableChangeListener(ISkillTableChangeListener? listener)
	{
		SkillTableChangeListener = listener;
	}

	public void NotifySkillIdsChanged(IReadOnlyList<int> candidateSkillIds)
	{
		SkillTableChangeListener?.OnSkillIdsChanged(candidateSkillIds);
	}

	public void NotifyDebugSkillIdsChanged()
	{
		SkillRepository.NotifyDebugSkillIdsChanged();
	}

	public void SetTable(EFightDataTableKind kind, UDataTable? data, EFightDataTableSourceType tableSourceType)
	{
		if (tableSourceType == EFightDataTableSourceType.Self)
		{
			GetRepository(kind).SelfTable = data;
			if (kind == EFightDataTableKind.Bullet)
			{
				BulletConfig.Instance.EnqueueSelfPreload(EntityId, data);
			}
		}
	}

	public void ClearTables(EFightDataTableKind kind, EFightDataTableSourceType tableSourceType)
	{
		if (tableSourceType == EFightDataTableSourceType.Extra)
		{
			GetRepository(kind).ClearExtraTables();
		}
	}

	public void AddTable(EFightDataTableKind kind, UDataTable? data, EFightDataTableSourceType tableSourceType = EFightDataTableSourceType.Extra)
	{
		if (tableSourceType == EFightDataTableSourceType.Extra)
		{
			GetRepository(kind).AddExtraTable(data);
		}
	}

	public void RemoveTable(EFightDataTableKind kind, UDataTable? data, EFightDataTableSourceType tableSourceType)
	{
		if (tableSourceType == EFightDataTableSourceType.Extra)
		{
			GetRepository(kind).RemoveExtraTable(data);
		}
	}

	public void ReplaceTable(EFightDataTableKind kind, UDataTable? oldData, UDataTable? newData, EFightDataTableSourceType tableSourceType)
	{
		if (tableSourceType == EFightDataTableSourceType.Extra)
		{
			GetRepository(kind).ReplaceExtraTable(oldData, newData);
		}
	}

	public UDataTable? GetTable(EFightDataTableKind kind, EFightDataTableSourceType tableSourceType, EEntityType entityType)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return kind switch
		{
			EFightDataTableKind.Skill => SkillRepository.GetTable(tableSourceType, entityType), 
			EFightDataTableKind.Bullet => BulletRepository.GetTable(tableSourceType), 
			EFightDataTableKind.HitEffect => HitEffectRepository.GetTable(tableSourceType), 
			_ => (UDataTable?)null, 
		};
	}

	public void SetDebugTable(EFightDataTableKind kind, ECharacterLoadType loadType, UDataTable? data)
	{
		if (kind == EFightDataTableKind.Skill)
		{
			SkillRepository.SetDebugTable(loadType, data);
		}
	}

	public Dictionary<ECharacterLoadType, UDataTable> GetDebugTables(EFightDataTableKind kind)
	{
		if (kind == EFightDataTableKind.Skill)
		{
			return SkillRepository.DebugTables;
		}
		return EmptyDebugTables;
	}

	public IEnumerable<DataTableKeyRow<SSkillInfo>> EnumerateSkillInfoRows(EFightDataTableSourceType tableSourceType, EEntityType entityType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return SkillRepository.EnumerateSkillInfoRows(tableSourceType, entityType);
	}

	public IEnumerable<int> EnumerateSkillIds(EFightDataTableSourceType tableSourceType, EEntityType entityType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return SkillRepository.EnumerateSkillIds(tableSourceType, entityType);
	}

	public ResolvedSkillInfo? FindSkillInfo(long skillId, EEntityType entityType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return SkillRepository.FindSkillInfo(skillId, entityType);
	}

	public ResolvedBulletDataMain? FindBulletDataMain(string rowName)
	{
		return BulletRepository.FindBulletDataMain(rowName);
	}

	public IEnumerable<long> EnumerateBulletIds(EFightDataTableSourceType tableSourceType)
	{
		return BulletRepository.EnumerateBulletIds(tableSourceType);
	}

	public SHitEffect? FindHitEffect(string rowName)
	{
		return HitEffectRepository.FindHitEffect(rowName);
	}

	private BaseFightDataTableRepository GetRepository(EFightDataTableKind kind)
	{
		return kind switch
		{
			EFightDataTableKind.Skill => (BaseFightDataTableRepository)SkillRepository, 
			EFightDataTableKind.Bullet => BulletRepository, 
			EFightDataTableKind.HitEffect => HitEffectRepository, 
			_ => SkillRepository, 
		};
	}
}
