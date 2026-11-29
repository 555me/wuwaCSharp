using System;

namespace CSharpScript.Game.Module.Kurotato.View.Settlement;

internal class GridItemCellData
{
	public IKurotatoSmallItemGridData Item { get; set; }

	public Action? OnClick { get; set; }
}
