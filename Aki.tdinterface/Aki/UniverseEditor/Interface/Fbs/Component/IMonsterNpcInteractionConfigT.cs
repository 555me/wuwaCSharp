namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterNpcInteractionConfigT
{
	public EMonsterNpcInteractionType Type { get; set; }

	public IMonsterNpcInteractionConfigT()
	{
		Type = EMonsterNpcInteractionType.WallRun;
	}
}
