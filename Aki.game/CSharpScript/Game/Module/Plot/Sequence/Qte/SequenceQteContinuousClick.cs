namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteContinuousClick : SequenceQteHandleBase<CommonQteContinuousClickContext>
{
	public SequenceQteContinuousClick(SequenceQteManager qteManager, CommonQteContinuousClickContext context)
		: base(qteManager, context)
	{
	}

	public override void OnBegin()
	{
		base.OnBegin();
		MarkSequenceQtePending = true;
		if (Context.EnergyInterpSpeedPerMs > 0f)
		{
			TickInterval = 0f;
		}
		else
		{
			TickInterval = 200f;
		}
	}

	protected override void OnReceiveTick(float delta)
	{
		Progress = MathUtils.Instance.Clamp(Context.CurrentEnergyPercent * 0.01f, 0f, 1f);
	}
}
