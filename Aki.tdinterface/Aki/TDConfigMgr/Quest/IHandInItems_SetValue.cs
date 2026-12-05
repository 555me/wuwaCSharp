using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class IHandInItems_SetValue
{
	public List<IHandInItem>? Items;

	public IHandInGroup? GroupConfig;

	public string? TidTitleText;

	public string TidDescText;

	public bool RepeatItems;

	public string? EdTidTitleText;

	public string? EdTidDescText;
}
