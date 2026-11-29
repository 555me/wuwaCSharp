namespace CSharpScript.Game.Module.Kurotato.View.AttrSelect;

internal class DesItemData : IMultiTemplateGridData<string, DesItem>, IMultiTemplateGridData
{
	public string Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public DesItemData(string data)
	{
		Data = data;
	}

	public int GetTemplateIndex()
	{
		return 2;
	}

	public ISyncGridProxy CreateProxy()
	{
		return new DesItem();
	}
}
