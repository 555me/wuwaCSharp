public interface ISurvivorsRogueCommandView
{
	SurvivorsRogueCommandBase Command { get; }

	int CommandIncId { get; }

	void Refresh();

	void CloseView();
}
