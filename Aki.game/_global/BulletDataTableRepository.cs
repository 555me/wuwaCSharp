using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;

public class BulletDataTableRepository : BaseFightDataTableRepository
{
	public BulletDataTableRepository(FightDataTableCollection collection)
		: base(collection)
	{
	}

	protected override void OnExtraTableAdded(UDataTable addedTable)
	{
		BulletConfig.Instance.EnqueueExtraPreload(Collection.EntityId, addedTable);
	}

	protected override void OnExtraTablesRemoved(IReadOnlyList<UDataTable> removedTables)
	{
		foreach (UDataTable removedTable in removedTables)
		{
			BulletConfig.Instance.RemoveEntityExtraBulletCacheByTable(Collection.EntityId, removedTable);
			BulletConfig.Instance.CancelExtraPreload(Collection.EntityId, removedTable);
		}
	}

	protected override void OnExtraTableReplaced(UDataTable? removedTable, UDataTable? addedTable)
	{
		if (removedTable != null)
		{
			BulletConfig.Instance.RemoveEntityExtraBulletCacheByTable(Collection.EntityId, removedTable);
			BulletConfig.Instance.CancelExtraPreload(Collection.EntityId, removedTable);
		}
		if (addedTable != null)
		{
			BulletConfig.Instance.EnqueueExtraPreload(Collection.EntityId, addedTable);
		}
	}

	public IEnumerable<long> EnumerateBulletIds(EFightDataTableSourceType tableSourceType)
	{
		HashSet<long> cacheBulletIds = new HashSet<long>();
		if (ExtraTables != null && (tableSourceType & EFightDataTableSourceType.Extra) != 0)
		{
			foreach (UDataTable extraTable in ExtraTables)
			{
				foreach (long item in EnumerateIdsFromTable(extraTable, cacheBulletIds))
				{
					yield return item;
				}
			}
		}
		if (SelfTable != null && (tableSourceType & EFightDataTableSourceType.Self) != 0)
		{
			foreach (long item2 in EnumerateIdsFromTable(SelfTable, cacheBulletIds))
			{
				yield return item2;
			}
		}
		if ((tableSourceType & EFightDataTableSourceType.Common) == 0)
		{
			yield break;
		}
		foreach (long item3 in EnumerateIdsFromTable(GameplayCommonFightDataTables.GetGameplayCommonBulletDataTable(), cacheBulletIds))
		{
			yield return item3;
		}
		foreach (long item4 in EnumerateIdsFromTable(GetCommonBulletDataTable(), cacheBulletIds))
		{
			yield return item4;
		}
	}

	public ResolvedBulletDataMain? FindBulletDataMain(string rowName)
	{
		if (ExtraTables != null)
		{
			foreach (UDataTable extraTable in ExtraTables)
			{
				SReBulletDataMain dataTableRow = DataTableUtil.GetDataTableRow<SReBulletDataMain>(extraTable, rowName);
				if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
				{
					return new ResolvedBulletDataMain
					{
						Info = dataTableRow,
						SourceTable = extraTable,
						SourceType = EResolvedDataSourceType.Extra
					};
				}
			}
		}
		SReBulletDataMain dataTableRow2 = DataTableUtil.GetDataTableRow<SReBulletDataMain>(SelfTable, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRow2 != (UnrealScriptStructProxy)null && SelfTable != null)
		{
			return new ResolvedBulletDataMain
			{
				Info = dataTableRow2,
				SourceTable = SelfTable,
				SourceType = EResolvedDataSourceType.Self
			};
		}
		return FindCommonBulletDataMain(rowName);
	}

	public static ResolvedBulletDataMain? FindCommonBulletDataMain(string rowName)
	{
		UDataTable gameplayCommonBulletDataTable = GameplayCommonFightDataTables.GetGameplayCommonBulletDataTable();
		SReBulletDataMain dataTableRow = DataTableUtil.GetDataTableRow<SReBulletDataMain>(gameplayCommonBulletDataTable, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null && gameplayCommonBulletDataTable != null)
		{
			return new ResolvedBulletDataMain
			{
				Info = dataTableRow,
				SourceTable = gameplayCommonBulletDataTable,
				SourceType = EResolvedDataSourceType.GameplayCommon
			};
		}
		UDataTable commonBulletDataTable = GetCommonBulletDataTable();
		SReBulletDataMain dataTableRow2 = DataTableUtil.GetDataTableRow<SReBulletDataMain>(commonBulletDataTable, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRow2 != (UnrealScriptStructProxy)null && commonBulletDataTable != null)
		{
			return new ResolvedBulletDataMain
			{
				Info = dataTableRow2,
				SourceTable = commonBulletDataTable,
				SourceType = EResolvedDataSourceType.GlobalCommon
			};
		}
		return null;
	}

	public override UDataTable? GetTable(EFightDataTableSourceType tableSourceType, Nullable entityType = null)
	{
		UDataTable? val = base.GetTable(tableSourceType, entityType);
		if (val == null)
		{
			if ((tableSourceType & EFightDataTableSourceType.Common) == 0)
			{
				return null;
			}
			val = GameplayCommonFightDataTables.GetGameplayCommonBulletDataTable() ?? GetCommonBulletDataTable();
		}
		return val;
	}

	public static UDataTable? GetCommonBulletDataTable()
	{
		return WorldConfig.Instance.GetCommonBulletData();
	}

	private static IEnumerable<long> EnumerateIdsFromTable(UDataTable? table, HashSet<long> cacheIds)
	{
		if (table == null)
		{
			yield break;
		}
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(table, list);
		foreach (string item in list)
		{
			long num = long.Parse(item);
			if (cacheIds.Add(num))
			{
				yield return num;
			}
		}
	}
}
