using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class TimeStopData
{
	public PawnTimeScaleComponent? TimeScaleComponent;

	public int? TimeScaleId;

	public bool IsSceneItem;

	public TimeStopData(PawnTimeScaleComponent timeScaleComponent, int timeScaleId, bool isSceneItem)
	{
		TimeScaleComponent = timeScaleComponent;
		TimeScaleId = timeScaleId;
		IsSceneItem = isSceneItem;
	}
}
