namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAreaBounsT
{
	public EWorldLevelBonus Type { get; set; }

	public IAreaBounsT()
	{
		Type = EWorldLevelBonus.WorldLevelTable;
	}
}
