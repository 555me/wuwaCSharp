namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeCollectEmptyItemTemplateData : IMultiTemplateGridData<IRoverlikeCollectEmptyData, RoverlikeCollectEmptyItem>, IMultiTemplateGridData
{
	private const int ROVERLIKE_COLLECT_EMPTY_TEMPLATE_INDEX = 2;

	public IRoverlikeCollectEmptyData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 2;
	}

	public RoverlikeCollectEmptyItem CreateProxy()
	{
		return new RoverlikeCollectEmptyItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
