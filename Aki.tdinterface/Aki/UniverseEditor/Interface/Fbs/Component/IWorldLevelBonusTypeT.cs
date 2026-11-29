namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWorldLevelBonusTypeT
{
	public EWorldLevelBonus Type { get; set; }

	public IWorldLevelBonusTypeT()
	{
		Type = EWorldLevelBonus.WorldLevelTable;
	}
}
