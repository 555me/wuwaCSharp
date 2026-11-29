using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBattleLogAggregator
{
	private readonly Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo> SelfDmgMap = new Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo>();

	private readonly Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo> OppDmgMap = new Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo>();

	private int SelfDmgTotal;

	private int OppDmgTotal;

	private readonly Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo> SelfHealMap = new Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo>();

	private readonly Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo> OppHealMap = new Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo>();

	private int SelfHealTotal;

	private int OppHealTotal;

	public IReadOnlyDictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo> GetDamage(bool isSelfSide)
	{
		if (!isSelfSide)
		{
			return OppDmgMap;
		}
		return SelfDmgMap;
	}

	public IReadOnlyDictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo> GetHeal(bool isSelfSide)
	{
		if (!isSelfSide)
		{
			return OppHealMap;
		}
		return SelfHealMap;
	}

	public void AddDamage(DangoBrawlDamageEvent evt, bool isSelfSide)
	{
		if (isSelfSide)
		{
			SelfDmgTotal = AddTo(evt, SelfDmgMap, SelfDmgTotal);
		}
		else
		{
			OppDmgTotal = AddTo(evt, OppDmgMap, OppDmgTotal);
		}
	}

	public void AddHeal(DangoBrawlDamageEvent evt, bool isSelfSide)
	{
		if (isSelfSide)
		{
			SelfHealTotal = AddTo(evt, SelfHealMap, SelfHealTotal);
		}
		else
		{
			OppHealTotal = AddTo(evt, OppHealMap, OppHealTotal);
		}
	}

	public void Reset()
	{
		SelfDmgMap.Clear();
		OppDmgMap.Clear();
		SelfDmgTotal = 0;
		OppDmgTotal = 0;
		SelfHealMap.Clear();
		OppHealMap.Clear();
		SelfHealTotal = 0;
		OppHealTotal = 0;
	}

	private static int AddTo(DangoBrawlDamageEvent evt, Dictionary<(EDangoBrawlDamageSource, int), DangoBrawlBattleLogInfo> map, int total)
	{
		if (!CanLogEntry(evt))
		{
			return total;
		}
		total += evt.Value;
		int item = ((evt.Source == EDangoBrawlDamageSource.Weapon && evt.SourceItemUid != 0) ? evt.SourceItemUid : evt.SourceConfigId);
		(EDangoBrawlDamageSource, int) key = (evt.Source, item);
		if (!map.TryGetValue(key, out DangoBrawlBattleLogInfo value))
		{
			value = (map[key] = new DangoBrawlBattleLogInfo
			{
				ItemUId = evt.SourceItemUid,
				ConfigId = evt.SourceConfigId,
				Source = evt.Source
			});
		}
		value.Value += evt.Value;
		if (total <= 0)
		{
			return total;
		}
		foreach (DangoBrawlBattleLogInfo value2 in map.Values)
		{
			value2.DamagePercent = (float)value2.Value / (float)total;
		}
		return total;
	}

	private static bool CanLogEntry(DangoBrawlDamageEvent evt)
	{
		if (evt.SourceConfigId > 0)
		{
			return true;
		}
		if (evt.SourceConfigId != -1001)
		{
			return evt.SourceConfigId == -1002;
		}
		return true;
	}
}
