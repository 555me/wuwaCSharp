namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWorldLevelTableT
{
	public EWorldLevelBonus Type { get; set; }

	public int WorldLevelBonusId { get; set; }

	public byte NullMask { get; set; }

	public IWorldLevelTableT()
	{
		Type = EWorldLevelBonus.WorldLevelTable;
		WorldLevelBonusId = 0;
		NullMask = 0;
	}
}
