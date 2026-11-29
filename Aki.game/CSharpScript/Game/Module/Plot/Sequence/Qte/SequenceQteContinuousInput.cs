namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteContinuousInput : SequenceQteHandleBase<CommonQteContinuousInputContext>
{
	public SequenceQteContinuousInput(SequenceQteManager qteManager, CommonQteContinuousInputContext context)
		: base(qteManager, context)
	{
	}

	protected override void OnReceiveTick(float delta)
	{
		ResponseTimes = Context.ResponseTimes;
	}
}
