namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAiPatrolByGameTimeT
{
	public ESceneItemAiPatrolType Type { get; set; }

	public int Spline { get; set; }

	public ISceneItemAiPatrolByGameTimeT()
	{
		Type = ESceneItemAiPatrolType.ByGameTime;
		Spline = 0;
	}
}
