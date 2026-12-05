namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterPointT
{
	public EPointChooseType Type { get; set; }

	public ISearchSpawnMonsterPointT RangeConstraint { get; set; }

	public ISpawnMonsterPointT()
	{
		Type = EPointChooseType.SpawnMonsterPoint;
		RangeConstraint = null;
	}
}
