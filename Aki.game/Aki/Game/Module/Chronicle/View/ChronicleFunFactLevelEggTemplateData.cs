using System;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactLevelEggTemplateData : IMultiTemplateGridData<ChronicleFunFactLevelEggItemData, ChronicleFunFactLevelEggItem>, IMultiTemplateGridData
{
	public Action<ChronicleFunFactLevelEggItemData>? OnEggItemClick;

	private const int EggTemplateIndex = 2;

	public ChronicleFunFactLevelEggItemData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 2;
	}

	public ChronicleFunFactLevelEggItem CreateProxy()
	{
		return new ChronicleFunFactLevelEggItem
		{
			OnEggItemClick = OnEggItemClick
		};
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
