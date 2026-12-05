using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGetItemT
{
	public List<IItemDataT> Items { get; set; }

	public EItemGetUiType UiType { get; set; }

	public IItemGetUiConfigSpecialQuestT UiConfig { get; set; }

	public byte NullMask { get; set; }

	public IGetItemT()
	{
		Items = null;
		UiType = EItemGetUiType.None;
		UiConfig = null;
		NullMask = 0;
	}
}
