namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterNpcInteractionHookT
{
	public EMonsterNpcInteractionType Type { get; set; }

	public IMonsterNpcInteractionHookT()
	{
		Type = EMonsterNpcInteractionType.WallRun;
	}
}
