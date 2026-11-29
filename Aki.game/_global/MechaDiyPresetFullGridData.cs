public class MechaDiyPresetFullGridData : MultiTemplateGridDataBase<MechaDiyPresetPartItemData, MechaDiyPresetFullItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override MechaDiyPresetFullItem CreateProxy()
	{
		return new MechaDiyPresetFullItem();
	}
}
