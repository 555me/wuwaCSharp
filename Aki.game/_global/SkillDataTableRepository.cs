using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;

public class SkillDataTableRepository(FightDataTableCollection collection) : BaseFightDataTableRepository(collection)
{
	public readonly Dictionary<ECharacterLoadType, UDataTable> DebugTables = new Dictionary<ECharacterLoadType, UDataTable>();

	protected override void OnExtraTableAdded(UDataTable addedTable)
	{
		NotifySkillIdsChangedByTables(addedTable);
	}

	protected override void OnExtraTablesRemoved(IReadOnlyList<UDataTable> removedTables)
	{
		NotifySkillIdsChangedByTables(new List<UDataTable>(removedTables).ToArray());
	}

	protected override void OnExtraTableReplaced(UDataTable? removedTable, UDataTable? addedTable)
	{
		NotifySkillIdsChangedByTables(removedTable, addedTable);
	}

	public void SetDebugTable(ECharacterLoadType loadType, UDataTable? data)
	{
		UDataTable valueOrDefault = DebugTables.GetValueOrDefault(loadType);
		if (valueOrDefault != data)
		{
			if (data == null)
			{
				DebugTables.Remove(loadType);
				NotifySkillIdsChangedByTables(valueOrDefault);
			}
			else
			{
				DebugTables[loadType] = data;
				NotifySkillIdsChangedByTables(valueOrDefault, data);
			}
		}
	}

	public void NotifyDebugSkillIdsChanged()
	{
		NotifySkillIdsChangedByTables(new List<UDataTable>(DebugTables.Values).ToArray());
	}

	private void NotifySkillIdsChangedByTables(params UDataTable?[] tables)
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < tables.Length; i++)
		{
			foreach (int item in EnumerateIdsFromTable(tables[i], hashSet, int.Parse))
			{
				_ = item;
			}
		}
		Collection.NotifySkillIdsChanged(new List<int>(hashSet));
	}

	public ResolvedSkillInfo? FindSkillInfo(long skillId, EEntityType entityType)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		string rowName = skillId.ToString();
		if (DebugTables.TryGetValue(FightDebugUtil.DtSkillTypeForDebug, out UDataTable value))
		{
			SSkillInfo dataTableRow = DataTableUtil.GetDataTableRow<SSkillInfo>(value, rowName);
			if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
			{
				return new ResolvedSkillInfo
				{
					Info = dataTableRow,
					SourceTable = ResolveEffectiveSkillRowSource(value, rowName)
				};
			}
		}
		if (ExtraTables != null)
		{
			foreach (UDataTable extraTable in ExtraTables)
			{
				SSkillInfo dataTableRow2 = DataTableUtil.GetDataTableRow<SSkillInfo>(extraTable, rowName);
				if ((UnrealScriptStructProxy)(object)dataTableRow2 != (UnrealScriptStructProxy)null)
				{
					return new ResolvedSkillInfo
					{
						Info = dataTableRow2,
						SourceTable = ResolveEffectiveSkillRowSource(extraTable, rowName)
					};
				}
			}
		}
		if (SelfTable != null)
		{
			SSkillInfo dataTableRow3 = DataTableUtil.GetDataTableRow<SSkillInfo>(SelfTable, rowName);
			if ((UnrealScriptStructProxy)(object)dataTableRow3 != (UnrealScriptStructProxy)null)
			{
				return new ResolvedSkillInfo
				{
					Info = dataTableRow3,
					SourceTable = ResolveEffectiveSkillRowSource(SelfTable, rowName)
				};
			}
		}
		UDataTable gameplayCommonSkillInfoTable = GameplayCommonFightDataTables.GetGameplayCommonSkillInfoTable(entityType);
		if (gameplayCommonSkillInfoTable != null)
		{
			SSkillInfo dataTableRow4 = DataTableUtil.GetDataTableRow<SSkillInfo>(gameplayCommonSkillInfoTable, rowName);
			if ((UnrealScriptStructProxy)(object)dataTableRow4 != (UnrealScriptStructProxy)null)
			{
				return new ResolvedSkillInfo
				{
					Info = dataTableRow4,
					SourceTable = ResolveEffectiveSkillRowSource(gameplayCommonSkillInfoTable, rowName)
				};
			}
		}
		UDataTable commonSkillInfoTable = GetCommonSkillInfoTable(entityType);
		if (commonSkillInfoTable != null)
		{
			SSkillInfo dataTableRow5 = DataTableUtil.GetDataTableRow<SSkillInfo>(commonSkillInfoTable, rowName);
			if ((UnrealScriptStructProxy)(object)dataTableRow5 != (UnrealScriptStructProxy)null)
			{
				return new ResolvedSkillInfo
				{
					Info = dataTableRow5,
					SourceTable = ResolveEffectiveSkillRowSource(commonSkillInfoTable, rowName)
				};
			}
		}
		return null;
	}

	public override UDataTable? GetTable(EFightDataTableSourceType tableSourceType, Nullable entityType = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		UDataTable table = base.GetTable(tableSourceType, entityType);
		if (table != null)
		{
			return table;
		}
		if ((tableSourceType & EFightDataTableSourceType.Common) != 0 && entityType.HasValue)
		{
			return GameplayCommonFightDataTables.GetGameplayCommonSkillInfoTable(entityType.Value) ?? GetCommonSkillInfoTable(entityType.Value);
		}
		return null;
	}

	public IEnumerable<int> EnumerateSkillIds(EFightDataTableSourceType tableSourceType, EEntityType entityType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> cacheSkillIds = new HashSet<int>();
		if (ExtraTables != null && (tableSourceType & EFightDataTableSourceType.Extra) != 0)
		{
			foreach (UDataTable extraTable in ExtraTables)
			{
				foreach (int item in EnumerateIdsFromTable(extraTable, cacheSkillIds, int.Parse))
				{
					yield return item;
				}
			}
		}
		if (SelfTable != null && (tableSourceType & EFightDataTableSourceType.Self) != 0)
		{
			foreach (int item2 in EnumerateIdsFromTable(SelfTable, cacheSkillIds, int.Parse))
			{
				yield return item2;
			}
		}
		if ((tableSourceType & EFightDataTableSourceType.Common) == 0)
		{
			yield break;
		}
		foreach (int item3 in EnumerateIdsFromTable(GameplayCommonFightDataTables.GetGameplayCommonSkillInfoTable(entityType), cacheSkillIds, int.Parse))
		{
			yield return item3;
		}
		foreach (string commonSkillRowName in GetCommonSkillRowNames(entityType))
		{
			int num = int.Parse(commonSkillRowName);
			if (cacheSkillIds.Add(num))
			{
				yield return num;
			}
		}
	}

	public IEnumerable<DataTableKeyRow<SSkillInfo>> EnumerateSkillInfoRows(EFightDataTableSourceType tableSourceType, EEntityType entityType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> cacheRowNames = new HashSet<string>();
		if (ExtraTables != null && (tableSourceType & EFightDataTableSourceType.Extra) != 0)
		{
			foreach (UDataTable extraTable in ExtraTables)
			{
				foreach (DataTableKeyRow<SSkillInfo> item in EnumerateRowsFromTable<SSkillInfo>(extraTable, cacheRowNames))
				{
					yield return item;
				}
			}
		}
		if (SelfTable != null && (tableSourceType & EFightDataTableSourceType.Self) != 0)
		{
			foreach (DataTableKeyRow<SSkillInfo> item2 in EnumerateRowsFromTable<SSkillInfo>(SelfTable, cacheRowNames))
			{
				yield return item2;
			}
		}
		if ((tableSourceType & EFightDataTableSourceType.Common) == 0)
		{
			yield break;
		}
		foreach (DataTableKeyRow<SSkillInfo> item3 in EnumerateRowsFromTable<SSkillInfo>(GameplayCommonFightDataTables.GetGameplayCommonSkillInfoTable(entityType), cacheRowNames))
		{
			yield return item3;
		}
		foreach (DataTableKeyRow<SSkillInfo> item4 in EnumerateRowsFromTable<SSkillInfo>(GetCommonSkillInfoTable(entityType), cacheRowNames))
		{
			yield return item4;
		}
	}

	private static UDataTable ResolveEffectiveSkillRowSource(UDataTable table, string rowName)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FName value = FNameUtil.GetDynamicFName(rowName).Value;
		UDataTable val = table;
		while (((UnrealUObject)val).IsA(UKuroDerivedDataTable.StaticClass()))
		{
			UKuroDerivedDataTable val2 = (UKuroDerivedDataTable)val;
			if (val2.IsChildOnlyRow(value) || val2.HasAnyOverrideInRow(value) || val2.ParentDataTable == null)
			{
				return val;
			}
			val = val2.ParentDataTable;
		}
		return val;
	}

	private static UDataTable? GetCommonSkillInfoTable(EEntityType entityType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)entityType != 0)
		{
			if ((int)entityType != 2)
			{
				if ((int)entityType == 7)
				{
					return WorldConfig.Instance.GetVisionCommonSkillInfo();
				}
				return null;
			}
			return WorldConfig.Instance.GetMonsterCommonSkillInfo();
		}
		return WorldConfig.Instance.GetRoleCommonSkillInfo();
	}

	private static List<string> GetCommonSkillRowNames(EEntityType entityType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)entityType != 0)
		{
			if ((int)entityType != 2)
			{
				if ((int)entityType == 7)
				{
					return WorldConfig.Instance.GetVisionCommonSkillRowNames();
				}
				return new List<string>();
			}
			return WorldConfig.Instance.GetMonsterCommonSkillRowNames();
		}
		return WorldConfig.Instance.GetRoleCommonSkillRowNames();
	}

	private static IEnumerable<T> EnumerateIdsFromTable<T>(UDataTable? table, HashSet<T> cacheIds, Func<string, T> convert)
	{
		if (table == null)
		{
			yield break;
		}
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(table, list);
		foreach (string item in list)
		{
			T val = convert(item);
			if (cacheIds.Add(val))
			{
				yield return val;
			}
		}
	}

	private static IEnumerable<DataTableKeyRow<T>> EnumerateRowsFromTable<T>(UDataTable? table, HashSet<string> cacheRowNames) where T : UnrealScriptStructProxy, IUnrealScriptStructProxy
	{
		if (table == null)
		{
			yield break;
		}
		List<DataTableKeyRow<T>> list = new List<DataTableKeyRow<T>>();
		DataTableUtil.GetDataTableAllRowWithKeysFromTable(table, list);
		foreach (DataTableKeyRow<T> item in list)
		{
			string key = item.Key;
			if (key != null && cacheRowNames.Add(key))
			{
				yield return item;
			}
		}
	}
}
