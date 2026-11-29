namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSplineT
{
	public string SplineEntityId { get; set; }

	public float DelayTime { get; set; }

	public float IntervalTime { get; set; }

	public ITrapDefenseSplineT()
	{
		SplineEntityId = null;
		DelayTime = 0f;
		IntervalTime = 0f;
	}
}
