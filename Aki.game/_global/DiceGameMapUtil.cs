using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

internal static class DiceGameMapUtil
{
	private const string AreaToMaskCodeTablePath = "/Game/Aki/Data/PathLine/FogLine/DT_AreaToMaskCode.DT_AreaToMaskCode";

	internal static int GetMapId(DiceGameMapNpcData? npc, IReadOnlyList<DiceGameNpcParam> npcParams)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (npc != null)
		{
			DiceGameNpc config = npc.Config;
			if (config.MapId > 0)
			{
				config = npc.Config;
				return config.MapId;
			}
		}
		if (npcParams.Count <= 0)
		{
			return 0;
		}
		DiceGameNpcParam val = npcParams[0];
		return val.MapId;
	}

	internal static HashSet<int> LoadAllFogIds()
	{
		UDataTable table = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/PathLine/FogLine/DT_AreaToMaskCode.DT_AreaToMaskCode", "Ui.MapUi");
		List<string> list = new List<string>();
		DataTableUtil.GetDataTableAllRowNamesFromTable(table, list);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (string item in list)
		{
			if (int.TryParse(item, out var result))
			{
				hashSet.Add(result);
			}
		}
		return hashSet;
	}
}
