namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterConstraintAnnularSectorT
{
	public ESpawnMonsterConstraint Type { get; set; }

	public float InnerRadius { get; set; }

	public float OuterRadius { get; set; }

	public float Angle { get; set; }

	public ISpawnMonsterConstraintAnnularSectorT()
	{
		Type = ESpawnMonsterConstraint.CharacterForwardAnnularSector;
		InnerRadius = 0f;
		OuterRadius = 0f;
		Angle = 0f;
	}
}
