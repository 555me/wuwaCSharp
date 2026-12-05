namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISceneTextGuideUiScaleConfigT
{
	public int MinDist { get; set; }

	public int MaxDist { get; set; }

	public float MinScale { get; set; }

	public float MaxScale { get; set; }

	public ESceneTextGuideUiScaleType ScaleType { get; set; }

	public ISceneTextGuideUiScaleConfigT()
	{
		MinDist = 0;
		MaxDist = 0;
		MinScale = 0f;
		MaxScale = 0f;
		ScaleType = ESceneTextGuideUiScaleType.FarBigNearSmall;
	}
}
