namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSetItemBtnData : MultiTemplateGridDataBase<RhythmShipSetData, RhythmShipSetItemBtn>
{
	public RhythmShipSetItemBtnData(RhythmShipSetData data)
	{
		Data = data;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override RhythmShipSetItemBtn CreateProxy()
	{
		return new RhythmShipSetItemBtn();
	}
}
