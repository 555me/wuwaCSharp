namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterNpcInteractionGazePerformT
{
	public EMonsterNpcInteractionType Type { get; set; }

	public IMonsterNpcInteractionGazePerformT()
	{
		Type = EMonsterNpcInteractionType.WallRun;
	}
}
