namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteSelectOption : SequenceQteHandleBase<CommonQteSelectOptionContext>
{
	public SequenceQteSelectOption(SequenceQteManager qteManager, CommonQteSelectOptionContext context)
		: base(qteManager, context)
	{
	}

	protected override void OnCommonQteFinished()
	{
		OptionIndex = Context.SelectOption;
		base.OnCommonQteFinished();
	}
}
