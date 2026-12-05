public class CommonTabTitleData
{
	public string? RawText;

	public string TextId { get; }

	public object[] Args { get; }

	public CommonTabTitleData(string textId, params object[] args)
	{
		TextId = textId;
		Args = args;
	}
}
