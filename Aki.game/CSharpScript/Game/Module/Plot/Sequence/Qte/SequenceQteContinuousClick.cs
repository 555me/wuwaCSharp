using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteContinuousClick : SequenceQteHandleBase<CommonQteContinuousClickContext>
{
	private readonly SCommonQte_ContinuousClick? ContinuousClickConfig;

	private bool HasForceFailSequenceTriggered;

	public SequenceQteContinuousClick(SequenceQteManager qteManager, CommonQteContinuousClickContext context)
		: base(qteManager, context)
	{
		ContinuousClickConfig = context.Config?.BaseConfig.ContinuousClickConfig;
	}

	public override void OnBegin()
	{
		base.OnBegin();
		MarkSequenceQtePending = true;
		HasForceFailSequenceTriggered = false;
		SCommonQte_ContinuousClick? continuousClickConfig = ContinuousClickConfig;
		if ((continuousClickConfig != null && continuousClickConfig.EnableForceFailMode) || Context.EnergyInterpSpeedPerMs > 0f)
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
		ResponseTimes = Context.ResponseTimes;
		SCommonQte_ContinuousClick? continuousClickConfig = ContinuousClickConfig;
		if (continuousClickConfig != null && continuousClickConfig.EnableForceFailMode)
		{
			Progress = (HasForceFailSequenceTriggered ? GetSequenceProgress() : 0f);
		}
		else
		{
			Progress = MathUtils.Instance.Clamp(Context.CurrentEnergyPercent * 0.01f, 0f, 1f);
		}
	}

	protected override void UpdateSequenceQte(float delta)
	{
		SCommonQte_ContinuousClick? continuousClickConfig = ContinuousClickConfig;
		if (continuousClickConfig == null || !continuousClickConfig.EnableForceFailMode)
		{
			base.UpdateSequenceQte(delta);
		}
		else if (!HasForceFailSequenceTriggered && (Context.IsFail() || (Context.IsResponsible() && Context.CurrentEnergyPercent > ContinuousClickConfig.ForceFailSequenceTriggerEnergyPercent)))
		{
			HasForceFailSequenceTriggered = QteManager.TryForcePlaySequence(Context.QteId);
		}
	}

	private float GetSequenceProgress()
	{
		SequenceModel instance = SequenceModel.Instance;
		ALevelSequenceActor? curLevelSeqActor = instance.CurLevelSeqActor;
		int? num;
		if (curLevelSeqActor == null)
		{
			num = null;
		}
		else
		{
			ULevelSequencePlayer sequencePlayer = curLevelSeqActor.SequencePlayer;
			num = ((sequencePlayer != null) ? new int?(((UMovieSceneSequencePlayer)sequencePlayer).GetCurrentTime().Time.FrameNumber.Value) : ((int?)null));
		}
		int? num2 = num;
		FFrameTime? sequenceQteStartRange = SequenceQteStartRange;
		int? num3 = ((sequenceQteStartRange != null) ? new int?(sequenceQteStartRange.FrameNumber.Value) : instance.CurStartFrame);
		FFrameTime? sequenceQteEndRange = SequenceQteEndRange;
		int? num4 = ((sequenceQteEndRange != null) ? new int?(sequenceQteEndRange.FrameNumber.Value) : instance.CurEndFrame);
		if (!num2.HasValue || !num3.HasValue || !num4.HasValue || num4.Value <= num3.Value)
		{
			return 0f;
		}
		return MathUtils.Instance.Clamp((float)(num2.Value - num3.Value) / (float)(num4.Value - num3.Value), 0f, 1f);
	}
}
