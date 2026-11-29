namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneItemAiPatrolBySplineT
{
	public ESceneItemAiPatrolType Type { get; set; }

	public int Spline { get; set; }

	public ISceneItemAiPatrolBySplineT()
	{
		Type = ESceneItemAiPatrolType.ByGameTime;
		Spline = 0;
	}
}
