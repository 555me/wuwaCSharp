namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeCollectTitleTemplateData : IMultiTemplateGridData<IRoverlikeCollectTitleData, RoverlikeCollectTitleItem>, IMultiTemplateGridData
{
	private const int ROVERLIKE_COLLECT_TITLE_TEMPLATE_INDEX = 0;

	public IRoverlikeCollectTitleData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 0;
	}

	public RoverlikeCollectTitleItem CreateProxy()
	{
		return new RoverlikeCollectTitleItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
