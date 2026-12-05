using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;

public class SettingGridBase : GridProxyAbstract<InventoryDefine.IManageConfigSettingGridData>
{
	public Action<InventoryDefine.IManageConfigSettingGridData, bool>? CallbackOnClicked;

	public override void Refresh(InventoryDefine.IManageConfigSettingGridData data, bool isSelected, int gridIndex)
	{
	}

	public override object GetKey(InventoryDefine.IManageConfigSettingGridData data, int displayIndex)
	{
		return GridIndex;
	}
}
