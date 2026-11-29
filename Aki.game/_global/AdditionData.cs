public class AdditionData : IAdditionData
{
	public string TextId { get; }

	public string ValueText { get; }

	public AdditionData(string textId, string valueText)
	{
		TextId = textId;
		ValueText = valueText;
	}
}
