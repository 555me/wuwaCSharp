namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointChooseTypeT
{
	public EPointChooseType Type { get; set; }

	public IPointChooseTypeT()
	{
		Type = EPointChooseType.SpawnMonsterPoint;
	}
}
