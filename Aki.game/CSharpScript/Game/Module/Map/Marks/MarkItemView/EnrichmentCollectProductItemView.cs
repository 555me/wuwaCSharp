using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class EnrichmentCollectProductItemView : ServerMarkItemView
{
	public EnrichmentCollectProductItemView(EnrichmentCollectProductItem holder)
		: base(holder)
	{
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
