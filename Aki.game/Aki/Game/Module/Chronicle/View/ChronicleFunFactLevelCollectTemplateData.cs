using System;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleFunFactLevelCollectTemplateData : IMultiTemplateGridData<ChronicleFunFactCollectItemData, ChronicleFunFactLevelCollectItem>, IMultiTemplateGridData
{
	public Action<ChronicleFunFactCollectItemData>? OnCollectItemClick;

	private const int CollectTemplateIndex = 1;

	public ChronicleFunFactCollectItemData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 1;
	}

	public ChronicleFunFactLevelCollectItem CreateProxy()
	{
		return new ChronicleFunFactLevelCollectItem
		{
			OnCollectItemClick = OnCollectItemClick
		};
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
