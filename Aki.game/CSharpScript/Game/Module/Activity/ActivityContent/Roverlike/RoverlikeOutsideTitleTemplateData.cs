namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeOutsideTitleTemplateData : IMultiTemplateGridData<RoverlikeOutsideTitleData, RoverlikeOutsideTitleItem>, IMultiTemplateGridData
{
	public RoverlikeOutsideTitleData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 0;
	}

	public RoverlikeOutsideTitleItem CreateProxy()
	{
		return new RoverlikeOutsideTitleItem();
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
