using System;
using System.Collections.Generic;
using UnrealEngine;

public abstract class BaseFightDataTableRepository
{
	public UDataTable? SelfTable;

	public List<UDataTable>? ExtraTables;

	protected readonly FightDataTableCollection Collection;

	public BaseFightDataTableRepository(FightDataTableCollection collection)
	{
		Collection = collection;
	}

	protected virtual void OnExtraTableAdded(UDataTable addedTable)
	{
	}

	protected virtual void OnExtraTablesRemoved(IReadOnlyList<UDataTable> removedTables)
	{
	}

	protected virtual void OnExtraTableReplaced(UDataTable? removedTable, UDataTable? addedTable)
	{
		if (removedTable != null)
		{
			OnExtraTablesRemoved(new UDataTable[1] { removedTable });
		}
		if (addedTable != null)
		{
			OnExtraTableAdded(addedTable);
		}
	}

	public virtual UDataTable? GetTable(EFightDataTableSourceType tableSourceType, Nullable entityType = null)
	{
		if ((tableSourceType & EFightDataTableSourceType.Extra) != 0)
		{
			List<UDataTable> extraTables = ExtraTables;
			if (extraTables != null && extraTables.Count > 0)
			{
				return ExtraTables[0];
			}
		}
		if ((tableSourceType & EFightDataTableSourceType.Self) != 0 && SelfTable != null)
		{
			return SelfTable;
		}
		return null;
	}

	public void ClearExtraTables()
	{
		if (ExtraTables != null)
		{
			List<UDataTable> extraTables = ExtraTables;
			ExtraTables = null;
			OnExtraTablesRemoved(extraTables);
		}
	}

	public void AddExtraTable(UDataTable? data)
	{
		if (data == null)
		{
			return;
		}
		List<UDataTable>? extraTables = ExtraTables;
		if (extraTables == null || !extraTables.Contains(data))
		{
			if (ExtraTables == null)
			{
				ExtraTables = new List<UDataTable>();
			}
			ExtraTables.Add(data);
			OnExtraTableAdded(data);
		}
	}

	public void RemoveExtraTable(UDataTable? data)
	{
		if (data == null || ExtraTables == null)
		{
			return;
		}
		int num = ExtraTables.IndexOf(data);
		if (num >= 0)
		{
			ExtraTables.RemoveAt(num);
			if (ExtraTables.Count <= 0)
			{
				ExtraTables = null;
			}
			OnExtraTablesRemoved(new UDataTable[1] { data });
		}
	}

	public void ReplaceExtraTable(UDataTable? oldData, UDataTable? newData)
	{
		if (oldData == newData)
		{
			return;
		}
		int num = ((oldData != null && ExtraTables != null) ? ExtraTables.IndexOf(oldData) : (-1));
		UDataTable val = ((num >= 0) ? oldData : null);
		if (num >= 0)
		{
			ExtraTables.RemoveAt(num);
			if (ExtraTables.Count <= 0)
			{
				ExtraTables = null;
			}
		}
		UDataTable val2 = null;
		if (newData != null)
		{
			List<UDataTable>? extraTables = ExtraTables;
			if (extraTables == null || !extraTables.Contains(newData))
			{
				if (ExtraTables == null)
				{
					ExtraTables = new List<UDataTable>();
				}
				if (num >= 0 && num <= ExtraTables.Count)
				{
					ExtraTables.Insert(num, newData);
				}
				else
				{
					ExtraTables.Add(newData);
				}
				val2 = newData;
			}
		}
		if (val != null || val2 != null)
		{
			OnExtraTableReplaced(val, val2);
		}
	}
}
