namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorInitialSpawnHandleT
{
	public int Index { get; set; }

	public EPathDrivenActorInitialSpawnHandleType HandleType { get; set; }

	public IPathDrivenActorInitialSpawnHandleT()
	{
		Index = 0;
		HandleType = EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation;
	}
}
