namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterPerformConfigT
{
	public IMonsterShowOnDeathEffectT ShowOnDeath { get; set; }

	public IMonsterPerformConfigT()
	{
		ShowOnDeath = null;
	}
}
