using CSharpScript.Game.Module.Map.Marks.MarkItem;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class PlayerMarkItemView : MarkItemView
{
	public PlayerMarkItemView(PlayerMarkItem holder)
		: base(holder)
	{
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}
}
