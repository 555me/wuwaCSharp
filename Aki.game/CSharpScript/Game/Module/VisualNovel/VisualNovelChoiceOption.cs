namespace CSharpScript.Game.Module.VisualNovel;

public sealed class VisualNovelChoiceOption
{
	public int SourceIndex { get; }

	public int? PlotOptionId { get; }

	public EVisualNovelChoiceState State { get; }

	public string TextKey { get; }

	public string ConditionText { get; }

	public int? ConfirmBoxId { get; }

	public VisualNovelChoiceOption(int sourceIndex, int? plotOptionId, EVisualNovelChoiceState state, string textKey, string conditionText, int? confirmBoxId)
	{
		SourceIndex = sourceIndex;
		PlotOptionId = plotOptionId;
		State = state;
		TextKey = textKey;
		ConditionText = conditionText;
		ConfirmBoxId = confirmBoxId;
	}
}
