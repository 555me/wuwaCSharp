using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IHandInItemsT
{
	public List<IHandInItemT> Items { get; set; }

	public IHandInGroupT GroupConfig { get; set; }

	public string TidTitleText { get; set; }

	public string TidDescText { get; set; }

	public bool RepeatItems { get; set; }

	public byte NullMask { get; set; }

	public IHandInItemsT()
	{
		Items = null;
		GroupConfig = null;
		TidTitleText = null;
		TidDescText = null;
		RepeatItems = false;
		NullMask = 0;
	}
}
