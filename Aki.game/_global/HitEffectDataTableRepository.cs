using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class HitEffectDataTableRepository : BaseFightDataTableRepository
{
	public HitEffectDataTableRepository(FightDataTableCollection collection)
		: base(collection)
	{
	}

	public SHitEffect? FindHitEffect(string rowName)
	{
		if (ExtraTables != null)
		{
			foreach (UDataTable extraTable in ExtraTables)
			{
				SHitEffect dataTableRow = DataTableUtil.GetDataTableRow<SHitEffect>(extraTable, rowName);
				if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
				{
					return dataTableRow;
				}
			}
		}
		SHitEffect dataTableRow2 = DataTableUtil.GetDataTableRow<SHitEffect>(SelfTable, rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRow2 != (UnrealScriptStructProxy)null)
		{
			return dataTableRow2;
		}
		SHitEffect dataTableRow3 = DataTableUtil.GetDataTableRow<SHitEffect>(GameplayCommonFightDataTables.GetGameplayCommonHitEffectDataTable(), rowName);
		if ((UnrealScriptStructProxy)(object)dataTableRow3 != (UnrealScriptStructProxy)null)
		{
			return dataTableRow3;
		}
		return DataTableUtil.GetDataTableRow<SHitEffect>(GetCommonHitEffectDataTable(), rowName);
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
			val = GameplayCommonFightDataTables.GetGameplayCommonHitEffectDataTable() ?? GetCommonHitEffectDataTable();
		}
		return val;
	}

	public static UDataTable? GetCommonHitEffectDataTable()
	{
		return WorldConfig.Instance.GetCommonHitEffectData();
	}
}
