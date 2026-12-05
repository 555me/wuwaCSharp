namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSetTitleData : MultiTemplateGridDataBase<RhythmShipSetData, RhythmShipSetTitle>
{
	public RhythmShipSetTitleData(RhythmShipSetData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override RhythmShipSetTitle CreateProxy()
	{
		return new RhythmShipSetTitle();
	}
}
