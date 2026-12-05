public abstract class SurvivorsRogueCommandView : ISurvivorsRogueCommandView
{
	public abstract SurvivorsRogueCommandBase Command { get; }

	public abstract int CommandIncId { get; }

	public abstract void Refresh();

	public abstract void CloseView();
}
