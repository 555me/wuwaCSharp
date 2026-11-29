using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class TreasureBoxMarkItemView : ServerMarkItemView
{
	public TreasureBoxMarkItemView(TreasureBoxMarkItem holder)
		: base(holder)
	{
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
