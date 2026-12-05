namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteDrag : SequenceQteHandleBase<CommonQteDragContext>
{
	public SequenceQteDrag(SequenceQteManager qteManager, CommonQteDragContext context)
		: base(qteManager, context)
	{
	}

	protected override void OnCommonQteFinished()
	{
		if (Context.IsCheckByRealInput)
		{
			bool isSuccess = Context.IsSuccess();
			Progress = Context.GetSequenceResultProgress(isSuccess);
			ProgressLerpSpeed = (float)Context.GetSequenceResultLerpSpeedInProgress(isSuccess);
		}
		base.OnCommonQteFinished();
	}

	protected override void OnReceiveTick(float delta)
	{
		if (HasCommonQteFinished)
		{
			Progress = Context.GetSequenceResultProgress(!Context.IsFail());
		}
		else
		{
			Progress = Context.GetProgress();
		}
	}

	protected override void UpdateSequenceQte(float delta)
	{
		base.UpdateSequenceQte(delta);
		if (HasCommonQteFinished && Context.GetSequenceResultProgress(!Context.IsFail()) <= 0f && CheckProgressFinish())
		{
			MarkSequenceQtePending = false;
		}
	}
}
