using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Manufacture.Compose.View;

public class ComposeItemGridData
{
	public IBaseItemData ItemData;

	public Action<MediumItemGridExtendCallback>? OnToggleStateChanged;

	public Func<int, bool>? IsSelectedProvider;
}
