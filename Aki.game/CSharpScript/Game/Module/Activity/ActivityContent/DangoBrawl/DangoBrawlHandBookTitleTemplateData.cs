namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookTitleTemplateData : IMultiTemplateGridData<DangBrawlHandBookTitleData, DangoBrawlHandBookTitleItem>, IMultiTemplateGridData
{
	private const int TitleTemplateIndex = 0;

	public DangBrawlHandBookTitleData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 0;
	}

	public DangoBrawlHandBookTitleItem CreateProxy()
	{
		return new DangoBrawlHandBookTitleItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
