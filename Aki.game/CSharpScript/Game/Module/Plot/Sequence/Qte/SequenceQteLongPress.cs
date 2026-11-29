namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteLongPress : SequenceQteHandleBase<CommonQteLongPressContext>
{
	public SequenceQteLongPress(SequenceQteManager qteManager, CommonQteLongPressContext context)
		: base(qteManager, context)
	{
	}

	public override void OnBegin()
	{
		base.OnBegin();
		MarkSequenceQtePending = true;
	}

	protected override void OnReceiveTick(float delta)
	{
		Progress = MathUtils.Instance.Clamp(Context.CurrentProgress * 0.01f, 0f, 1f);
	}
}
