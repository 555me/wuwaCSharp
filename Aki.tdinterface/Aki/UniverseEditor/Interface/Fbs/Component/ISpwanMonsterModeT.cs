namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpwanMonsterModeT
{
	public ESpawnMonsterConstraint Type { get; set; }

	public ISpwanMonsterModeT()
	{
		Type = ESpawnMonsterConstraint.CharacterForwardAnnularSector;
	}
}
