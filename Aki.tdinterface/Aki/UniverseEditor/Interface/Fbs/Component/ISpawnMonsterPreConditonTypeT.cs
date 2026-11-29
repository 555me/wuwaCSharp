namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISpawnMonsterPreConditonTypeT
{
	public ESpawnMonsterPreCondition Type { get; set; }

	public ISpawnMonsterPreConditonTypeT()
	{
		Type = ESpawnMonsterPreCondition.DependOnPreceding;
	}
}
