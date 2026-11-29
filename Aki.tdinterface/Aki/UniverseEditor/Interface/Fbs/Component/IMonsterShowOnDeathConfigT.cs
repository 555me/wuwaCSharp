namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterShowOnDeathConfigT
{
	public EMonsterShowOnDeathType Type { get; set; }

	public IMonsterShowOnDeathConfigT()
	{
		Type = EMonsterShowOnDeathType.Effect;
	}
}
