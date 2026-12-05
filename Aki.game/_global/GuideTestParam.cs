using System;

public class GuideTestParam
{
	public string ViewName = "";

	public string HookName = "";

	public string HookNameForShow = "";

	public string MarkName = "";

	public string MarkNameForShow = "";

	public string[] ExtraParams = Array.Empty<string>();

	public void Clear()
	{
		ViewName = "";
		HookName = "";
		HookNameForShow = "";
		MarkName = "";
		MarkNameForShow = "";
		ExtraParams = Array.Empty<string>();
	}
}
