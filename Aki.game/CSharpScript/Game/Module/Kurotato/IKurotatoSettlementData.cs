using System.Collections.Generic;

namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoSettlementData
{
	bool IsPass { get; set; }

	long CompletionTime { get; set; }

	List<KurotatoItemData> ItemPanelData { get; set; }

	List<KurotatoWeaponData> WeaponPanelData { get; set; }

	int PassWaveCount { get; set; }

	int CumulativeKills { get; set; }

	Dictionary<int, int> PropertyMap { get; set; }

	List<int> UnlockWeapons { get; set; }

	List<int> UnlockItems { get; set; }

	List<int> UnlockRoles { get; set; }
}
