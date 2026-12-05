namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class WeaponAttrInfoItemData : IMultiTemplateGridData<IKurotatoAttrDisplay, WeaponAttrInfoItem>, IMultiTemplateGridData
{
	public IKurotatoAttrDisplay Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public WeaponAttrInfoItemData(IKurotatoAttrDisplay data)
	{
		Data = data;
	}

	public int GetTemplateIndex()
	{
		return 1;
	}

	public ISyncGridProxy CreateProxy()
	{
		return new WeaponAttrInfoItem();
	}
}
