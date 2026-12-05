namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components.SubComponents;

public class PhantomArenaNpcMarkSelectComponent : MarkSelectComponent
{
	protected override string GetSelectSequenceName()
	{
		return "Start";
	}

	protected override string GetUnSelectSequenceName()
	{
		return "Close";
	}
}
