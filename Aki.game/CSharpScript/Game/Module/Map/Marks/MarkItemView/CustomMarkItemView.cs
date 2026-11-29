using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class CustomMarkItemView : ServerMarkItemView
{
	public CustomMarkItemView(CustomMarkItem holder)
		: base(holder)
	{
	}

	public override bool GetInteractiveFlag()
	{
		CustomMarkItem obj = Holder as CustomMarkItem;
		if (obj != null && obj.IsNewCustomMarkItem)
		{
			return false;
		}
		return base.GetInteractiveFlag();
	}
}
