namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterNpcInteractionWallRunT
{
	public EMonsterNpcInteractionType Type { get; set; }

	public IMonsterNpcInteractionWallRunT()
	{
		Type = EMonsterNpcInteractionType.WallRun;
	}
}
