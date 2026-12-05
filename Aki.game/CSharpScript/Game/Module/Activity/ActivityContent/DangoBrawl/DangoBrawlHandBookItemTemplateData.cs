using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlHandBookItemTemplateData : IMultiTemplateGridData<DangoBrawlHandBookItemData, DangoBrawlHandBookItem>, IMultiTemplateGridData
{
	public Action<DangoBrawlHandBookItemData, int>? OnClickCb;

	public Action<int>? OnUnlockAnimPlayed;

	public Func<int, bool>? IsSelected;

	private const int ItemTemplateIndex = 1;

	public DangoBrawlHandBookItemData Data { get; set; }

	object IMultiTemplateGridData.Data => Data;

	public int GetTemplateIndex()
	{
		return 1;
	}

	public DangoBrawlHandBookItem CreateProxy()
	{
		DangoBrawlHandBookItem proxy = new DangoBrawlHandBookItem();
		proxy.OnClickCb = (DangoBrawlHandBookItemData data) =>
		{
			OnClickCb?.Invoke(data, proxy.GridIndex);
		};
		proxy.OnUnlockAnimPlayed = (int id) =>
		{
			OnUnlockAnimPlayed?.Invoke(id);
		};
		proxy.IsSelected = IsSelected ?? ((Func<int, bool>)((int _) => false));
		return proxy;
	}

	ISyncGridProxy IMultiTemplateGridData.CreateProxy()
	{
		return CreateProxy();
	}
}
