using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeOutsideEntryGridItemTemplateData : IMultiTemplateGridData<RoverlikeGainEntry, RoverlikeOutsideEntryGridItem>, IMultiTemplateGridData
{
	public Action<RoverlikeGainEntry, int>? OnClickCb;

	public Func<RoverlikeGainEntry, int, bool>? IsSelected;

	public Func<RoverlikeGainEntry, int, bool>? GetLockState;

	public RoverlikeGainEntry Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 1;
	}

	public RoverlikeOutsideEntryGridItem CreateProxy()
	{
		return new RoverlikeOutsideEntryGridItem
		{
			OnClickCb = OnClickCb,
			IsGridSelected = IsSelected,
			GetLockState = GetLockState
		};
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
