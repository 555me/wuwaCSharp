using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoSettlementData : IKurotatoSettlementData
{
	public bool IsPass { get; set; }

	public long CompletionTime { get; set; }

	public List<KurotatoItemData> ItemPanelData { get; set; }

	public List<KurotatoWeaponData> WeaponPanelData { get; set; }

	public int PassWaveCount { get; set; }

	public int CumulativeKills { get; set; }

	public Dictionary<int, int> PropertyMap { get; set; }

	public List<int> UnlockWeapons { get; set; }

	public List<int> UnlockItems { get; set; }

	public List<int> UnlockRoles { get; set; }
}
