using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;

public class DangoAbyssItemSmallItemGrid : SmallItemGrid, IGridProxy<AbyssPluginItemInfo>
{
	public IScrollViewDelegate<IGridProxy<AbyssPluginItemInfo>, AbyssPluginItemInfo>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Refresh(AbyssPluginItemInfo data)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		TItemConfig config = data.GetConfig();
		Nullable abyssQualityByPluginItemId = DangoAbyssConfig.Instance.GetAbyssQualityByPluginItemId(data.GetConfigId());
		if (config != null && abyssQualityByPluginItemId.HasValue)
		{
			PropSmallItemGrid propSmallItemGrid = new PropSmallItemGrid
			{
				Data = data,
				ItemConfigId = data.GetConfigId()
			};
			AbyssItem value = config.As<AbyssItem>().Value;
			propSmallItemGrid.BottomTextId = value.Name;
			propSmallItemGrid.IsLockVisible = data.GetIsLock();
			PropSmallItemGrid parameters = propSmallItemGrid;
			Apply(parameters);
		}
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(AbyssPluginItemInfo data, int gridIndex)
	{
		return GridIndex;
	}
}
