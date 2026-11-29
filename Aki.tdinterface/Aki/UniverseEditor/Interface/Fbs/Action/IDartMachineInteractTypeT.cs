using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDartMachineInteractTypeT
{
	public EDartInteractType Type { get; set; }

	public List<int> CanInviteCompetitorIds { get; set; }

	public int ChampionId { get; set; }

	public byte NullMask { get; set; }

	public IDartMachineInteractTypeT()
	{
		Type = EDartInteractType.Machine;
		CanInviteCompetitorIds = null;
		ChampionId = 0;
		NullMask = 0;
	}
}
