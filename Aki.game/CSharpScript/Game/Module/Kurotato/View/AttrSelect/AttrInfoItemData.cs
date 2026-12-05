namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class AttrInfoItemData : IMultiTemplateGridData<IKurotatoAttrDisplay, AttrInfoItem>, IMultiTemplateGridData
{
	public IKurotatoAttrDisplay Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public AttrInfoItemData(IKurotatoAttrDisplay data)
	{
		Data = data;
	}

	public int GetTemplateIndex()
	{
		return 0;
	}

	public ISyncGridProxy CreateProxy()
	{
		return new AttrInfoItem();
	}
}
