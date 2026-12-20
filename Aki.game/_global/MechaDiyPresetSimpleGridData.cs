public class MechaDiyPresetSimpleGridData : MultiTemplateGridDataBase<MechaDiyPresetPartItemData, MechaDiyPresetSimpleItem>
{
	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override MechaDiyPresetSimpleItem CreateProxy()
	{
		return new MechaDiyPresetSimpleItem();
	}
}
