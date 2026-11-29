namespace CSharpScript.Game.Module.Dango;

public class PluginEquipViewModel : ViewModelBase<EPluginEquipViewData>
{
	public PluginEquipViewModel()
	{
		DataMap[EPluginEquipViewData.DangoId] = 0;
		DataMap[EPluginEquipViewData.SlotIndex] = -1;
		DataMap[EPluginEquipViewData.PluginItem] = null;
	}

	public void SetDangoId(int dangoId, bool notNotify = false)
	{
		SetData(EPluginEquipViewData.DangoId, dangoId, notNotify);
	}

	public void SetSlotIndex(int slotIndex, bool notNotify = false)
	{
		SetData(EPluginEquipViewData.SlotIndex, slotIndex, notNotify);
	}

	public void SetPluginItem(AbyssPluginItemInfo? pluginItem, bool notNotify = false)
	{
		SetData(EPluginEquipViewData.PluginItem, pluginItem, notNotify);
	}

	public int GetDangoId()
	{
		return (int)GetData(EPluginEquipViewData.DangoId);
	}

	public int GetSlotIndex()
	{
		return (int)GetData(EPluginEquipViewData.SlotIndex);
	}

	public AbyssPluginItemInfo? GetPluginItem()
	{
		return GetData(EPluginEquipViewData.PluginItem) as AbyssPluginItemInfo;
	}
}
