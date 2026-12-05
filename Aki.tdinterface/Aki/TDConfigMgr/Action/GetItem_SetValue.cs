using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class GetItem_SetValue
{
	public List<IItemData> Items;

	public EItemGetUiType? UiType;

	public IItemGetUiConfigSpecialQuest? UiConfig;
}
