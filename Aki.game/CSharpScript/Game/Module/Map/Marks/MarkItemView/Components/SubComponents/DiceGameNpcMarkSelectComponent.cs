namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components.SubComponents;

public class DiceGameNpcMarkSelectComponent : MarkSelectComponent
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
