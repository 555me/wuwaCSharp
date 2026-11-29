using System.Collections.Generic;

public class TermExplanationViewParam : ITermExplanationViewParam
{
	public List<string> HyperLinkList { get; set; } = new List<string>();

	public string? FocusedHyperLink { get; set; }
}
