public class UiTagAnsContext : UiAnsContextBase
{
	public int TagId { get; }

	public UiTagAnsContext(int tagId)
	{
		TagId = tagId;
	}

	public override bool IsEqual(UiAnsContextBase inAnsContext)
	{
		if (inAnsContext is UiTagAnsContext uiTagAnsContext)
		{
			return TagId == uiTagAnsContext.TagId;
		}
		return false;
	}
}
