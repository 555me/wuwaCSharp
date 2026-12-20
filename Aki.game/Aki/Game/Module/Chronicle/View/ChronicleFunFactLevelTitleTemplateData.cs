namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactLevelTitleTemplateData : IMultiTemplateGridData<ChronicleFunFactLevelTitleItemData, ChronicleFunFactLevelTitleItem>, IMultiTemplateGridData
{
	private const int TitleTemplateIndex = 0;

	public ChronicleFunFactLevelTitleItemData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 0;
	}

	public ChronicleFunFactLevelTitleItem CreateProxy()
	{
		return new ChronicleFunFactLevelTitleItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
