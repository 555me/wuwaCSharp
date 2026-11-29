using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeEntryGridItemTemplateData : IMultiTemplateGridData<RoverlikeGainEntry, RoverlikeEntryGridItem>, IMultiTemplateGridData
{
	public Action<RoverlikeGainEntry, int>? OnClickCb;

	public Func<RoverlikeGainEntry, int, bool>? IsSelected;

	public Func<int, int>? GetSlotId;

	private const int ROVERLIKE_COLLECT_GRID_TEMPLATE_INDEX = 1;

	public RoverlikeGainEntry Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 1;
	}

	public RoverlikeEntryGridItem CreateProxy()
	{
		return new RoverlikeEntryGridItem
		{
			OnClickCb = OnClickCb,
			IsGridSelected = IsSelected,
			GetSlotId = GetSlotId
		};
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
